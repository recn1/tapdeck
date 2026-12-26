using System.Text.Json;
using System.Text.Json.Serialization;

namespace TapDeck;

public sealed class DeckButton
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string Icon { get; set; } = "▣";
    public string Label { get; set; } = "Gomb";
    public string Style { get; set; } = "";
    /// <summary>obs-stream | obs-record | obs-scene | obs-mute | hotkey | app | url | media</summary>
    public string Action { get; set; } = "hotkey";
    public string Value { get; set; } = "";
    public string Group { get; set; } = "";
}

public sealed class TapDeckConfig
{
    public string Token { get; set; } = Guid.NewGuid().ToString("N")[..12];
    public int Port { get; set; } = 4790;
    public string ObsHost { get; set; } = "127.0.0.1";
    public int ObsPort { get; set; } = 4455;
    public string ObsPassword { get; set; } = "";
    public bool AutoStartStreamApp { get; set; } = true;
    public string StreamApp { get; set; } = "obs";
    public string Theme { get; set; } = "gold";
    public string Language { get; set; } = "auto";
    public string StreamlabsToken { get; set; } = "";
    public string TeamSpeakApiKey { get; set; } = "";
    public List<DeckButton> Buttons { get; set; } = DefaultButtons();

    public static List<DeckButton> DefaultButtons() => new()
    {
        new() { Icon = "●", Label = "Élő adás", Style = "live", Action = "obs-stream" },
        new() { Icon = "▣", Label = "Jelenet 1", Style = "gold", Action = "obs-scene", Value = "Jelenet" },
        new() { Icon = "▣", Label = "Jelenet 2", Action = "obs-scene", Value = "Jelenet 2" },
        new() { Icon = "🎙", Label = "Némítás", Action = "obs-mute", Value = "Mic/Aux" },
        new() { Icon = "⏺", Label = "Felvétel", Action = "obs-record" },
        new() { Icon = "🎧", Label = "Discord", Action = "url", Value = "discord://" },
        new() { Icon = "🎵", Label = "Spotify", Action = "url", Value = "spotify:" },
        new() { Icon = "⏯", Label = "Lejátszás", Action = "media", Value = "playpause" },
    };

    private static string Path_ => System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TapDeck", "config.json");

    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static TapDeckConfig Load()
    {
        try
        {
            if (File.Exists(Path_))
                return JsonSerializer.Deserialize<TapDeckConfig>(File.ReadAllText(Path_), Json) ?? new();
        }
        catch { /* corrupt config falls back to defaults */ }
        var cfg = new TapDeckConfig();
        cfg.Save();
        return cfg;
    }

    public void Save()
    {
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path_)!);
        File.WriteAllText(Path_, JsonSerializer.Serialize(this, Json));
    }

    public static string ToJson(object value) => JsonSerializer.Serialize(value, Json);
    public static T? FromJson<T>(string json) => JsonSerializer.Deserialize<T>(json, Json);
}
