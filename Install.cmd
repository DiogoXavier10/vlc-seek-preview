@echo off
setlocal
cd /d "%~dp0" || exit /b 1
echo VLC Seek Preview 1.2.1
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -Command "if(Get-Process -Name vlc,SeekPreview -ErrorAction SilentlyContinue){exit 1}; exit 0"
if errorlevel 1 goto busy
if not exist "Build.cmd" goto package
if not exist "dist\Install.cmd" goto build
"%SystemRoot%\System32\fc.exe" /b "Install.cmd" "dist\Install.cmd" >nul
if errorlevel 1 goto build
if not exist "dist\SeekPreview.exe" goto build
if not exist "dist\libseekpreview_plugin.dll" goto build
if not exist "dist\SeekPreview.lua" goto build
if not exist "dist\SeekPreviewStartup.lua" goto build
goto usedist
:build
echo Building the plugin from source. This requires Zig 0.13.0 on PATH.
call Build.cmd || goto buildfail
:usedist
cd /d "%~dp0dist" || goto buildfail
:package
for %%F in (SeekPreview.exe libseekpreview_plugin.dll SeekPreview.lua SeekPreviewStartup.lua) do if not exist "%%F" goto incomplete
set "root=%APPDATA%\vlc"
if not exist "%root%\lua\intf" mkdir "%root%\lua\intf"
if not exist "%root%\lua\extensions" mkdir "%root%\lua\extensions"
if not exist "%root%\SeekPreview" mkdir "%root%\SeekPreview"
copy /y "SeekPreview.exe" "%root%\SeekPreview\" || goto fail
copy /y "libseekpreview_plugin.dll" "%root%\SeekPreview\" || goto fail
echo Registering the SeekPreview folder in your user VLC_PLUGIN_PATH.
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; $p=Join-Path $env:APPDATA 'vlc\SeekPreview'; $v=[Environment]::GetEnvironmentVariable('VLC_PLUGIN_PATH','User'); if(($v -split ';') -notcontains $p){if($v){$p=$v.TrimEnd(';')+';'+$p}; [Environment]::SetEnvironmentVariable('VLC_PLUGIN_PATH',$p,'User')}" || goto fail
copy /y "SeekPreviewStartup.lua" "%root%\lua\intf\" || goto fail
"%root%\SeekPreview\SeekPreview.exe" --install-startup
if errorlevel 1 goto fail
copy /y "SeekPreview.lua" "%root%\lua\extensions\" || goto fail
echo Installed. Restart VLC. View - Toggle Seek Preview remembers your choice.
pause
exit /b 0
:busy
echo Close VLC and wait for Seek Preview to exit, then run Install.cmd again.
goto error
:buildfail
echo Build failed. Install Zig 0.13.0 or use the extracted release ZIP.
goto error
:incomplete
echo Missing release files. Extract the entire ZIP into one folder.
goto error
:fail
echo Installation failed. Close VLC and check the error above.
:error
pause
exit /b 1
