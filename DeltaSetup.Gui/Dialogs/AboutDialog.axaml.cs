using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace DeltaSetup.Gui.Dialogs;

// Name, version and owner come from the built program, so the .csproj is the only place to edit them.
public partial class AboutDialog : Window {
	public AboutDialog() {
		InitializeComponent();

		var assembly = typeof(AboutDialog).Assembly;
		var product = assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product;
		var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

		Title = Strings.AboutTitle;
		NameText.Text = $"{product}\n{Strings.AboutVersion(version)}";
		CopyrightText.Text = assembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright;
		CompanyText.Text = assembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company;
		LicenseText.Text = Strings.AboutLicense;
		DisclaimerText.Text = Strings.AboutDisclaimer;
		LicenseButton.Content = Strings.LicenseButton;
		NoticesButton.Content = Strings.NoticesButton;
		OkButton.Content = Strings.Ok;

		var metadata = assembly.GetCustomAttributes<AssemblyMetadataAttribute>().ToDictionary(a => a.Key, a => a.Value);
		var url = metadata.GetValueOrDefault("SourceUrl");

		SourceLink.Content = Strings.SourceCodeLink;
		SourceLink.IsVisible = !string.IsNullOrEmpty(url);

		if (!string.IsNullOrEmpty(url)) {
			SourceLink.NavigateUri = new Uri(url);
		}
	}

	private async void OnLicense(object? sender, RoutedEventArgs e) => await ShowText(Strings.LicenseButton, "DeltaSetup.License");

	private async void OnNotices(object? sender, RoutedEventArgs e) => await ShowText(Strings.NoticesButton, "DeltaSetup.Notices");

	private System.Threading.Tasks.Task ShowText(string title, string resource) =>
		new TextViewerDialog(title, resource) { Icon = Icon }.ShowDialog(this);

	private void OnOk(object? sender, RoutedEventArgs e) => Close();
}
