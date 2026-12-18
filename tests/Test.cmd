@echo off
setlocal
cd /d "%~dp0.." || exit /b 1
set "VLC_PLUGIN_PATH=%CD%\build\probe path"
if not exist "%VLC_PLUGIN_PATH%" mkdir "%VLC_PLUGIN_PATH%"
if exist "%VLC_PLUGIN_PATH%\probe.txt" del "%VLC_PLUGIN_PATH%\probe.txt"
copy /y dist\libseekpreview_plugin.dll "%VLC_PLUGIN_PATH%\" || exit /b 1
"%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /out:"%VLC_PLUGIN_PATH%\SeekPreview.exe" tests\NativeLaunchTest.cs || exit /b 1
"%VLC_PLUGIN_PATH%\SeekPreview.exe" test || exit /b 1
echo Native launcher test passed.
"%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /out:build\StartupTest.exe src\Startup.cs tests\StartupTest.cs || exit /b 1
build\StartupTest.exe || exit /b 1
