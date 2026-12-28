using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Threading;
using DeltaSetup.Gui.Dialogs;

namespace DeltaSetup.Gui.Pages;

public partial class WelcomePage : UserControl, IWizardPage {
	private const string WelcomeTxtUri = "avares://DeltaSetup.Gui/Assets/welcome.txt";

	public string Title => Strings.WelcomeTitle;
	public string Subtitle => Strings.WelcomeSubtitle;
	public string NextText => Strings.WelcomeStartButton;
	public bool ShowBack => false;
	public string ExtraButtonText => Strings.AboutButton;

	public async Task OnExtraButtonAsync() {
		if (TopLevel.GetTopLevel(this) is Window owner) {
			await new AboutDialog { Icon = owner.Icon }.ShowDialog(owner);
		}
	}

	public WelcomePage() {
		InitializeComponent();

		IntroText.Text = Strings.WelcomePageDown;
		OutroText.Text = Strings.WelcomeBottomText;
		WelcomeBox.Text = LoadTxt();
	}

	public void OnShown() {
		// Focus the text so Page Down scrolls it immediately, as on the old welcome page.
		Dispatcher.UIThread.Post(() => WelcomeBox.Focus());
	}

	private static string LoadTxt() {
		try {
			using var stream = AssetLoader.Open(new Uri(WelcomeTxtUri));
			using var reader = new StreamReader(stream, Encoding.UTF8);
			return reader.ReadToEnd();
		} catch (IOException) {
			return Strings.WelcomeTxtMissing;    // a missing asset shows up as a visible message
		}
	}
}