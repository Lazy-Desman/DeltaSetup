using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using DeltaSetup.Core;
using DeltaSetup.Gui.Dialogs;
using DeltaSetup.Shared;

namespace DeltaSetup.Gui;

public sealed class InstallEnvironment(Window owner) : IInstallEnvironment {
	public string OfflineFolder { get; } = FindOfflineFolder();

	// Put there by Bundle.targets when the developer enables an asset.
	private const string BundledPrefix = "DeltaSetup.Bundled.";

	public IReadOnlyList<string> BundledFiles { get; } = [
		.. typeof(InstallEnvironment).Assembly
			.GetManifestResourceNames()
			.Where(name => name.StartsWith(BundledPrefix, StringComparison.Ordinal))
			.Select(name => name[BundledPrefix.Length..])
	];

	public Stream OpenBundled(string fileName) =>
		typeof(InstallEnvironment).Assembly.GetManifestResourceStream(BundledPrefix + fileName)
		?? throw new FileNotFoundException(null, fileName);

	public Task<bool> UseBundledAsync(OfflineKind kind, string fileName) {
		return Dispatcher.UIThread.InvokeAsync(() => MessageDialog.AskAsync(owner, Strings.BundledQuestion(kind, fileName)));
	}

	public Task<bool> UseOfflineAsync(OfflineKind kind, string fileName) {
		return Dispatcher.UIThread.InvokeAsync(() => MessageDialog.AskAsync(owner, Strings.OfflineQuestion(kind, fileName)));
	}

	public Task<string> PreparePatcherAsync(Workspace workspace, CancellationToken ct) {
		return EmbeddedPatcher.PrepareAsync(workspace, ct);
	}

	// macOS runs a freshly downloaded app from a random read-only copy of itself,
	// where the files lying next to the real one can't be seen.
	internal static bool IsTranslocated =>
		OperatingSystem.IsMacOS()
		&& Environment.ProcessPath?.Contains("/AppTranslocation/", StringComparison.Ordinal) == true;

	internal static string FindOfflineFolder() {
		var exe = Environment.ProcessPath;

		// Started through the dotnet host (dotnet run): the build output folder is the best guess.
		if (exe == null || Path.GetFileNameWithoutExtension(exe).Equals("dotnet", StringComparison.OrdinalIgnoreCase)) {
			return AppContext.BaseDirectory;
		}

		var folder = Path.GetDirectoryName(exe)!;

		// Inside "Foo.app/Contents/MacOS": use the folder that contains the .app.
		var bundleEnd = folder.IndexOf(".app/Contents/MacOS", StringComparison.Ordinal);

		if (bundleEnd >= 0) {
			return Path.GetDirectoryName(folder[..(bundleEnd + 4)])!;
		}

		return folder;
	}
	
	public Task<RestoreChoice> ConfirmRestoreBackupsAsync(IReadOnlyList<string> files, bool replacedIfDeclined) {
		return Dispatcher.UIThread.InvokeAsync(() =>
			MessageDialog.AskRestoreAsync(owner, Strings.RestoreBackupsQuestion(files, replacedIfDeclined)));
	}
	
	public Task<bool> IsJavaAvailableAsync(CancellationToken ct) {
		return JavaCheck.IsAvailableAsync(ct);
	}
}
