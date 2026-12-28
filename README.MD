# What is this?

This is the source code for DeltaSetup by LazyDesman (and contributors). It's mainly used to apply the Deltranslate patch to deltarune and download the translation files for a language.

# Files to change

## DeltaPatcherCLI
- Clone this repo with the `--recurse-submodules` argument, or type `git submodule update --init --recursive` after cloning it normally to also download UndertaleModTool to `DeltaPatcherCLI/UndertaleModTool`

- In `DeltaPatcher/DeltaPatcherCLI.csproj` change the `en` language codes to yours.

- In `DeltaPatcher/LocalizedText.cs` translate the strings from English to your language.

## DeltaSetup.Core
- In `Sources.cs` provide a link to your translation archive (the archive that will be extracted into the game folder). If you don't have a mirror, make it the same as the main link. Make sure the same file has the same archive extension everywhere (possible archive formats are listed in `ArchiveFormats.cs`). Change the other two files the same way if you want to have different sources.

- In `PlatformInfo.cs` you can choose which GAME platforms will be supported (by default it's Windows and macOS only).

## DeltaSetup.Gui
- In the `Assets` folder change the assets to your liking:
    - `banner.png`: displayed on the Finish page
    - `logo.png`: displayed on the left side of the header
    - `icon.ico`: contains the differently sized icons
    - `welcome.txt`: contains the text displayed on the Welcome page

- In `DeltaSetup.Gui.csproj`:
    - change the `en` language codes to yours
    - if you want to embed the downloadable archives into the executable, set `false` to `true` for the ones you want to embed, then put the files into the folder that the `BundleDir` tag says (if in `Sources.cs` you didn't set the links to be `null`, then these will only be used if the download fails.)

- In `MainWindow.axaml`:
    - change "Width" and "Height" if you want to make the installer window bigger
    - if your `banner.png` or `logo.png` doesn't look right, try doing what the comments in the file say

- In `Strings.cs` translate the strings from English to your language.

## DeltaSetup.Shared
- Theoretically it should be possible for the installer to support Undertale instead of DELTARUNE. To do this, change `GameName` to "Undertale" (exact casing), and `SteamAppId` to "391540" in `GameLayout.cs`.

# Building the installer
(The pre-built version in the Releases tab automatically gets rebuilt on every update. It installs the mod, and downloads the English localization files. This is provided, so translation developers can install the mod if they haven't made their own installers already. ATTENTION: THE LANG FOLDER IN THE GAME FILES WILL BE OVERRIDDEN DURING INSTALL (if not deselected on the "Options" page), BE CAREFUL TO NOT LOSE ANY DATA!)

To build the installer you have to have .NET 10 installed.

Do this for every platform you want to make an installer for (recommended platforms are `win-x64`, `linux-x64`, `osx-x64`, `osx-arm64`):
- on Windows, run `tools\build-gui.bat <platform here>` and then `tools\package.bat <platform here>`. For the macOS platforms, `build-gui.bat` already does the packaging.
- on Linux or macOS, run `tools/build-gui.sh <platform here>` and then `tools/package.sh <platform here>`.
- for the macOS builds, with `tools/build-gui.sh` you need to have [rcodesign](https://github.com/indygreg/apple-platform-rs/releases/latest) in your PATH, with `tools/package.sh` it will be downloaded automatically into the `artifacts` folder
- the finished distributable files will be in `artifacts/dist`.

To run the installer on macOS, first try to start it, then click "Done" on the pop-up window. Then go into Settings → Privacy & Security, and in the bottom under "Security" click "Open Anyway" for DeltaSetup, then "Open Anyway" again in the pop-up. Also the installer may throw an error if it's launched from the Downloads folder, it's recommended to run it from somewhere else (like the desktop).
# Offline installation

(The `.7z` extension is an example, use your actual archive extension.)
If you rename your translation archive to `lang.7z`, download the `scripts.7z` and put it next to the installer file, it can recognize them and ask during the install process if you want to use them instead of downloading them. This way it is possible to install a translation without having an Internet connection. (You can also override the bundled (or missing) `borders.7z` the same way.)

# Installing to DeltaQuick (not supported anymore)

IMPORTANT! YOU HAVE TO HAVE [JAVA JRE](https://adoptium.net/temurin/releases) INSTALLED AND IN YOUR PATH!

- you must have `apktool.jar` next to the installer
- select "Android" in the platform select drop-down menu
- point the installer to your unmodified Windows DELTARUNE installation
- the output will be in the `packs` folder in the selected output folder, and the `lang` folder will be next to it
- bring over the game files along with the lang folder and the packs folder to your phone
- Download [DeltaQuick](https://play.google.com/store/apps/details?id=com.bookerpuzzle.deltaquick&pcampaignid=web_share), and follow the instructions for it
- after you finished, open the save file manager and load the full `lang` and `packs` folders to the root folder
- Done!
