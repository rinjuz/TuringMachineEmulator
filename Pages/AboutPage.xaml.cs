// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Microsoft.UI.Xaml.Controls;

namespace TuringMachineEmulator.Pages
{
    public sealed partial class AboutPage : Page
    {
        public AboutPage()
        {
            InitializeComponent();
            Translate();
        }

        internal void Translate()
        {
            UiHelpTitle.Text = Tr.Get("HelpTitle");
            UiHelpTabs.Text = Tr.Get("HelpTabs");
            UiHelpTape.Text = Tr.Get("HelpTape");
            UiHelpInput.Text = Tr.Get("HelpInput");
            UiHelpStart.Text = Tr.Get("HelpStart");
            UiHelpExamples.Text = Tr.Get("HelpExamples");
            UiHelpProgram.Text = Tr.Get("HelpProgram");
            UiHelpSample.Text = Tr.Get("HelpSample");
            UiHelpRules.Text = Tr.Get("HelpRules");
            UiHelpSave.Text = Tr.Get("HelpSave");
        }
    }
}
