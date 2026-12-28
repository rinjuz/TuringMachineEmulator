**English** · [Русский](docs/README.ru.md) · [Deutsch](docs/README.de.md) · [Français](docs/README.fr.md) · [Español](docs/README.es.md) · [Português](docs/README.pt.md) · [简体中文](docs/README.zh.md) · [日本語](docs/README.ja.md)

# Turing Machine Emulator

A Windows desktop simulator for learning how a Turing machine works. Watch the head move across a two-way tape, inspect the active transition, and step backward to see exactly what a rule changed.

Built with C#, WinUI 3, and .NET 10.

![A carry moving left during binary addition in dark mode](docs/screenshots/en-increment.png)

## Try your first program

1. Launch `TuringMachineEmulator.exe` from the published folder, or [build it from source](#build-and-run).
2. Select **Examples → Add one**. Opening a tape resets the machine to step 0 in q0.
3. Choose **Reset** to see the original input, `011`. Select **Step** to move through the program or **Run** to let it execute automatically.
4. Watch the head find the right edge, then carry a one back to the left. The machine stops at `100`, the binary representation of 4.
5. Select **Back** to undo the final transition. The tape, head position, and machine state all return to their previous values.

Use the speed slider to run at 0.5 to 32 transitions per second. Each tab has its own tape, rules, speed, and history. Press **+** to open another machine. Running tabs continue in the background.

## Examples

Each example pairs a UTF-8 tape with an editable transition program.

| Example | Input | Result | Files |
| --- | --- | --- | --- |
| Add one | `011` | `100` | [Tape](Examples/01-Increment.txt) · [Rules](Examples/01-Increment.tm) |
| Invert bits | `01101` | `10010` | [Tape](Examples/02-Invert.txt) · [Rules](Examples/02-Invert.tm) |
| Unary sum | `111+11` | `11111` | [Tape](Examples/03-Unary.txt) · [Rules](Examples/03-Unary.tm) |
| Extra bit | `111` | `1000` | [Tape](Examples/04-Overflow.txt) · [Rules](Examples/04-Overflow.tm) |
| Binary counter | `00000000` | `11111111` | [Tape](Examples/05-Counter.txt) · [Rules](Examples/05-Counter.tm) |

To add an example, put a matching .txt and .tm pair in Examples and restart. An optional [.titles](Examples/01-Increment.titles) file with the same base name supplies labels, one per line (en=My example). Click **?** beside the gear to open Help in a separate window.

The table omits surrounding blank cells. The counter visits all 256 byte values and halts at `FF` without wrapping to zero. Read each completed value in state `add0` and the final value in `HALT`. A single increment can take several transitions.

![The eight-bit counter halted at 11111111 in light mode](docs/screenshots/en-counter.png)

## Write your own machine

Create two files with the same base name in one folder. Open the `.txt` file with **Open tape** to load both. If the matching `.tm` file is missing, the tab keeps its current program.

### Tape file

Save the following as `flip.txt` to represent the three cells `101`.

```text
1
0
1
```

Each line contains one Unicode symbol. An empty line or `_` represents a blank cell. Whitespace and `#` are reserved. The head starts at cell 0, and the tape can grow in either direction.

### Transition file

Save this program as `flip.tm`. It changes `101` to `010`.

```text
q0 0 1 R q0    # Replace zero with one
q0 1 0 R q0    # Replace one with zero
q0 _ _ S HALT  # Stop at the first blank
```

Each rule has five fields separated by whitespace. A comment beginning with `#` is optional.

| Field | Meaning |
| --- | --- |
| Current state | The machine starts in `q0`. |
| Read | Symbol required under the head. |
| Write | Symbol to write. Use `_` to erase. |
| Move | `L` moves left, `R` moves right, and `S` stays in place. |
| Next state | State after the move. `HALT` ends execution. |

Define at most one rule per state and symbol pair. A missing transition stops the machine and displays a diagnostic. Use **Open .tm** to load another program or **Edit** to change the current rules. Applying changes resets the tape and clears the step history.

## Save your work

The simulator works on a copy and leaves the original examples unchanged.

- **In memory** keeps the tape in the tab until you close it.
- In Working copy, select **Choose file…** and specify a TXT file to save the current tape. The file updates after each step, undo or reset. Switching to file mode directly creates a copy automatically.
- The file contains only the tape. The first line corresponds to the leftmost recorded cell. The program, head position, and execution history are separate from the tape.

## Language and theme

The interface follows the Windows display language by default and falls back to English. Click the gear beside the simulator title and choose **Language** to switch all tabs without resetting the machines. The app remembers your choice. Select **Use Windows language** to restore automatic selection.

Under **Theme**, choose **Use Windows theme** (the default), **Light**, or **Dark**. Automatic mode follows Windows while the app is running. Manual choices apply to all tabs and persist across restarts.

Supported languages include English, Russian, German, French, Spanish, Portuguese, Simplified Chinese, and Japanese. Translation files live in [Locales](Locales).

## Build and run

Use Windows with a .NET SDK that supports .NET 10, the Windows SDK for target 10.0.26100.0, and the WinUI development tools. Open [TuringMachineEmulator.slnx](TuringMachineEmulator.slnx) in Visual Studio, select **x64**, and run the project.

To publish a self-contained x64 build from PowerShell, run these commands in the project directory.

```powershell
dotnet publish .\TuringMachineEmulator.csproj -c Release -p:Platform=x64 -p:PublishProfile=FolderProfile --self-contained true -o .\Publish
.\Publish\TuringMachineEmulator.exe
```

Distribute the entire `Publish` folder, including its runtime libraries, assets, and examples.

### Run the checks

```powershell
dotnet run --project .\Checks\Checks.csproj
```

The checks cover the example programs, undo, tape export, independent machines, invalid rules, language selection, and translated example comments.
