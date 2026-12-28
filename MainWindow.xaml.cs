// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TuringMachineEmulator.Pages;

namespace TuringMachineEmulator
{
    public sealed partial class MainWindow : Window
    {
        private static readonly string Preference = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TuringMachineEmulator", "language.txt");

        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        private static extern ushort GetUserDefaultUILanguage();

        private static readonly string[] Choices = ["auto", .. Tr.Languages.Keys];

        private void SetLanguage(string choice)
        {
            var culture = System.Globalization.CultureInfo.GetCultureInfo(GetUserDefaultUILanguage());
            Tr.Select(choice, culture);
            Title = Tr.Get("Title");
            ((ComboBoxItem)LanguagePicker.Items[0]).Content = Tr.Get("Auto");
            ToolTipService.SetToolTip(LanguagePicker, Tr.Get("Language"));
            Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(LanguagePicker, Tr.Get("Language"));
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

        private void InitLanguage()
        {
            string choice = "auto";
            try { if (File.Exists(Preference)) choice = File.ReadAllText(Preference).Trim(); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            { System.Diagnostics.Debug.WriteLine(ex); }
            foreach (var code in Choices)
                LanguagePicker.Items.Add(new ComboBoxItem { Content = Tr.Languages.GetValueOrDefault(code, "") });
            LanguagePicker.SelectedIndex = Math.Max(0, Array.IndexOf(Choices, choice));
            SetLanguage(Choices[LanguagePicker.SelectedIndex]);
            LanguagePicker.SelectionChanged += (_, _) =>
            {
                if (LanguagePicker.SelectedIndex < 0) return;
                var selected = Choices[LanguagePicker.SelectedIndex];
                SetLanguage(selected);
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(Preference)!);
                    File.WriteAllText(Preference, selected);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                { ToolTipService.SetToolTip(LanguagePicker, ex.Message); }
            };
        }

        public MainWindow()
        {
            InitializeComponent();
            InitLanguage();

            // Extend content into the title bar and use the TabView's
            // drag region so the tab strip acts as the title bar area.
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(CustomDragRegion);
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
