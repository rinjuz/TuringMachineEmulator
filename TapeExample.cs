namespace TuringMachineEmulator;

internal sealed class TapeExample
{
    private readonly Dictionary<string, string> titles = new(StringComparer.OrdinalIgnoreCase);
    internal string TapePath { get; }

    private TapeExample(string tapePath)
    {
        TapePath = tapePath;
        var path = Path.ChangeExtension(tapePath, ".titles");
        if (!File.Exists(path)) return;
        try
        {
            foreach (var line in File.ReadLines(path))
            {
                var pair = line.Split('=', 2, StringSplitOptions.TrimEntries);
                if (pair.Length == 2 && pair[0].Length > 0 && pair[1].Length > 0)
                    titles[pair[0]] = pair[1];
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    internal string Title(string language) =>
        titles.GetValueOrDefault(language) ?? titles.GetValueOrDefault("en")
        ?? Path.GetFileNameWithoutExtension(TapePath);

    internal static TapeExample[] Discover(string directory)
    {
        try
        {
            return Directory.EnumerateFiles(directory, "*.txt")
                .Where(path => File.Exists(Path.ChangeExtension(path, ".tm")))
                .Order(StringComparer.OrdinalIgnoreCase)
                .Select(path => new TapeExample(path)).ToArray();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            return [];
        }
    }
}
