using System.Text;

namespace TuringMachineEmulator;

public record Rule(string State, string Read, string Write, string Move, string Next, string Note)
{
    public string Code => $"{State}  {Read}  →  {Write}  {Move}  {Next}";
    public bool Example { get; init; }
    public string Action => string.Join(" · ",
        Write == "_" ? Tr.Get("Erase") : Tr.Format("Write", Write),
        Tr.Get(Move), Next == "HALT" ? Tr.Get("Stop") : Tr.Format("Next", Next));
    public string Description => Note.Length == 0 ? Action : $"{(Example ? Tr.Note(Note) : Note)} · {Action}";
}

public sealed class Machine
{
    private readonly Dictionary<(string, string), Rule> rules = new();
    private readonly Dictionary<long, string> tape = new();
    private readonly Stack<(long Head, long Left, long Right, Rule Rule)> history = new();
    private readonly string[] original;
    private long left, right;
    public long Head { get; private set; }
    public string State { get; private set; } = "q0";
    public int Steps => history.Count;
    public IEnumerable<Rule> Rules => rules.Values;
    public Rule? Current => rules.GetValueOrDefault((State, Cell(Head)));
    public Rule? Last => history.TryPeek(out var item) ? item.Rule : null;
    public string Cell(long position) => tape.GetValueOrDefault(position, "_");

    public Machine(string[] lines, string program, bool example = false)
    {
        original = lines;
        int n = 0;
        foreach (var line in program.Split('\n'))
        {
            n++;
            var parts = line.Split('#', 2);
            var fields = parts[0].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (fields.Length == 0) continue;
            if (fields.Length != 5 || fields[0] == "HALT" || fields[3] is not ("L" or "R" or "S")
                || !Symbol(fields[1]) || !Symbol(fields[2]))
                throw new FormatException(Tr.Format("Invalid", n));
            var rule = new Rule(fields[0], fields[1], fields[2], fields[3], fields[4],
                parts.Length == 2 ? parts[1].Trim() : "") { Example = example };
            if (!rules.TryAdd((rule.State, rule.Read), rule))
                throw new FormatException(Tr.Format("Duplicate", n, rule.State, rule.Read));
        }
        if (!Rules.Any(r => r.State == "q0")) throw new FormatException(Tr.Get("Start"));
        right = Math.Max(0, lines.Length - 1);
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i] == "") continue;
            if (!Symbol(lines[i])) throw new FormatException(Tr.Format("Symbol", i + 1));
            Write(i, lines[i]);
        }
    }

    private static bool Symbol(string s) => s != "#" && !string.IsNullOrWhiteSpace(s)
        && s.EnumerateRunes().Count() == 1;

    private void Write(long index, string symbol)
    {
        if (symbol == "_") tape.Remove(index);
        else tape[index] = symbol;
    }

    public void Step()
    {
        if (Current is not Rule rule) return;
        history.Push((Head, left, right, rule));
        Write(Head, rule.Write);
        left = Math.Min(left, Head);
        right = Math.Max(right, Head);
        State = rule.Next;
        Head += rule.Move switch { "L" => -1, "R" => 1, _ => 0 };
    }

    public void Undo()
    {
        if (!history.TryPop(out var previous)) return;
        (Head, left, right) = (previous.Head, previous.Left, previous.Right);
        State = previous.Rule.State;
        Write(Head, previous.Rule.Read);
    }

    public Machine Restart(string program, bool example = false) => new(original, program, example);

    public IEnumerable<string> Lines()
    {
        for (long i = left; i <= right; i++) yield return Cell(i);
    }

    public void Save(string path)
    {
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllLines(temp, Lines());
            File.Move(temp, path, true);
        }
        finally { File.Delete(temp); }
    }
}
