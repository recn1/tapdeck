using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using QRCoder;

namespace TapDeck;

/// <summary>
/// Minimal HTTP server on TcpListener. Unlike HttpListener it needs no
/// admin rights or urlacl reservation on Windows, so the phone can reach
/// it over the LAN from a plain user launch.
/// </summary>
public sealed class TapDeckServer
{
    private readonly TapDeckConfig _cfg;
    private TcpListener? _listener;
    private DateTime _lastPhoneSeen = DateTime.MinValue;

    public TapDeckServer(TapDeckConfig cfg) => _cfg = cfg;

    public string? StartError { get; private set; }

    public string LocalIp()
    {
        var candidates = new List<(int Score, string Ip)>();
        foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.OperationalStatus != OperationalStatus.Up) continue;
            if (ni.NetworkInterfaceType is NetworkInterfaceType.Loopback) continue;
            var name = (ni.Name + " " + ni.Description).ToLowerInvariant();
            var virtualAdapter = name.Contains("virtual") || name.Contains("vmware")
                || name.Contains("hyper-v") || name.Contains("vethernet")
                || name.Contains("docker") || name.Contains("wsl") || name.Contains("tap");
            foreach (var addr in ni.GetIPProperties().UnicastAddresses)
            {
                if (addr.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                var ip = addr.Address.ToString();
                var score = 0;
                if (ip.StartsWith("192.168.")) score += 40;
                else if (ip.StartsWith("10.")) score += 30;
                else if (ip.StartsWith("172.")) score += 20;
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211) score += 10;
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet) score += 10;
                if (virtualAdapter) score -= 50;
                if (addr.Address.GetAddressBytes()[0] == 169) score -= 100; // link-local
                candidates.Add((score, ip));
            }
        }
        return candidates.OrderByDescending(c => c.Score).FirstOrDefault().Ip ?? "127.0.0.1";
    }

    public string PairUrl() => $"http://{LocalIp()}:{_cfg.Port}/?k={_cfg.Token}";

    public void Start()
    {
        try
        {
            _listener = new TcpListener(IPAddress.Any, _cfg.Port);
            _listener.Start();
            StartError = null;
            _ = Task.Run(AcceptLoopAsync);
        }
        catch (Exception ex)
        {
            StartError = ex.Message;
        }
    }

    private async Task AcceptLoopAsync()
    {
        while (_listener != null)
        {
            TcpClient client;
            try { client = await _listener.AcceptTcpClientAsync(); }
            catch { break; }
            _ = Task.Run(() => HandleClientAsync(client));
        }
    }

    private sealed class Request
    {
        public string Method = "GET";
        public string Path = "/";
        public Dictionary<string, string> Query = new();
        public Dictionary<string, string> Headers = new(StringComparer.OrdinalIgnoreCase);
        public string Body = "";
        public IPAddress? RemoteIp;
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        using (client)
        {
            try
            {
                var stream = client.GetStream();
                var req = await ReadRequestAsync(stream);
                if (req == null) return;
                req.RemoteIp = (client.Client.RemoteEndPoint as IPEndPoint)?.Address;
                var (status, type, body) = await RouteAsync(req);
                await WriteResponseAsync(stream, status, type, body);
            }
            catch { /* client went away */ }
        }
    }

    private static async Task<Request?> ReadRequestAsync(NetworkStream stream)
    {
        var buffer = new byte[8192];
        var data = new List<byte>();
        var headerEnd = -1;
        while (headerEnd < 0)
        {
            var read = await stream.ReadAsync(buffer);
            if (read == 0) return null;
            data.AddRange(buffer.Take(read));
            headerEnd = IndexOfHeaderEnd(data);
            if (data.Count > 65536) return null;
        }

        var headerText = Encoding.UTF8.GetString(data.Take(headerEnd).ToArray());
        var lines = headerText.Split("\r\n");
        var first = lines[0].Split(' ');
        if (first.Length < 2) return null;

        var req = new Request { Method = first[0] };
        var target = first[1];
        var q = target.IndexOf('?');
        req.Path = q >= 0 ? target[..q] : target;
        if (q >= 0)
        {
            foreach (var pair in target[(q + 1)..].Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var eq = pair.IndexOf('=');
                if (eq > 0) req.Query[Uri.UnescapeDataString(pair[..eq])] = Uri.UnescapeDataString(pair[(eq + 1)..]);
            }
        }
        foreach (var line in lines.Skip(1))
        {
            var colon = line.IndexOf(':');
            if (colon > 0) req.Headers[line[..colon].Trim()] = line[(colon + 1)..].Trim();
        }

        var bodyStart = headerEnd + 4;
        var contentLength = req.Headers.TryGetValue("Content-Length", out var cl)
            && int.TryParse(cl, out var n) ? n : 0;
        while (data.Count - bodyStart < contentLength)
        {
            var read = await stream.ReadAsync(buffer);
            if (read == 0) break;
            data.AddRange(buffer.Take(read));
        }
        req.Body = Encoding.UTF8.GetString(
            data.Skip(bodyStart).Take(contentLength).ToArray());
        return req;
    }

    private static int IndexOfHeaderEnd(List<byte> data)
    {
        for (var i = 0; i + 3 < data.Count; i++)
            if (data[i] == '\r' && data[i + 1] == '\n' && data[i + 2] == '\r' && data[i + 3] == '\n')
                return i;
        return -1;
    }

    private static async Task WriteResponseAsync(NetworkStream stream, int status, string type, byte[] body)
    {
        var reason = status switch
        {
            200 => "OK", 204 => "No Content", 401 => "Unauthorized",
            404 => "Not Found", _ => "Error",
        };
        var header = Encoding.UTF8.GetBytes(
            $"HTTP/1.1 {status} {reason}\r\nContent-Type: {type}\r\nContent-Length: {body.Length}\r\n" +
            "Access-Control-Allow-Origin: *\r\n" +
            "Access-Control-Allow-Headers: Content-Type, X-TapDeck-Key\r\n" +
            "Connection: close\r\n\r\n");
        await stream.WriteAsync(header);
        await stream.WriteAsync(body);
        await stream.FlushAsync();
    }

    private bool Authorized(Request req)
    {
        if (req.RemoteIp != null && IPAddress.IsLoopback(req.RemoteIp)) return true;
        return (req.Query.TryGetValue("k", out var k) && k == _cfg.Token)
            || (req.Headers.TryGetValue("X-TapDeck-Key", out var h) && h == _cfg.Token);
    }

    private async Task<(int, string, byte[])> RouteAsync(Request req)
    {
        (int, string, byte[]) Text(int status, string type, string body) =>
            (status, type, Encoding.UTF8.GetBytes(body));
        (int, string, byte[]) Json(object value) =>
            Text(200, "application/json", TapDeckConfig.ToJson(value));

        if (req.Method == "OPTIONS") return (204, "text/plain", Array.Empty<byte>());
        if (!Authorized(req)) return Text(401, "text/plain; charset=utf-8", "Párosítás szükséges.");
        if (req.RemoteIp != null && !IPAddress.IsLoopback(req.RemoteIp))
            _lastPhoneSeen = DateTime.Now;

        switch (req.Path)
        {
            case "/":
                return Text(200, "text/html; charset=utf-8", ReadResource("TapDeck.ui.phone.html"));
            case "/api/status":
                return Json(new
                {
                    phoneConnected = (DateTime.Now - _lastPhoneSeen).TotalSeconds < 20,
                    obsConnected = await ObsReachableAsync(),
                    theme = _cfg.Theme,
                    language = _cfg.Language,
                    pairUrl = PairUrl(),
                    buttons = _cfg.Buttons.Count,
                });
            case "/api/buttons":
                if (req.Method == "POST")
                {
                    var buttons = TapDeckConfig.FromJson<List<DeckButton>>(req.Body);
                    if (buttons != null) { _cfg.Buttons = buttons; _cfg.Save(); }
                    return Json(new { ok = true });
                }
                return Json(_cfg.Buttons);
            case "/api/metrics":
                return Json(Metrics.Get());
            case "/api/stream-apps":
                return Json(StreamApps.Detect());
            case "/api/launch-stream":
                return Json(new { message = StreamApps.Launch(req.Query.GetValueOrDefault("id", "obs")) });
            case "/api/preset":
                _cfg.Buttons = Presets.Get(req.Query.GetValueOrDefault("name", ""));
                _cfg.Save();
                return Json(_cfg.Buttons);
            case "/api/settings":
                if (req.Method == "POST")
                {
                    var s = TapDeckConfig.FromJson<Settings>(req.Body);
                    if (s != null)
                    {
                        _cfg.ObsHost = s.ObsHost; _cfg.ObsPort = s.ObsPort; _cfg.ObsPassword = s.ObsPassword;
                        _cfg.AutoStartStreamApp = s.AutoStartStreamApp; _cfg.StreamApp = s.StreamApp;
                        _cfg.Theme = s.Theme; _cfg.Language = s.Language;
                        _cfg.StreamlabsToken = s.StreamlabsToken; _cfg.TeamSpeakApiKey = s.TeamSpeakApiKey;
                        _cfg.Save();
                    }
                    return Json(new { ok = true });
                }
                return Json(new Settings
                {
                    ObsHost = _cfg.ObsHost, ObsPort = _cfg.ObsPort, ObsPassword = _cfg.ObsPassword,
                    AutoStartStreamApp = _cfg.AutoStartStreamApp, StreamApp = _cfg.StreamApp,
                    Theme = _cfg.Theme, Language = _cfg.Language,
                    StreamlabsToken = _cfg.StreamlabsToken, TeamSpeakApiKey = _cfg.TeamSpeakApiKey,
                });
            case "/api/qr.png":
            {
                using var gen = new QRCodeGenerator();
                using var data = gen.CreateQrCode(PairUrl(), QRCodeGenerator.ECCLevel.M);
                return (200, "image/png", new PngByteQRCode(data).GetGraphic(8));
            }
            default:
                if (req.Path.StartsWith("/api/press/"))
                {
                    var id = req.Path["/api/press/".Length..];
                    var btn = _cfg.Buttons.FirstOrDefault(b => b.Id == id);
                    var result = btn == null ? "Nincs ilyen gomb." : await Actions.RunAsync(_cfg, btn);
                    return Json(new { ok = btn != null, message = result });
                }
                return Text(404, "text/plain; charset=utf-8", "Nem található.");
        }
    }

    private DateTime _obsChecked = DateTime.MinValue;
    private bool _obsReachable;

    private async Task<bool> ObsReachableAsync()
    {
        if ((DateTime.Now - _obsChecked).TotalSeconds < 5) return _obsReachable;
        _obsChecked = DateTime.Now;
        try
        {
            using var client = new TcpClient();
            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(800));
            await client.ConnectAsync(_cfg.ObsHost, _cfg.ObsPort, cts.Token);
            _obsReachable = true;
        }
        catch { _obsReachable = false; }
        return _obsReachable;
    }

    private sealed class Settings
    {
        public string ObsHost { get; set; } = "127.0.0.1";
        public int ObsPort { get; set; } = 4455;
        public string ObsPassword { get; set; } = "";
        public bool AutoStartStreamApp { get; set; } = true;
        public string StreamApp { get; set; } = "obs";
        public string Theme { get; set; } = "gold";
        public string Language { get; set; } = "auto";
        public string StreamlabsToken { get; set; } = "";
        public string TeamSpeakApiKey { get; set; } = "";
    }

    public static string ReadResource(string name)
    {
        var asm = Assembly.GetExecutingAssembly();
        using var stream = asm.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException("Resource missing: " + name);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}

public static class Presets
{
    public static List<DeckButton> Get(string name)
    {
        if (name == "all")
        {
            var all = new List<DeckButton>();
            foreach (var key in new[] { "obs", "discord", "teamspeak", "streamlabs", "vmix", "xsplit", "prism", "twitch", "media" })
            {
                var group = key switch
                {
                    "obs" => "OBS Studio", "discord" => "Discord", "teamspeak" => "TeamSpeak",
                    "streamlabs" => "Streamlabs", "vmix" => "vMix", "xsplit" => "XSplit",
                    "prism" => "PRISM", "twitch" => "Twitch Studio", _ => "Média",
                };
                foreach (var b in Get(key)) { b.Group = group; all.Add(b); }
            }
            return all;
        }
        return name switch
        {
        "discord" => new()
        {
            new() { Icon = "🎙", Label = "Némítás", Style = "gold", Action = "hotkey", Value = "ctrl+shift+m" },
            new() { Icon = "🎧", Label = "Süketítés", Action = "hotkey", Value = "ctrl+shift+d" },
            new() { Icon = "📺", Label = "Képernyő megosztás", Action = "hotkey", Value = "ctrl+shift+s" },
            new() { Icon = "🎧", Label = "Discord megnyitása", Action = "url", Value = "discord://" },
        },
        "media" => new()
        {
            new() { Icon = "⏯", Label = "Lejátszás / Szünet", Style = "gold", Action = "media", Value = "playpause" },
            new() { Icon = "⏭", Label = "Következő", Action = "media", Value = "next" },
            new() { Icon = "⏮", Label = "Előző", Action = "media", Value = "prev" },
            new() { Icon = "🔊", Label = "Hangerő +", Action = "media", Value = "volup" },
            new() { Icon = "🔉", Label = "Hangerő −", Action = "media", Value = "voldown" },
            new() { Icon = "🔇", Label = "Némítás", Action = "media", Value = "mute" },
            new() { Icon = "🎵", Label = "Spotify", Action = "url", Value = "spotify:" },
            new() { Icon = "▶", Label = "YouTube", Action = "url", Value = "https://youtube.com" },
        },
        "vmix" => new()
        {
            new() { Icon = "●", Label = "Élő adás", Style = "live", Action = "vmix-stream" },
            new() { Icon = "⏺", Label = "Felvétel", Style = "gold", Action = "vmix-record" },
            new() { Icon = "▣", Label = "vMix megnyitása", Action = "launch-stream", Value = "vmix" },
        },
        "streamlabs" => new()
        {
            new() { Icon = "●", Label = "Élő adás", Style = "live", Action = "slobs-stream" },
            new() { Icon = "⏺", Label = "Felvétel", Style = "gold", Action = "slobs-record" },
            new() { Icon = "▣", Label = "Jelenet 1", Action = "slobs-scene", Value = "Scene" },
            new() { Icon = "◆", Label = "Streamlabs megnyitása", Action = "launch-stream", Value = "streamlabs" },
        },
        "teamspeak" => new()
        {
            new() { Icon = "🎙", Label = "Némítás", Style = "gold", Action = "ts-mute" },
            new() { Icon = "🎧", Label = "Süketítés", Action = "ts-deafen" },
            new() { Icon = "💤", Label = "Távol vagyok", Action = "ts-away" },
            new() { Icon = "🎙", Label = "TeamSpeak megnyitása", Action = "launch-stream", Value = "teamspeak" },
        },
        "xsplit" => new()
        {
            new() { Icon = "●", Label = "Élő adás", Style = "live", Action = "hotkey", Value = "ctrl+shift+b" },
            new() { Icon = "⏺", Label = "Felvétel", Style = "gold", Action = "hotkey", Value = "ctrl+shift+r" },
            new() { Icon = "✕", Label = "XSplit megnyitása", Action = "launch-stream", Value = "xsplit" },
        },
        "prism" => new()
        {
            new() { Icon = "●", Label = "Élő adás", Style = "live", Action = "hotkey", Value = "ctrl+shift+l" },
            new() { Icon = "⏺", Label = "Felvétel", Style = "gold", Action = "hotkey", Value = "ctrl+shift+r" },
            new() { Icon = "◈", Label = "PRISM megnyitása", Action = "launch-stream", Value = "prism" },
        },
        "twitch" => new()
        {
            new() { Icon = "●", Label = "Élő adás", Style = "live", Action = "hotkey", Value = "ctrl+shift+l" },
            new() { Icon = "🎙", Label = "Némítás", Style = "gold", Action = "hotkey", Value = "ctrl+shift+m" },
            new() { Icon = "▤", Label = "Twitch Studio megnyitása", Action = "launch-stream", Value = "twitch" },
        },
        _ => TapDeckConfig.DefaultButtons(),
        };
    }
}
