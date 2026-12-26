using Photino.NET;
using QRCoder;

namespace TapDeck;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        var cfg = TapDeckConfig.Load();
        var server = new TapDeckServer(cfg);
        try { server.Start(); }
        catch (Exception ex) { Log(ex.ToString()); }
        if (server.StartError != null) Log("Server bind failed: " + server.StartError);
        if (cfg.AutoStartStreamApp)
            _ = Task.Run(() => Log(StreamApps.Launch(cfg.StreamApp)));
        Console.WriteLine($"TapDeck server: http://localhost:{cfg.Port}/  pair: {server.PairUrl()}");

        if (args.Contains("--server-only"))
        {
            Thread.Sleep(Timeout.Infinite);
            return;
        }

        var window = new PhotinoWindow()
            .SetTitle("TapDeck")
            .SetSize(1180, 800)
            .Center()
            .SetResizable(true)
            .LoadRawString(BuildUi(server));
        window.WaitForClose();
    }

    private static string BuildUi(TapDeckServer server)
    {
        var html = TapDeckServer.ReadResource("TapDeck.ui.index.html");
        try
        {
            using var gen = new QRCodeGenerator();
            using var data = gen.CreateQrCode(server.PairUrl(), QRCodeGenerator.ECCLevel.M);
            var png = new PngByteQRCode(data).GetGraphic(8);
            html = html.Replace("__QR_DATA_URI__",
                "data:image/png;base64," + Convert.ToBase64String(png));
        }
        catch (Exception ex) { Log("QR failed: " + ex.Message); }
        return html.Replace("__PAIR_URL__", server.PairUrl());
    }

    private static void Log(string message)
    {
        try
        {
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TapDeck");
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, "log.txt"),
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + message + Environment.NewLine);
        }
        catch { }
    }
}
