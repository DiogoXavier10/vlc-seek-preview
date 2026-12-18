# VLC Seek Preview

Hover over the VLC timeline to see a video frame and timestamp above the seek bar. A VLC startup script identifies the current file and loads a native VLC plugin that starts the helper directly, without opening a command window. A separate Windows helper uses VLC's decoder with audio disabled, so hovering leaves your playback position alone.

## Requirements

- 64-bit Windows with .NET Framework 4.x
- 64-bit VLC 3 installed in `C:\Program Files\VideoLAN\VLC` (tested with 3.0.23)
- One VLC instance, a local video file and the standard windowed or maximized interface

## Install me

1. Download **VLC-Seek-Preview.zip** from the [latest release](https://github.com/DiogoXavier10/vlc-seek-preview/releases/latest) under **Assets**. GitHub's **Code > Download ZIP** and **Source code** archives require the [build tools](#build-from-source).
2. Close all VLC windows. Extract the entire ZIP into a folder.
3. Run **Install.cmd** from that folder. Keep the EXE, DLL and both Lua files alongside it. The installer copies the files into your profile and adds the SeekPreview folder to your user-level `VLC_PLUGIN_PATH`. This lets VLC and other apps using libVLC scan that folder for native modules. No administrator privileges are required. The helper and DLL are unsigned, so use a trusted package or build it yourself.
4. Start VLC from the Windows Start menu and open a local video. Previews start enabled. Use **View > Toggle Seek Preview** to switch them off or back on. VLC remembers your last choice across restarts. Look for an ON or OFF message over the video instead of a menu checkmark.
5. Move the pointer along the seek bar. The decoder opens on first hover and closes after three seconds away from the bar. The first preview after a pause may take a moment to load.

The installer adds `luaintf{intf=SeekPreviewStartup}` to VLC's `extraintf` setting and saves an initial backup in `%APPDATA%\vlc\SeekPreview\vlcrc.before-startup` if a configuration exists. The startup script runs only inside VLC and saves your preference in `enabled.txt`. Rerun the installer if you reset VLC preferences.

To update, repeat the same steps. The installer opens a command window once. Activating the plugin in VLC should be silent.

### If the preview is missing or off by a few seconds

With VLC focused, place the pointer at the **left endpoint of the seek bar**, halfway up the bar. Press **Ctrl + Shift + F8** once. A system sound confirms calibration. Move to the middle of the timeline to check the result.

The helper estimates the bar position using the bottom edge of the window and equal left and right margins. Recalibrate after changing the toolbar or display scaling. To reset calibration, close VLC and remove `%APPDATA%\vlc\SeekPreview\layout.txt`.

- **Missing View menu entry** - Check that `%APPDATA%\vlc\lua\extensions\SeekPreview.lua` exists and restart VLC.
- **Launcher unavailable** - Confirm that `%APPDATA%\vlc\SeekPreview\libseekpreview_plugin.dll` exists. Sign out of Windows and back in if VLC has an old copy of the environment. This build requires VLC 3 x64.
- **No thumbnail** - Confirm the VLC installation path above, leave fullscreen, and check for `SeekPreview.exe` in Task Manager after enabling the extension. Try toggling the extension off and on.
- **Installer reports a locked file** - Exit VLC, wait for the helper to close, and rerun the installer.

Live streams, audio-only media, custom skins and fullscreen controls are unsupported. The timestamp is the requested position. Actual frames can differ slightly. A second decoder uses extra CPU and disk bandwidth, especially for high-resolution videos.

## Privacy and removal

The extension writes the current local file URI to `%APPDATA%\vlc\SeekPreview\current.txt`. The path may remain there after VLC exits.

To disable previews, use **View > Toggle Seek Preview**. To uninstall, close VLC and run this in PowerShell to remove the startup entry.

`& "$env:APPDATA\vlc\SeekPreview\SeekPreview.exe" --remove-startup`

 Open **Edit environment variables for your account** in Windows, edit `VLC_PLUGIN_PATH` under user variables and remove only the SeekPreview folder. Delete the variable if that was its only entry. Then delete the following items.

- `%APPDATA%\vlc\lua\intf\SeekPreviewStartup.lua`

- `%APPDATA%\vlc\lua\extensions\SeekPreview.lua`
- `%APPDATA%\vlc\SeekPreview\` (launcher DLL, helper, saved calibration and current file information)

## Build from source

Install Zig 0.13.0 for Windows x64 and put the directory containing `zig.exe` on PATH. The build uses its bundled Clang, dlltool and LLD to compile the native VLC 3 module. From the repository root in PowerShell, run:

```powershell
.\Build.cmd
```

The build uses the 64-bit .NET Framework C# compiler and Windows PowerShell 5.1. It produces **dist\VLC-Seek-Preview.zip** and the unpacked files in **dist**. Run `.\Install.cmd` from the repository root to install locally. It uses the existing files in `dist` or calls `Build.cmd` when they are missing or the packaged installer differs from the checkout. Run `.\Build.cmd` again after source changes to refresh the package. Distribute the ZIP to users. Generated files are excluded from Git.

Run `.\tests\Test.cmd` after building to verify that libVLC can load the DLL and start a probe without an attached console. This test sets the plugin path only for the test process and its children.

To smoke-test a build, restart VLC with previews off, then with previews on. Confirm each choice survives restart and check that no console appears. Open a local video, hover at several points, leave the timeline and return to the same point. Then open a second video and verify the preview changes without moving the playback position.

## Where to make changes

| File | What it controls |
| --- | --- |
| `src/SeekPreview.lua` | View menu and saved preference |
| `src/SeekPreviewStartup.lua` | Active media URI and plugin activation |
| `src/Startup.cs` | VLC startup configuration |
| `src/launcher.c` and `src/kernel32.def` | VLC 3 module registration and silent Windows launch |
| `src/SeekPreview.cs` | Timeline detection, calibration, frame decoding and thumbnail display |
| `Build.cmd` and `Install.cmd` | Packaging and per-user installation |

## Gitflow

`main` holds released code. Start `feature/*` branches from `develop` and merge them back with `--no-ff`. Cut `release/*` from `develop`, merge into `main`, tag the release as `vX.Y.Z`, and merge back into `develop`. Start urgent fixes on `hotfix/*` from `main` and merge into both long-lived branches.

## License

[MIT](LICENSE)
