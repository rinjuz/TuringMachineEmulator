using TuringMachineEmulator;

static void Check(bool ok)
{
    if (!ok) throw new Exception("Test failed");
}

var folder = Directory.CreateTempSubdirectory("TapeExamples-");
try
{
    Check(TapeExample.Discover(folder.FullName).Length == 0);
    string sample = Path.Combine(folder.FullName, "My machine");
    File.WriteAllText(sample + ".txt", "0");
    Check(TapeExample.Discover(folder.FullName).Length == 0);
    File.WriteAllText(sample + ".tm", "q0 0 1 S HALT");
    Check(TapeExample.Discover(folder.FullName).Single().Title("ru") == "My machine");
    File.WriteAllText(sample + ".titles", "en=Custom\nru=Пример\nbad line\nfr= ");
    var entry = TapeExample.Discover(folder.FullName).Single();
    Check(entry.Title("ru") == "Пример" && entry.Title("fr") == "Custom");
    Check(entry.TapePath == sample + ".txt");
    Console.WriteLine("Example discovery OK");

    var tape = new Machine(["0", "0"], "q0 0 1 R q1\nq1 0 1 S HALT");
    tape.Step();
    string snapshot = Path.Combine(folder.FullName, "snapshot.txt");
    tape.Save(snapshot);
    Check(tape.Steps == 1 && tape.Head == 1 && tape.State == "q1");
    tape.Step();
    Check(string.Concat(tape.Lines()) == "11");
    Check(string.Concat(File.ReadAllLines(snapshot)) == "10");
    Console.WriteLine("Tape snapshot OK");
}
finally { folder.Delete(true); }

foreach (var (name, expected) in new[] { ("01-Increment","100_"), ("02-Invert","10010_"),
    ("03-Unary","11111__"), ("04-Overflow","1000_") })
{
    string path = Path.Combine(AppContext.BaseDirectory, "Examples", name);
    var input = File.ReadAllLines(path + ".txt");
    var code = File.ReadAllText(path + ".tm");
    var m = new Machine(input, code);
    var independent = m.Restart(code);
    while (m.Current != null && m.Steps < 100) m.Step();
    Check(m.State == "HALT" && string.Concat(m.Lines()) == expected);
    Check(independent.Steps == 0 && independent.Lines().SequenceEqual(input));
    string copy = Path.GetTempFileName();
    try
    {
        m.Save(copy);
        Check(File.ReadAllLines(copy).SequenceEqual(m.Lines()));
        while (m.Steps > 0) m.Undo();
        m.Save(copy);
        Check(m.Head == 0 && m.State == "q0" && File.ReadAllLines(copy).SequenceEqual(input));
    }
    finally { File.Delete(copy); }
    Console.WriteLine($"{name} OK");
}
var counterPath = Path.Combine(AppContext.BaseDirectory, "Examples", "05-Counter");
var counter = new Machine(File.ReadAllLines(counterPath + ".txt"), File.ReadAllText(counterPath + ".tm"));
for (int value = 0; value < 255; value++)
{
    for (int step = 0; step < 16 && counter.State != "add0"; step++) counter.Step();
    Check(counter.State == "add0" && counter.Head == 7 && counter.Current != null);
    Check(string.Concat(counter.Lines()) == Convert.ToString(value, 2).PadLeft(8, '0'));
    counter.Step();
}
for (int step = 0; step < 8 && counter.State != "HALT"; step++)
{
    Check(string.Concat(counter.Lines()) == "11111111");
    counter.Step();
}
Check(counter.State == "HALT" && counter.Current == null && string.Concat(counter.Lines()) == "11111111");
Console.WriteLine("05-Counter OK");
var empty = new Machine([], "q0 _ x L q1");
empty.Step();
Check(empty.Current == null && empty.Cell(0) == "x" && empty.Head == -1);
foreach (var invalid in new[] { "q0 1 1 X HALT", "q0 _ _ S q0\nq0 _ 1 R q1", "a" })
{
    try { _ = new Machine([], invalid); throw new Exception("Invalid rule accepted"); }
    catch (FormatException) { }
}
var windows = System.Globalization.CultureInfo.GetCultureInfo("ru-RU");
Check(Tr.Select("auto", windows) == "ru");
Check(Tr.Select("auto", System.Globalization.CultureInfo.GetCultureInfo("pt-BR")) == "pt");
Check(Tr.Select("auto", System.Globalization.CultureInfo.GetCultureInfo("fi-FI")) == "en");
var notes = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Examples"), "*.tm")
    .SelectMany(File.ReadLines).Where(line => line.Contains('#'))
    .Select(line => line.Split('#')[1].Trim()).Distinct().ToList();
var original = new Machine(["1"], "q0 1 0 R HALT # Пропускаем ноль");
original.Step();
foreach (string language in Tr.Languages.Keys)
{
    Check(Tr.Select(language, windows) == language);
    Check(original.Steps == 1 && original.Cell(0) == "0" && original.Head == 1);
    Check(original.Last!.Description.StartsWith("Пропускаем ноль"));
    foreach (var note in notes)
    {
        string translated = Tr.Note(note);
        Check(language == "ru" ? translated == note : !translated.Any(c => c >= 'А' && c <= 'я'));
    }
    Console.WriteLine($"{language} — {Tr.Get("Title")} OK");
}
Console.WriteLine("OK");
