// Builds DeltaSetup.app from a published macOS GUI, signs it and packs it into a .tar.gz.
// For package.bat: a .tar.gz made here keeps the executable bit, a zip made on Windows would not.
using System.Formats.Tar;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Diagnostics;

const string Release = "apple-codesign-0.29.0-x86_64-pc-windows-msvc";
const string ReleaseUrl =
	"https://github.com/indygreg/apple-platform-rs/releases/download/apple-codesign%2F0.29.0/" + Release + ".zip";
const string ReleaseSha256 = "54bb500e2da7a8de02fcae0f331d1cac6e6d7173b4281042ff9c528ba3159aaa";
const string Program = "DeltaSetup.Gui";

if (args.Length != 3) {
	Console.Error.WriteLine("usage: PackMac <published gui folder> <version> <output .tar.gz>   (run from the repo root)");
	return 1;
}

var (gui, version, output) = (args[0], args[1], args[2]);
var work = Path.GetDirectoryName(Path.GetFullPath(gui))!;
var app = Path.Combine(work, "DeltaSetup.app");
var programs = Path.Combine(app, "Contents", "MacOS");
var resources = Path.Combine(app, "Contents", "Resources");

// 1. Assemble the bundle
if (Directory.Exists(app)) {
	Directory.Delete(app, recursive: true);
}

Directory.CreateDirectory(programs);
Directory.CreateDirectory(resources);

foreach (var file in Directory.GetFiles(gui, "*", SearchOption.AllDirectories)) {
	var name = Path.GetRelativePath(gui, file);

	if (name.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase)) {
		continue;
	}

	// Anything else ends up outside the signature, and macOS calls such an app damaged.
	if (name != Program && !(name.EndsWith(".dylib") && name == Path.GetFileName(name))) {
		Console.Error.WriteLine($"unexpected file next to the executable: {name}");
		return 1;
	}

	File.Copy(file, Path.Combine(programs, name));
}

if (!File.Exists(Path.Combine(programs, Program))) {
	Console.Error.WriteLine($"{Program} is not in {gui}. Run build-gui first.");
	return 1;
}

var plist = File.ReadAllText(Path.Combine("tools", "macos", "Info.plist")).Replace("__VERSION__", version);
File.WriteAllText(Path.Combine(app, "Contents", "Info.plist"), plist);

var icon = Path.Combine("tools", "macos", "icon.icns");

if (File.Exists(icon)) {
	File.Copy(icon, Path.Combine(resources, "icon.icns"));
}

// 2. Ad-hoc signature, which Apple Silicon needs to run the program at all
var signer = FindOnPath() ?? await DownloadSigner();
var start = new ProcessStartInfo(signer) { ArgumentList = { "sign", app } };

using (var signing = Process.Start(start)!) {
	signing.WaitForExit();

	if (signing.ExitCode != 0) {
		Console.Error.WriteLine("Signing failed.");
		return 1;
	}
}

// 3. Pack, setting the Unix permissions ourselves since Windows files have none
const UnixFileMode Plain = UnixFileMode.UserRead | UnixFileMode.UserWrite
	| UnixFileMode.GroupRead | UnixFileMode.OtherRead;
const UnixFileMode Executable = Plain | UnixFileMode.UserExecute
	| UnixFileMode.GroupExecute | UnixFileMode.OtherExecute;

Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);

using (var target = File.Create(output))
using (var gzip = new GZipStream(target, CompressionLevel.SmallestSize))
using (var tar = new TarWriter(gzip)) {
	foreach (var path in Directory.GetFileSystemEntries(app, "*", SearchOption.AllDirectories).Prepend(app).Order()) {
		var name = Path.GetRelativePath(work, path).Replace('\\', '/');

		if (Directory.Exists(path)) {
			tar.WriteEntry(new PaxTarEntry(TarEntryType.Directory, name + "/") { Mode = Executable });
			continue;
		}

		using var data = File.OpenRead(path);
		var runs = Path.GetDirectoryName(path) == programs;
		tar.WriteEntry(new PaxTarEntry(TarEntryType.RegularFile, name) {
			DataStream = data,
			Mode = runs ? Executable : Plain
		});
	}
}

Console.WriteLine($"Packaged {output}");
return 0;

static string? FindOnPath() {
	var name = OperatingSystem.IsWindows() ? "rcodesign.exe" : "rcodesign";
	return (Environment.GetEnvironmentVariable("PATH") ?? "")
		.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
		.Select(folder => Path.Combine(folder, name))
		.FirstOrDefault(File.Exists);
}

// Fetched once into artifacts/tools, and only used if it is the exact file expected.
static async Task<string> DownloadSigner() {
	var folder = Path.GetFullPath(Path.Combine("artifacts", "tools"));
	var zip = Path.Combine(folder, Release + ".zip");
	Directory.CreateDirectory(folder);

	if (!File.Exists(zip) || Hash(zip) != ReleaseSha256) {
		Console.WriteLine("Downloading rcodesign...");
		using var client = new HttpClient();
		await File.WriteAllBytesAsync(zip, await client.GetByteArrayAsync(ReleaseUrl));

		if (Hash(zip) != ReleaseSha256) {
			File.Delete(zip);
			throw new InvalidOperationException("The downloaded rcodesign has the wrong checksum.");
		}
	}

	var unpacked = Path.Combine(folder, "rcodesign");
	ZipFile.ExtractToDirectory(zip, unpacked, overwriteFiles: true);
	return Directory.GetFiles(unpacked, "rcodesign.exe", SearchOption.AllDirectories).Single();
}

static string Hash(string path) {
	using var stream = File.OpenRead(path);
	return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
}
