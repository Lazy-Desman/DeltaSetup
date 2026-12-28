using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace DeltaSetup.Gui.Dialogs;

// Shows one of the long texts embedded in the program.
public partial class TextViewerDialog : Window {
	// For the XAML loader
	public TextViewerDialog() {
		InitializeComponent();
		OkButton.Content = Strings.Ok;
	}

	public TextViewerDialog(string title, string resourceName) : this() {
		Title = title;

		using var stream = typeof(TextViewerDialog).Assembly.GetManifestResourceStream(resourceName)
		                   ?? throw new FileNotFoundException(null, resourceName);
		using var reader = new StreamReader(stream);
		var text = reader.ReadToEnd().Replace("\r\n", "\n");
		Paragraphs.ItemsSource = text.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);
	}

	private void OnOk(object? sender, RoutedEventArgs e) => Close();
}
