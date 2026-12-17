# VLC Seek Preview

Hover over the VLC timeline to see a video frame and timestamp above the seek bar. A Lua extension identifies the current file. A separate Windows helper uses VLC's decoder with audio disabled, so hovering leaves your playback position alone.

## Requirements

- 64-bit Windows with .NET Framework 4.x
- 64-bit VLC 3 installed in `C:\Program Files\VideoLAN\VLC` (tested with 3.0.23)
- One VLC instance, a local video file and the standard windowed or maximized interface

## Install or update

1. Get **VLC-Seek-Preview.zip** from the person distributing the release. If you have a Git checkout or a source ZIP, follow [Build from source](#build-from-source) first.
2. Close all VLC windows. Extract the entire ZIP into a folder.
3. Run **Install.cmd** from that folder. Keep the executable and Lua file alongside it. The installer copies both files into your Windows profile and requires no administrator privileges. The helper is unsigned, so use a trusted package or build it yourself.
4. Open a local video in VLC. Select **View > Seek Preview** each time you start VLC.
5. Move the pointer along the seek bar. The first frame may take a moment to load.

### If the preview is missing or off by a few seconds

With VLC focused, place the pointer at the **left endpoint of the seek bar**, halfway up the bar. Press **Ctrl + Shift + F8** once. A system sound confirms calibration. Move to the middle of the timeline to check the result.

The helper estimates the bar position using the bottom edge of the window and equal left and right margins. Recalibrate after changing the toolbar or display scaling. To reset calibration, close VLC and remove `%APPDATA%\vlc\SeekPreview\layout.txt`.

- **Missing View menu entry** - Check that `%APPDATA%\vlc\lua\extensions\SeekPreview.lua` exists and restart VLC.
- **No thumbnail** - Confirm the VLC installation path above, leave fullscreen, and check for `SeekPreview.exe` in Task Manager after enabling the extension. Try toggling the extension off and on.
- **Installer reports a locked file** - Exit VLC, wait for the helper to close, and rerun the installer.

Live streams, audio-only media, custom skins and fullscreen controls are unsupported. The timestamp is the requested position. Actual frames can differ slightly. A second decoder uses extra CPU and disk bandwidth, especially for high-resolution videos.

## Privacy and removal

The extension writes the current local file URI to `%APPDATA%\vlc\SeekPreview\current.txt`. The path may remain there after VLC exits.

To disable previews, toggle **View > Seek Preview** off. To uninstall, close VLC and delete both of these items:

- `%APPDATA%\vlc\lua\extensions\SeekPreview.lua`
- `%APPDATA%\vlc\SeekPreview\` (helper, saved calibration and current file information)

## Build from source

From the repository root in PowerShell, run:

```powershell
.\Build.cmd
```

The build uses the 64-bit .NET Framework C# compiler and Windows PowerShell 5.1. It produces **dist\VLC-Seek-Preview.zip** and the unpacked files in **dist**. Run `.\dist\Install.cmd` to install locally. Distribute the ZIP to users. Generated files are excluded from Git.

To smoke-test a build, open a local video, hover at several points, leave the timeline and return to the same point. Then open a second video and verify the preview changes without moving the playback position.

## Gitflow

`main` holds released code. Start `feature/*` branches from `develop` and merge them back with `--no-ff`. Cut `release/*` from `develop`, merge into `main`, tag the release as `vX.Y.Z`, and merge back into `develop`. Start urgent fixes on `hotfix/*` from `main` and merge into both long-lived branches.
