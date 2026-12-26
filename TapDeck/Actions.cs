using System.Diagnostics;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace TapDeck;

public static class Actions
{
    public static async Task<string> RunAsync(TapDeckConfig cfg, DeckButton btn)
    {
        switch (btn.Action)
        {
            case "obs-stream": await EnsureObsAsync(cfg); return await ObsAsync(cfg, "ToggleStream");
            case "obs-record": await EnsureObsAsync(cfg); return await ObsAsync(cfg, "ToggleRecord");
            case "obs-scene": await EnsureObsAsync(cfg); return await ObsAsync(cfg, "SetCurrentProgramScene",
                new Dictionary<string, object> { ["sceneName"] = btn.Value });
            case "obs-mute": await EnsureObsAsync(cfg); return await ObsAsync(cfg, "ToggleInputMute",
                new Dictionary<string, object> { ["inputName"] = btn.Value });
            case "ts-mute": return await TeamSpeakAsync(cfg, "mute");
            case "ts-deafen": return await TeamSpeakAsync(cfg, "deafen");
            case "ts-away": return await TeamSpeakAsync(cfg, "away");
            case "slobs-stream": return await StreamlabsAsync(cfg, "toggleStreaming");
            case "slobs-record": return await StreamlabsAsync(cfg, "toggleRecording");
            case "slobs-scene": return await StreamlabsAsync(cfg, "makeSceneActive", btn.Value);
            case "vmix-stream": return await VmixAsync("StartStopStreaming");
            case "vmix-record": return await VmixAsync("StartStopRecording");
            case "launch-stream": return StreamApps.Launch(btn.Value);
            case "hotkey": return Hotkey(btn.Value);
            case "media": return Media(btn.Value);
            case "app": return Launch(btn.Value);
            case "url": return Launch(btn.Value);
            default: return "Ismeretlen művelet: " + btn.Action;
        }
    }

    private static async Task EnsureObsAsync(TapDeckConfig cfg)
    {
        var obs = StreamApps.Find("obs");
        if (obs is { Installed: true, Running: false })
        {
            StreamApps.Launch("obs");
            // Wait for the OBS websocket to come up (max ~20 s).
            for (var i = 0; i < 40; i++)
            {
                await Task.Delay(500);
                try
                {
                    using var client = new System.Net.Sockets.TcpClient();
                    using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(400));
                    await client.ConnectAsync(cfg.ObsHost, cfg.ObsPort, cts.Token);
                    await Task.Delay(800);
                    return;
                }
                catch { }
            }
        }
    }

    private static async Task<string> VmixAsync(string function)
    {
        var vmix = StreamApps.Find("vmix");
        if (vmix is { Installed: true, Running: false })
        {
            StreamApps.Launch("vmix");
            await Task.Delay(4000);
        }
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            var resp = await http.GetAsync($"http://127.0.0.1:8088/api/?Function={function}");
            return resp.IsSuccessStatusCode ? "vMix: kész"
                : "vMix hiba: " + (int)resp.StatusCode + ". Engedélyezd a vMix Web Controllert (Settings → Web Controller).";
        }
        catch (Exception ex)
        {
            return "vMix nem érhető el (" + ex.Message + "). Engedélyezd a vMix Web Controllert.";
        }
    }

    // ---- TeamSpeak ClientQuery (telnet 127.0.0.1:25639) ----
    private static async Task<string> TeamSpeakAsync(TapDeckConfig cfg, string what)
    {
        var ts = StreamApps.Find("teamspeak");
        if (ts is { Installed: true, Running: false })
        {
            StreamApps.Launch("teamspeak");
            await Task.Delay(3000);
        }
        try
        {
            using var client = new System.Net.Sockets.TcpClient();
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await client.ConnectAsync(System.Net.IPAddress.Loopback, 25639, cts.Token);
            using var stream = client.GetStream();
            var buffer = new StringBuilder();
            async Task<string> ReadUntilErrorAsync()
            {
                var chunk = new byte[4096];
                while (true)
                {
                    var idx = buffer.ToString().IndexOf("error id=", StringComparison.Ordinal);
                    if (idx >= 0)
                    {
                        var end = buffer.ToString().IndexOf('\n', idx);
                        if (end >= 0)
                        {
                            var result = buffer.ToString()[..(end + 1)];
                            buffer.Remove(0, end + 1);
                            return result;
                        }
                    }
                    var read = await stream.ReadAsync(chunk, cts.Token);
                    if (read == 0) return buffer.ToString();
                    buffer.Append(Encoding.UTF8.GetString(chunk, 0, read));
                }
            }
            async Task<string> CommandAsync(string command)
            {
                var bytes = Encoding.UTF8.GetBytes(command + "\n");
                await stream.WriteAsync(bytes, cts.Token);
                await stream.FlushAsync(cts.Token);
                return await ReadUntilErrorAsync();
            }
            // Greeting has no error line; drain whatever is already there.
            // (Cancelling a NetworkStream read would abort the socket.)
            await Task.Delay(300);
            var chunk0 = new byte[4096];
            while (stream.DataAvailable)
            {
                var read = await stream.ReadAsync(chunk0, cts.Token);
                if (read == 0) break;
                buffer.Append(Encoding.UTF8.GetString(chunk0, 0, read));
                await Task.Delay(50);
            }
            buffer.Clear();
            if (!string.IsNullOrWhiteSpace(cfg.TeamSpeakApiKey))
                await CommandAsync("auth apikey=" + cfg.TeamSpeakApiKey);
            await CommandAsync("use");
            var who = await CommandAsync("whoami");
            var clid = ParseTsValue(who, "clid");
            if (clid == null) return "TeamSpeak: nem vagy csatlakozva szerverhez.";
            var list = await CommandAsync("clientlist -uid");
            var me = list.Split('|').FirstOrDefault(x => ParseTsValue(x, "clid") == clid) ?? "";
            string command, label;
            switch (what)
            {
                case "deafen":
                    var deaf = ParseTsValue(me, "client_output_muted") == "1";
                    command = $"clientupdate client_output_muted={(deaf ? 0 : 1)}";
                    label = deaf ? "TeamSpeak: hang vissza" : "TeamSpeak: süketítve";
                    break;
                case "away":
                    var away = ParseTsValue(me, "client_away") == "1";
                    command = $"clientupdate client_away={(away ? 0 : 1)}";
                    label = away ? "TeamSpeak: visszajöttél" : "TeamSpeak: távol vagy";
                    break;
                default:
                    var muted = ParseTsValue(me, "client_input_muted") == "1";
                    command = $"clientupdate client_input_muted={(muted ? 0 : 1)}";
                    label = muted ? "TeamSpeak: mikrofon be" : "TeamSpeak: némítva";
                    break;
            }
            var result = await CommandAsync(command);
            return result.Contains("error id=0") ? label
                : "TeamSpeak hiba: " + result.Trim() + " (ClientQuery plugin és API kulcs kell a beállításokban)";
        }
        catch (Exception ex)
        {
            return "TeamSpeak nem érhető el (" + ex.Message + "). Kapcsold be a ClientQuery plugint: Eszközök → Beállítások → Kiegészítők.";
        }
    }

    private static string? ParseTsValue(string text, string key)
    {
        foreach (var part in text.Split(' ', '|', '\n', '\r'))
        {
            var eq = part.IndexOf('=');
            if (eq > 0 && part[..eq].Trim() == key)
                return part[(eq + 1)..].Replace("\\s", " ");
        }
        return null;
    }

    // ---- Streamlabs Desktop JSON-RPC websocket (port 59650) ----
    private static async Task<string> StreamlabsAsync(TapDeckConfig cfg, string method, string? sceneName = null)
    {
        var app = StreamApps.Find("streamlabs");
        if (app is { Installed: true, Running: false })
        {
            StreamApps.Launch("streamlabs");
            await Task.Delay(5000);
        }
        if (string.IsNullOrWhiteSpace(cfg.StreamlabsToken))
            return "Streamlabs API token kell: Streamlabs → Beállítások → Távoli vezérlés → API token, másold a TapDeck beállításokba.";
        try
        {
            using var ws = new ClientWebSocket();
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            await ws.ConnectAsync(new Uri(
                $"ws://127.0.0.1:59650/api/websocket?token={Uri.EscapeDataString(cfg.StreamlabsToken)}"), cts.Token);
            object payload = method == "makeSceneActive"
                ? new
                {
                    jsonrpc = "2.0", id = 1, method,
                    @params = new { resource = "ScenesService", args = new[] { sceneName ?? "" } },
                }
                : new
                {
                    jsonrpc = "2.0", id = 1, method,
                    @params = new { resource = "StreamingService" },
                };
            await SendAsync(ws, payload, cts.Token);
            var reply = await ReceiveAsync(ws, cts.Token);
            return reply.Contains("\"error\"")
                ? "Streamlabs hiba: " + reply[..Math.Min(160, reply.Length)]
                : "Streamlabs: kész";
        }
        catch (Exception ex)
        {
            return "Streamlabs nem érhető el (" + ex.Message + "). Fut a Streamlabs és jó az API token?";
        }
    }

    private static string Launch(string target)
    {
        try
        {
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            return "Elindítva: " + target;
        }
        catch (Exception ex) { return "Nem sikerült elindítani: " + ex.Message; }
    }

    // ---- OBS WebSocket v5 (minimal client) ----
    private static async Task<string> ObsAsync(TapDeckConfig cfg, string requestType,
        Dictionary<string, object>? data = null)
    {
        try
        {
            using var ws = new ClientWebSocket();
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await ws.ConnectAsync(new Uri($"ws://{cfg.ObsHost}:{cfg.ObsPort}"), cts.Token);

            var hello = await ReceiveAsync(ws, cts.Token);
            using var helloDoc = JsonDocument.Parse(hello);
            var d = helloDoc.RootElement.GetProperty("d");
            var identify = new Dictionary<string, object> { ["rpcVersion"] = 1 };
            if (d.TryGetProperty("authentication", out var auth))
            {
                var challenge = auth.GetProperty("challenge").GetString()!;
                var salt = auth.GetProperty("salt").GetString()!;
                var secret = Convert.ToBase64String(SHA256.HashData(
                    Encoding.UTF8.GetBytes(cfg.ObsPassword + salt)));
                identify["authentication"] = Convert.ToBase64String(SHA256.HashData(
                    Encoding.UTF8.GetBytes(secret + challenge)));
            }
            await SendAsync(ws, new { op = 1, d = identify }, cts.Token);
            await ReceiveAsync(ws, cts.Token); // Identified

            var requestId = Guid.NewGuid().ToString("N");
            await SendAsync(ws, new
            {
                op = 6,
                d = new { requestType, requestId, requestData = data },
            }, cts.Token);

            while (true)
            {
                var msg = await ReceiveAsync(ws, cts.Token);
                using var doc = JsonDocument.Parse(msg);
                if (doc.RootElement.GetProperty("op").GetInt32() != 7) continue;
                var status = doc.RootElement.GetProperty("d").GetProperty("requestStatus");
                return status.GetProperty("result").GetBoolean()
                    ? "OBS: kész"
                    : "OBS hiba: " + (status.TryGetProperty("comment", out var c) ? c.GetString() : "ismeretlen");
            }
        }
        catch (Exception ex)
        {
            return "OBS nem érhető el (" + ex.Message + "). Fut az OBS és be van kapcsolva a WebSocket?";
        }
    }

    private static async Task SendAsync(ClientWebSocket ws, object payload, CancellationToken ct)
    {
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));
        await ws.SendAsync(bytes, WebSocketMessageType.Text, true, ct);
    }

    private static async Task<string> ReceiveAsync(ClientWebSocket ws, CancellationToken ct)
    {
        var buffer = new byte[16384];
        var sb = new StringBuilder();
        WebSocketReceiveResult result;
        do
        {
            result = await ws.ReceiveAsync(buffer, ct);
            sb.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));
        } while (!result.EndOfMessage);
        return sb.ToString();
    }

    // ---- Hotkeys / media keys (Windows SendInput; no-op elsewhere) ----
    private static string Hotkey(string combo)
    {
        if (!OperatingSystem.IsWindows()) return "Gyorsbillentyű csak Windowson működik.";
        var parts = combo.Split('+', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var keys = new List<ushort>();
        foreach (var part in parts)
        {
            if (!KeyMap.TryGetValue(part.ToLowerInvariant(), out var vk))
                return "Ismeretlen billentyű: " + part;
            keys.Add(vk);
        }
        foreach (var vk in keys) SendKey(vk, false);
        for (var i = keys.Count - 1; i >= 0; i--) SendKey(keys[i], true);
        return "Billentyű elküldve: " + combo;
    }

    private static string Media(string what)
    {
        if (!OperatingSystem.IsWindows()) return "Média gomb csak Windowson működik.";
        var vk = what.ToLowerInvariant() switch
        {
            "playpause" => (ushort)0xB3,
            "next" => (ushort)0xB0,
            "prev" => (ushort)0xB1,
            "stop" => (ushort)0xB2,
            "volup" => (ushort)0xAF,
            "voldown" => (ushort)0xAE,
            "mute" => (ushort)0xAD,
            _ => (ushort)0,
        };
        if (vk == 0) return "Ismeretlen média művelet: " + what;
        SendKey(vk, false); SendKey(vk, true);
        return "Média: " + what;
    }

    private static readonly Dictionary<string, ushort> KeyMap = BuildKeyMap();
    private static Dictionary<string, ushort> BuildKeyMap()
    {
        var map = new Dictionary<string, ushort>
        {
            ["ctrl"] = 0x11, ["control"] = 0x11, ["shift"] = 0x10, ["alt"] = 0x12,
            ["win"] = 0x5B, ["enter"] = 0x0D, ["esc"] = 0x1B, ["escape"] = 0x1B,
            ["space"] = 0x20, ["tab"] = 0x09, ["backspace"] = 0x08, ["delete"] = 0x2E,
            ["up"] = 0x26, ["down"] = 0x28, ["left"] = 0x25, ["right"] = 0x27,
            ["home"] = 0x24, ["end"] = 0x23, ["pageup"] = 0x21, ["pagedown"] = 0x22,
        };
        for (var c = 'a'; c <= 'z'; c++) map[c.ToString()] = (ushort)char.ToUpperInvariant(c);
        for (var n = 0; n <= 9; n++) map[n.ToString()] = (ushort)('0' + n);
        for (var f = 1; f <= 12; f++) map["f" + f] = (ushort)(0x70 + f - 1);
        return map;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Input
    {
        public uint Type;
        public ushort Vk;
        public ushort Scan;
        public uint Flags;
        public uint Time;
        public IntPtr Extra;
        public uint Pad1, Pad2;
    }

    [DllImport("user32.dll")]
    private static extern uint SendInput(uint count, Input[] inputs, int size);

    private static void SendKey(ushort vk, bool up)
    {
        var input = new Input { Type = 1, Vk = vk, Flags = up ? 2u : 0u };
        SendInput(1, new[] { input }, Marshal.SizeOf<Input>());
    }
}
