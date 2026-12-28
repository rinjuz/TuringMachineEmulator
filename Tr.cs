using System.Globalization;
using System.Text.Json;

namespace TuringMachineEmulator;

internal static class Tr
{
    internal static readonly Dictionary<string, string> Languages = new()
    {
        ["en"] = "English", ["ru"] = "Русский", ["de"] = "Deutsch",
        ["fr"] = "Français", ["es"] = "Español", ["pt"] = "Português",
        ["zh"] = "简体中文", ["ja"] = "日本語"
    };

    private static readonly Dictionary<string, string> English = Read("en");
    private static Dictionary<string, string> strings = English;
    internal static string Current { get; private set; } = "en";
    private static readonly Dictionary<string, string> Notes = Read("ru")
        .Where(pair => pair.Key.StartsWith("Note", StringComparison.Ordinal))
        .ToDictionary(pair => pair.Value, pair => pair.Key);

    private static Dictionary<string, string> Read(string language)
    {
        using var stream = typeof(Tr).Assembly.GetManifestResourceStream($"Locales.{language}.json")
            ?? throw new InvalidOperationException(language);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(stream)!;
    }

    internal static string Select(string? choice, CultureInfo systemLanguage)
    {
        string code = Languages.ContainsKey(choice ?? "") ? choice! : systemLanguage.TwoLetterISOLanguageName;
        if (!Languages.ContainsKey(code)) code = "en";
        strings = code == "en" ? English : Read(code);
        Current = code;
        return code;
    }

    internal static string Get(string key) => strings.TryGetValue(key, out var value) ? value : English[key];
    internal static string Format(string key, params object[] args) => string.Format(Get(key), args);

    internal static string Note(string text)
    {
        if (Notes.TryGetValue(text, out var key)) return Get(key);
        for (int bit = 1; bit <= 7; bit++)
        {
            int pos = text.LastIndexOf((char)('0' + bit));
            if (pos >= 0 && Notes.TryGetValue(text.Remove(pos, 1).Insert(pos, "{0}"), out key))
                return Format(key, bit);
        }
        return text;
    }
}
