// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Microsoft.UI.Windowing;
using Windows.UI.ViewManagement;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TuringMachineEmulator.Pages;

namespace TuringMachineEmulator
{
    public sealed partial class MainWindow : Window
    {
        private static readonly string SettingsDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TuringMachineEmulator");

        private readonly UISettings systemSettings = new();
        internal string LanguageChoice { get; private set; } = "auto";
        internal ElementTheme ThemeChoice { get; private set; } = ElementTheme.Default;

        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        private static extern ushort GetUserDefaultUILanguage();

        internal void SetLanguage(string choice)
        {
            var culture = System.Globalization.CultureInfo.GetCultureInfo(GetUserDefaultUILanguage());
            LanguageChoice = Tr.Languages.ContainsKey(choice) ? choice : "auto";
            Tr.Select(LanguageChoice, culture);
            Title = Tr.Get("Title");
            foreach (TabViewItem tab in TabControl.TabItems)
            {
                if (tab.Content is not Frame frame) continue;
                if (frame.Content is HomePage home) home.Translate();
                if (frame.Content is AboutPage about)
                {
                    tab.Header = Tr.Get("Help");
                    about.Translate();
                }
            }
        }

        internal void SetTheme(ElementTheme choice)
        {
            ThemeChoice = choice;
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            var background = systemSettings.GetColorValue(UIColorType.Background);
            var systemTheme = background.R + background.G + background.B < 384
                ? ElementTheme.Dark : ElementTheme.Light;
            var theme = ThemeChoice == ElementTheme.Default ? systemTheme : ThemeChoice;
            Root.RequestedTheme = theme;
            AppWindow.TitleBar.ButtonForegroundColor = theme == ElementTheme.Dark
                ? Microsoft.UI.Colors.White : Microsoft.UI.Colors.Black;
        }

        private void OnSystemColorsChanged(UISettings sender, object args)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                if (ThemeChoice == ElementTheme.Default) ApplyTheme();
            });
        }

        private static string ReadSetting(string file)
        {
            try { return File.ReadAllText(Path.Combine(SettingsDirectory, file)).Trim(); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            { return "auto"; }
        }

        internal void SaveSettings()
        {
            Directory.CreateDirectory(SettingsDirectory);
            File.WriteAllText(Path.Combine(SettingsDirectory, "language.txt"), LanguageChoice);
            File.WriteAllText(Path.Combine(SettingsDirectory, "theme.txt"), ThemeChoice.ToString());
        }

        public MainWindow()
        {
            InitializeComponent();
            SetLanguage(ReadSetting("language.txt"));

            // Extend content into the title bar and use the TabView's
            // drag region so the tab strip acts as the title bar area.
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(CustomDragRegion);
            SetTheme(ReadSetting("theme.txt") switch
            {
                "Dark" => ElementTheme.Dark,
                "Light" => ElementTheme.Light,
                _ => ElementTheme.Default
            });
            systemSettings.ColorValuesChanged += OnSystemColorsChanged;
            AppWindow.SetIcon(System.IO.Path.Combine(System.AppContext.BaseDirectory, "Assets", "AppIcon.ico"));

            // Reserve space at the right edge of the tab strip for the system
            // caption buttons, scaled to the current DPI so they don't overlap
            // tabs on high-DPI displays.
            AppWindow.Changed += OnAppWindowChanged;
            UpdateCaptionButtonInset();

            // Add a few default tabs on startup.
            AddTab(Tr.Get("Title"), typeof(HomePage));
            AddTab(Tr.Get("Help"), typeof(AboutPage));
            TabControl.SelectedIndex = 0;
            Closed += (_, _) =>
            {
                systemSettings.ColorValuesChanged -= OnSystemColorsChanged;
                foreach (TabViewItem tab in TabControl.TabItems)
                    if (tab.Content is Frame { Content: HomePage page }) page.Stop();
            };
        }

        private void OnAppWindowChanged(AppWindow sender, AppWindowChangedEventArgs args)
        {
            if (args.DidSizeChange || args.DidPositionChange)
            {
                UpdateCaptionButtonInset();
            }
        }

        private void UpdateCaptionButtonInset()
        {
            // RightInset is in physical pixels; convert to DIPs.
            double scale = (Content as FrameworkElement)?.XamlRoot?.RasterizationScale ?? 1.0;
            if (scale <= 0)
            {
                scale = 1.0;
            }

            CustomDragRegion.MinWidth = AppWindow.TitleBar.RightInset / scale;
        }

        /// <summary>
        /// Creates a new tab with the given header and navigates it to the specified page type.
        /// </summary>
        private TabViewItem AddTab(string header, System.Type pageType)
        {
            var tab = new TabViewItem
            {
                Header = header,
                IconSource = new SymbolIconSource { Symbol = Symbol.Document }
            };

            var frame = new Frame();
            frame.Navigate(pageType);
            tab.Content = frame;
            if (frame.Content is HomePage page)
                page.Attach(this, tab);

            TabControl.TabItems.Add(tab);
            return tab;
        }

        /// <summary>
        /// Called when the user clicks the "+" button to add a new tab.
        /// </summary>
        private void TabControl_AddTabButtonClick(TabView sender, object args)
        {
            var tab = AddTab(Tr.Get("Title"), typeof(HomePage));
            sender.SelectedItem = tab;
        }

        /// <summary>
        /// Called when a tab's close button is clicked.
        /// Closes the window if the last tab is removed.
        /// </summary>
        private void TabControl_TabCloseRequested(TabView sender, TabViewTabCloseRequestedEventArgs args)
        {
            if (args.Tab.Content is Frame { Content: HomePage page }) page.Stop();
            sender.TabItems.Remove(args.Tab);

            if (sender.TabItems.Count == 0)
            {
                Close();
            }
        }
    }
}
