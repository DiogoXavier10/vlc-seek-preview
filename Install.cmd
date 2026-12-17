@echo off
setlocal
cd /d "%~dp0"
set "root=%APPDATA%\vlc"
if not exist "%root%\lua\extensions" mkdir "%root%\lua\extensions"
if not exist "%root%\SeekPreview" mkdir "%root%\SeekPreview"
copy /y "SeekPreview.exe" "%root%\SeekPreview\" || goto fail
copy /y "libseekpreview_plugin.dll" "%root%\SeekPreview\" || goto fail
echo Registering the SeekPreview folder in your user VLC_PLUGIN_PATH.
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; $p=Join-Path $env:APPDATA 'vlc\SeekPreview'; $v=[Environment]::GetEnvironmentVariable('VLC_PLUGIN_PATH','User'); if(($v -split ';') -notcontains $p){if($v){$p=$v.TrimEnd(';')+';'+$p}; [Environment]::SetEnvironmentVariable('VLC_PLUGIN_PATH',$p,'User')}" || goto fail
copy /y "SeekPreview.lua" "%root%\lua\extensions\" || goto fail
echo Installed. Restart VLC and select View - Seek Preview.
pause
exit /b
:fail
echo Installation failed. Close VLC and try again.
pause
