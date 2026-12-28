using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Storage.Pickers;

namespace TuringMachineEmulator.Pages;

public sealed partial class HomePage : Page
{
    private static readonly string Examples = Path.Combine(AppContext.BaseDirectory, "Examples");
    private static readonly double[] Rates = [0.5, 1, 2, 4, 8, 16, 32];
    private readonly DispatcherTimer timer = new();
    private TextBlock[] symbols = [], indices = [];
    private readonly Dictionary<Rule, Border> rows = new();
    private Machine machine = null!;
    private string program = "", source = "";
    private string? copy;
    private bool exampleProgram;
    private nint handle;
    private MainWindow ownerWindow = null!;
    private static readonly string[] LanguageCodes = ["auto", .. Tr.Languages.Keys];
    private static readonly ElementTheme[] Themes = [ElementTheme.Default, ElementTheme.Light, ElementTheme.Dark];
    private bool updatingSettings;
    private TabViewItem tab = null!;
    private Rule? highlighted;

    public HomePage()
    {
        InitializeComponent();
        Viewport.SizeChanged += (_, e) => ArrangeWorkspace(e.NewSize.Width, e.NewSize.Height);
        Cells.SizeChanged += (_, e) => BuildTape(e.NewSize.Width);
        timer.Tick += (_, _) => Advance();
        Speed.ValueChanged += (_, _) => SetSpeed();
        Translate();
    }

    internal void Translate()
    {
        UiTitle.Text = Tr.Get("Title");
        ToolTipService.SetToolTip(SettingsButton, Tr.Get("Settings"));
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(SettingsButton, Tr.Get("Settings"));
        UiOpen.Content = Tr.Get("Open");
        ToolTipService.SetToolTip(HelpButton, Tr.Get("Help"));
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(HelpButton, Tr.Get("Help"));
        UiExamples.PlaceholderText = Tr.Get("Examples");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(UiExamples, Tr.Get("Examples"));
        if (ownerWindow != null) PopulateExamples();
        ChooseCopyLabel.Text = Tr.Get("ChooseCopy");
        TapeLabel.Text = Tr.Get("Tape");
        UiHead.Text = Tr.Get("Head");
        BackButton.Content = Tr.Get("Back");
        NextButton.Content = Tr.Get("Step");
        UiReset.Content = Tr.Get("Reset");
        UiSpeed.Text = Tr.Get("Speed");
        UiState.Text = Tr.Get("State");
        UiInstruction.Text = Tr.Get("Instruction");
        UiCopy.Text = Tr.Get("Copy");
        Disk.OffContent = Tr.Get("Memory");
        Disk.OnContent = Tr.Get("File");
        UiRules.Text = Tr.Get("Rules");
        UiLoadRules.Content = Tr.Get("LoadRules");
        UiEdit.Content = Tr.Get("Edit");
        UiColumns.Text = Tr.Get("Columns");
        SetSpeed();
        if (machine == null) return;
        BuildRules();
        Refresh();
    }

    private void OpenSettings(object sender, object args)
    {
        updatingSettings = true;
        try
        {
            LanguagePicker.Header = Tr.Get("Language");
            ThemePicker.Header = Tr.Get("Theme");
            LanguagePicker.ItemsSource = LanguageCodes.Select(code =>
                code == "auto" ? Tr.Get("Auto") : Tr.Languages[code]).ToArray();
            ThemePicker.ItemsSource = Themes.Select(theme => Tr.Get(theme.ToString())).ToArray();
            LanguagePicker.SelectedIndex = Array.IndexOf(LanguageCodes, ownerWindow.LanguageChoice);
            ThemePicker.SelectedIndex = Array.IndexOf(Themes, ownerWindow.ThemeChoice);
        }
        finally { updatingSettings = false; }
    }

    private void ChooseLanguage(object sender, SelectionChangedEventArgs args)
    {
        if (updatingSettings || LanguagePicker.SelectedIndex < 0) return;
        ownerWindow.SetLanguage(LanguageCodes[LanguagePicker.SelectedIndex]);
        FinishSettings();
    }

    private void ChooseTheme(object sender, SelectionChangedEventArgs args)
    {
        if (updatingSettings || ThemePicker.SelectedIndex < 0) return;
        ownerWindow.SetTheme(Themes[ThemePicker.SelectedIndex]);
        FinishSettings();
    }

    private void FinishSettings()
    {
        SettingsButton.Flyout.Hide();
        try { ownerWindow.SaveSettings(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { Explanation.Text = ex.Message; }
    }

    public void Attach(MainWindow window, TabViewItem owner)
    {
        ownerWindow = window;
        handle = WinRT.Interop.WindowNative.GetWindowHandle(window);
        tab = owner;
        PopulateExamples();
        // Keep the editor usable even with no examples or a malformed first file.
        Install(new Machine([], "q0 _ _ S HALT"), "q0 _ _ S HALT");
        if (window.Examples.Length > 0) Guard(() => LoadTape(window.Examples[0].TapePath));
    }

    private void OpenHelp(object sender, RoutedEventArgs e) => ownerWindow.ShowHelp();

    private void PopulateExamples()
    {
        UiExamples.Items.Clear();
        foreach (var example in ownerWindow.Examples)
        {
            var title = example.Title(Tr.Current);
            var item = new ComboBoxItem { Content = title };
            ToolTipService.SetToolTip(item, $"{title}\n{Path.GetFileName(example.TapePath)}");
            UiExamples.Items.Add(item);
        }
        UiExamples.IsEnabled = UiExamples.Items.Count > 0;
        SyncExampleSelection();
    }

    private void SyncExampleSelection()
    {
        int index = Array.FindIndex(ownerWindow.Examples, example =>
            string.Equals(example.TapePath, source, StringComparison.OrdinalIgnoreCase));
        UiExamples.SelectedIndex = index;
        ToolTipService.SetToolTip(UiExamples, index < 0
            ? Tr.Get("Examples") : ownerWindow.Examples[index].Title(Tr.Current));
    }

    private void SetSpeed()
    {
        double rate = Rates[(int)Speed.Value];
        Rate.Text = $"{rate} {Tr.Get("Rate")}";
        timer.Interval = TimeSpan.FromSeconds(1 / rate);
    }

    private static SolidColorBrush Brush(string hex) =>
        new(ColorHelper.FromArgb(255, Convert.ToByte(hex[..2], 16),
            Convert.ToByte(hex[2..4], 16), Convert.ToByte(hex[4..], 16)));

    private void ArrangeWorkspace(double width, double height)
    {
        if (width <= 0 || height <= 0) return;
        bool stacked = width < 1000;
        bool narrow = width < 660;
        UiExamples.Width = Math.Clamp(width - 32, 160, 260);
        bool scrollPage = stacked || height < 620;
        Workspace.Height = scrollPage ? double.NaN : height;
        Workspace.Padding = new Thickness(stacked ? 12 : 24, 16, stacked ? 12 : 24, 16);
        Viewport.VerticalScrollBarVisibility = scrollPage ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled;
        Grid.SetRow(Files, stacked ? 1 : 0);
        Grid.SetRow(SpeedPanel, stacked ? 1 : 0);
        Files.HorizontalAlignment = SpeedPanel.HorizontalAlignment = stacked ? HorizontalAlignment.Left : HorizontalAlignment.Right;
        Files.Orientation = Playback.Orientation = narrow ? Orientation.Vertical : Orientation.Horizontal;
        Speed.Width = narrow ? Math.Max(60, width - 295) : 150;
        TapeLabel.Visibility = narrow ? Visibility.Collapsed : Visibility.Visible;
        TapeCard.Padding = new Thickness(narrow ? 10 : 22, 16, narrow ? 10 : 22, 16);
        Statistics.Spacing = narrow ? 8 : 26;
        Statistics.Orientation = width < 370 ? Orientation.Vertical : Orientation.Horizontal;
        Details.ColumnSpacing = stacked ? 0 : 14;
        Details.RowSpacing = stacked ? 14 : 0;
        RightColumn.Width = new GridLength(stacked ? 0 : 3, GridUnitType.Star);
        Grid.SetColumn(RuleCard, stacked ? 0 : 1);
        Grid.SetRow(RuleCard, stacked ? 1 : 0);
        Grid.SetRow(ProgramButtons, width < 460 ? 1 : 0);
        RuleScroll.MaxHeight = scrollPage ? Math.Max(300, height * 0.6) : double.PositiveInfinity;
    }

    private void BuildTape(double width)
    {
        // Odd cell counts keep the head exactly in the middle.
        int count = Math.Max(3, 2 * (int)(width / 136) + 1);
        if (width <= 0 || count == symbols.Length) return;
        Cells.Children.Clear();
        Cells.ColumnDefinitions.Clear();
        symbols = new TextBlock[count];
        indices = new TextBlock[count];
        for (int i = 0; i < symbols.Length; i++)
        {
            bool center = i == symbols.Length / 2;
            Cells.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var stack = new StackPanel { Spacing = 5 };
            indices[i] = new TextBlock { HorizontalAlignment = HorizontalAlignment.Center,
                FontSize = 12, Foreground = Brush(center ? "70EDD4" : "AEC1DA") };
            symbols[i] = new TextBlock { HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center, FontSize = 26, FontFamily = new FontFamily("Consolas"),
                Foreground = Brush(center ? "12243D" : "FFFFFF") };
            stack.Children.Add(indices[i]);
            stack.Children.Add(new Border { Background = Brush(center ? "70EDD4" : "253C59"),
                Height = 56, CornerRadius = new CornerRadius(8), Child = symbols[i] });
            Grid.SetColumn(stack, i);
            Cells.Children.Add(stack);
        }
        if (machine != null) RenderTape();
    }

    private void BuildRules()
    {
        highlighted = null;
        rows.Clear();
        RulesPanel.Children.Clear();
        foreach (var rule in machine.Rules)
        {
            var stack = new StackPanel { Spacing = 3 };
            stack.Children.Add(new TextBlock { Text = rule.Code, FontFamily = new FontFamily("Consolas"),
                FontSize = 16, TextWrapping = TextWrapping.Wrap });
            stack.Children.Add(new TextBlock { Text = rule.Description, Style = (Style)Resources["NoteStyle"],
                FontSize = 13, TextWrapping = TextWrapping.Wrap });
            var row = new Border { Child = stack, Padding = new Thickness(12, 8, 12, 8),
                CornerRadius = new CornerRadius(7), Style = (Style)Resources["RuleRow"] };
            rows.Add(rule, row);
            RulesPanel.Children.Add(row);
        }
    }

    private void RenderTape()
    {
        for (int i = 0; i < symbols.Length; i++)
        {
            long index = machine.Head + i - symbols.Length / 2;
            indices[i].Text = index.ToString();
            symbols[i].Text = machine.Cell(index);
        }
    }

    private void Refresh()
    {
        var current = machine.Current;
        if (current == null) Stop();
        Status.Text = machine.State == "HALT" ? Tr.Get("Done") : current == null ? Tr.Get("Missing")
            : timer.IsEnabled ? Tr.Get("Running") : machine.Steps == 0 ? Tr.Get("Ready") : Tr.Get("Paused");
        Position.Text = $"{Tr.Get("Cell")}   {machine.Head}";
        Counter.Text = $"{Tr.Get("Steps")}   {machine.Steps}";
        StateText.Text = $"{machine.State}   /   {machine.Cell(machine.Head)}";
        Instruction.Text = current?.Code ?? (machine.State == "HALT" ? "HALT" : Tr.Get("NoRule"));
        Explanation.Text = current?.Description ?? (machine.State == "HALT" ? Tr.Get("Finished")
            : Tr.Get("Add"));
        Previous.Text = machine.Last is Rule last ? $"{Tr.Get("Last")}   {last.Code}\n{last.Description}" : Tr.Get("First");
        RunButton.Content = timer.IsEnabled ? "Ⅱ   " + Tr.Get("Pause") : "▶   " + Tr.Get("Run");
        RunButton.IsEnabled = NextButton.IsEnabled = current != null;
        BackButton.IsEnabled = machine.Steps > 0;
        StorageInfo.Text = copy ?? "";
        StorageInfo.Visibility = copy == null ? Visibility.Collapsed : Visibility.Visible;
        RenderTape();
        if (highlighted == current) return;
        if (highlighted != null) rows[highlighted].Style = (Style)Resources["RuleRow"];
        highlighted = current;
        if (current != null)
        {
            var row = rows[current];
            row.Style = (Style)Resources["ActiveRow"];
            row.StartBringIntoView();
        }
    }

    private static string NewCopy(Machine value)
    {
        string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TuringMachineEmulator", "Tapes");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.txt");
        value.Save(path);
        return path;
    }

    private void LoadTape(string path)
    {
        var companion = Path.ChangeExtension(path, ".tm");
        string code = File.Exists(companion) ? File.ReadAllText(companion) : program;
        bool example = File.Exists(companion)
            ? string.Equals(Path.GetDirectoryName(path), Examples, StringComparison.OrdinalIgnoreCase)
            : exampleProgram;
        var next = new Machine(File.ReadAllLines(path), code, example);
        copy = Disk.IsOn ? NewCopy(next) : null;
        source = path;
        SyncExampleSelection();
        exampleProgram = example;
        tab.Header = Path.GetFileName(path);
        SourceName.Text = Path.GetFileName(path);
        ToolTipService.SetToolTip(SourceName, path);
        Install(next, code);
    }

    private void Install(Machine next, string code)
    {
        Stop();
        machine = next;
        program = code;
        BuildRules();
        Refresh();
    }

    private void Apply(string code, bool example = false)
    {
        var next = machine.Restart(code, example);
        if (copy != null) next.Save(copy);
        exampleProgram = example;
        Install(next, code);
    }

    public void Stop() => timer.Stop();

    private void Advance(bool backwards = false) => Guard(() =>
    {
        if (backwards) machine.Undo();
        else machine.Step();
        if (copy != null)
        {
            try { machine.Save(copy); }
            catch
            {
                if (backwards) machine.Step();
                else machine.Undo();
                throw;
            }
        }
        Refresh();
    });

    private void Run(object sender, RoutedEventArgs e)
    {
        if (timer.IsEnabled) Stop();
        else timer.Start();
        Refresh();
    }

    private void Back(object sender, RoutedEventArgs e) { Stop(); Advance(true); }
    private void Forward(object sender, RoutedEventArgs e) { Stop(); Advance(); }
    private void Reset(object sender, RoutedEventArgs e) => Guard(() => Apply(program, exampleProgram));

    private void ChangeMode(object sender, RoutedEventArgs e)
    {
        if (machine == null || Disk.IsOn == (copy != null)) return;
        Guard(() =>
        {
            copy = Disk.IsOn ? NewCopy(machine) : null;
            Refresh();
        });
        Disk.IsOn = copy != null;
    }

    private void Example(object sender, SelectionChangedEventArgs e)
    {
        int index = UiExamples.SelectedIndex;
        if (index < 0) return;
        var path = ownerWindow.Examples[index].TapePath;
        if (string.Equals(path, source, StringComparison.OrdinalIgnoreCase)) return;
        try { LoadTape(path); }
        catch (Exception ex)
        {
            SyncExampleSelection();
            Error(ex);
        }
    }

    private async Task<string?> Pick(string extension)
    {
        Stop();
        Refresh();
        var picker = new FileOpenPicker();
        WinRT.Interop.InitializeWithWindow.Initialize(picker, handle);
        picker.FileTypeFilter.Add(extension);
        return (await picker.PickSingleFileAsync())?.Path;
    }

    private async void OpenTape(object sender, RoutedEventArgs e)
    {
        try { if (await Pick(".txt") is string path) LoadTape(path); }
        catch (Exception ex) { Error(ex); }
    }

    private async void OpenProgram(object sender, RoutedEventArgs e)
    {
        try { if (await Pick(".tm") is string path) Apply(File.ReadAllText(path)); }
        catch (Exception ex) { Error(ex); }
    }

    private async void ChooseCopy(object sender, RoutedEventArgs e)
    {
        Stop();
        Refresh();
        try
        {
            var picker = new FileSavePicker { SuggestedFileName = Path.GetFileNameWithoutExtension(source) + "-copy" };
            WinRT.Interop.InitializeWithWindow.Initialize(picker, handle);
            picker.FileTypeChoices.Add(Tr.Get("Tape") + " UTF-8", new List<string> { ".txt" });
            if (await picker.PickSaveFileAsync() is not { } file) return;
            if (file.Path.Equals(source, StringComparison.OrdinalIgnoreCase) ||
                file.Path.Split(Path.DirectorySeparatorChar).Contains("Examples", StringComparer.OrdinalIgnoreCase))
                throw new IOException(Tr.Get("Choose"));
            machine.Save(file.Path);
            copy = file.Path;
            Refresh();
        }
        catch (Exception ex) { Error(ex); }
    }

    private async void Edit(object sender, RoutedEventArgs e)
    {
        Stop();
        Refresh();
        var displayed = exampleProgram ? string.Join("\n", program.ReplaceLineEndings("\n").Split('\n').Select(line =>
        {
            int index = line.IndexOf('#');
            return index < 0 ? line : line[..(index + 1)] + " " + Tr.Note(line[(index + 1)..].Trim());
        })) : program;
        var editor = new TextBox { Text = displayed, AcceptsReturn = true, MinWidth = 420, Height = 280,
            FontFamily = new FontFamily("Consolas"), TextWrapping = TextWrapping.Wrap };
        var message = new TextBlock { TextWrapping = TextWrapping.Wrap, Style = (Style)Resources["WarningStyle"] };
        var panel = new StackPanel { Spacing = 10 };
        panel.Children.Add(new TextBlock { TextWrapping = TextWrapping.Wrap, Text = Tr.Get("HelpSample") + "\n" + Tr.Get("Hint") + "\nq0 → HALT" });
        panel.Children.Add(editor);
        panel.Children.Add(message);
        var dialog = new ContentDialog { XamlRoot = XamlRoot, RequestedTheme = ActualTheme, Title = Tr.Get("Editor"),
            Content = panel, PrimaryButtonText = Tr.Get("Apply"), CloseButtonText = Tr.Get("Cancel") };
        dialog.PrimaryButtonClick += (_, args) =>
        {
            try
            {
                var edited = editor.Text.ReplaceLineEndings("\n");
                if (edited == displayed.ReplaceLineEndings("\n")) Apply(program, exampleProgram);
                else Apply(edited);
            }
            catch (Exception ex) { args.Cancel = true; message.Text = ex.Message; }
        };
        await dialog.ShowAsync();
    }

    private void Guard(Action action)
    {
        try { action(); }
        catch (Exception ex) { Error(ex); }
    }

    private void Error(Exception ex)
    {
        Stop();
        if (machine != null) Refresh();
        Status.Text = Tr.Get("Error");
        Explanation.Text = ex.Message;
    }
}
