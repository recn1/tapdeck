using System.Diagnostics;

namespace TapDeck;

public sealed class StreamApp
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "●";
    public bool Installed { get; set; }
    public bool Running { get; set; }
    public string Path { get; set; } = "";
    public string Control { get; set; } = "";
}

public static class StreamApps
{
    private sealed record Candidate(string Id, string Name, string Icon, string Control,
        string[] ProcessNames, string[] Paths);

    private static string Pf => Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
    private static string Pf86 => Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
    private static string Local => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    private static Candidate[] Candidates() => new[]
    {
        new Candidate("obs", "OBS Studio", "●", "Teljes vezérlés (élő, felvétel, jelenet, némítás)",
            new[] { "obs64", "obs32", "obs" },
            new[]
            {
                Path.Combine(Pf, "obs-studio", "bin", "64bit", "obs64.exe"),
                Path.Combine(Pf86, "obs-studio", "bin", "32bit", "obs32.exe"),
                "/usr/bin/obs", "/usr/local/bin/obs",
                "/Applications/OBS.app/Contents/MacOS/OBS",
            }),
        new Candidate("streamlabs", "Streamlabs Desktop", "◆", "Élő, felvétel, jelenet (API token kell)",
            new[] { "Streamlabs OBS", "Streamlabs Desktop" },
            new[]
            {
                Path.Combine(Pf, "Streamlabs OBS", "Streamlabs OBS.exe"),
                Path.Combine(Local, "Programs", "streamlabs", "Streamlabs Desktop.exe"),
                Path.Combine(Local, "Programs", "Streamlabs OBS", "Streamlabs OBS.exe"),
            }),
        new Candidate("vmix", "vMix", "▣", "Indítás + élő/felvétel vezérlés",
            new[] { "vmix64", "vmix" },
            new[]
            {
                Path.Combine(Pf86, "vMix", "vmix64.exe"),
                Path.Combine(Pf, "vMix", "vmix64.exe"),
            }),
        new Candidate("xsplit", "XSplit Broadcaster", "✕", "Indítás + gyorsbillentyűk",
            new[] { "XSplit.Core", "XSplit" },
            new[]
            {
                Path.Combine(Pf, "SplitmediaLabs", "XSplit Broadcaster", "XSplit.Core.exe"),
                Path.Combine(Pf86, "SplitmediaLabs", "XSplit Broadcaster", "XSplit.Core.exe"),
            }),
        new Candidate("prism", "PRISM Live Studio", "◈", "Indítás + gyorsbillentyűk",
            new[] { "PRISMLiveStudio" },
            new[]
            {
                Path.Combine(Pf, "PRISM Live Studio", "PRISMLiveStudio.exe"),
                Path.Combine(Local, "Programs", "PRISM Live Studio", "PRISMLiveStudio.exe"),
            }),
        new Candidate("teamspeak", "TeamSpeak", "🎙", "Némítás, süketítés (ClientQuery)",
            new[] { "ts3client_win64", "ts3client_win32", "TeamSpeak" },
            new[]
            {
                Path.Combine(Pf, "TeamSpeak 3 Client", "ts3client_win64.exe"),
                Path.Combine(Pf86, "TeamSpeak 3 Client", "ts3client_win32.exe"),
                Path.Combine(Local, "Programs", "TeamSpeak", "TeamSpeak.exe"),
                "/usr/bin/teamspeak3", "/usr/bin/ts3client",
            }),
        new Candidate("twitch", "Twitch Studio", "▤", "Indítás + gyorsbillentyűk",
            new[] { "Twitch Studio" },
            new[]
            {
                Path.Combine(Local, "Programs", "Twitch Studio", "Twitch Studio.exe"),
                Path.Combine(Pf, "Twitch Studio", "Twitch Studio.exe"),
            }),
    };

    public static List<StreamApp> Detect()
    {
        var running = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var p in Process.GetProcesses())
            {
                try { running.Add(p.ProcessName); } catch { }
            }
        }
        catch { }

        return Candidates().Select(c =>
        {
            var path = c.Paths.FirstOrDefault(File.Exists) ?? "";
            return new StreamApp
            {
                Id = c.Id,
                Name = c.Name,
                Icon = c.Icon,
                Control = c.Control,
                Path = path,
                Installed = path.Length > 0,
                Running = c.ProcessNames.Any(running.Contains),
            };
        }).ToList();
    }

    public static StreamApp? Find(string id) => Detect().FirstOrDefault(a => a.Id == id);

    public static string Launch(string id)
    {
        var app = Find(id);
        if (app == null) return "Ismeretlen program.";
        if (!app.Installed) return app.Name + " nincs telepítve ezen a gépen.";
        if (app.Running) return app.Name + " már fut.";
        try
        {
            var psi = new ProcessStartInfo(app.Path) { UseShellExecute = true };
            var dir = Path.GetDirectoryName(app.Path);
            if (!string.IsNullOrEmpty(dir)) psi.WorkingDirectory = dir;
            Process.Start(psi);
            return app.Name + " elindítva.";
        }
        catch (Exception ex)
        {
            return app.Name + " indítása nem sikerült: " + ex.Message;
        }
    }
}
