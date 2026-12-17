@echo off
setlocal
cd /d "%~dp0"
set "root=%APPDATA%\vlc"
if not exist "%root%\lua\extensions" mkdir "%root%\lua\extensions"
if not exist "%root%\SeekPreview" mkdir "%root%\SeekPreview"
copy /y "SeekPreview.exe" "%root%\SeekPreview\" || goto fail
copy /y "SeekPreview.lua" "%root%\lua\extensions\" || goto fail
echo Installed. Restart VLC and select View - Seek Preview.
pause
exit /b
:fail
echo Installation failed. Close VLC and try again.
pause
