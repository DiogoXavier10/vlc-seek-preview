@echo off
setlocal
cd /d "%~dp0" || exit /b 1
set "compiler=%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%compiler%" (
    echo Missing x64 .NET Framework compiler.
    exit /b 1
)
if not exist "dist" mkdir "dist" || exit /b 1
"%compiler%" /nologo /target:winexe /platform:x64 /out:dist\SeekPreview.exe src\SeekPreview.cs src\Startup.cs || exit /b 1
if not exist "build" mkdir "build" || exit /b 1
for %%Z in (zig.exe) do set "zigdir=%%~dp$PATH:Z"
if not defined zigdir (
    echo Put Zig 0.13.0 on PATH to build the native launcher.
    exit /b 1
)
zig clang -target x86_64-windows-gnu -isystem "%zigdir%lib\include" -isystem "%zigdir%lib\libc\include\any-windows-any" -Os -c src\launcher.c -o build\launcher.obj || exit /b 1
zig dlltool -m i386:x86-64 -d src\kernel32.def -l build\kernel32.lib || exit /b 1
zig lld-link /dll /noentry /nodefaultlib build\launcher.obj build\kernel32.lib /implib:build\launcher.lib /out:dist\libseekpreview_plugin.dll || exit /b 1
copy /y src\SeekPreviewStartup.lua dist\ >nul || exit /b 1
copy /y src\SeekPreview.lua dist\ >nul || exit /b 1
copy /y Install.cmd dist\ >nul || exit /b 1
copy /y LICENSE dist\ >nul || exit /b 1
copy /y README.md dist\ >nul || exit /b 1
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; $env:PSModulePath=$PSHOME+'\Modules'; Compress-Archive -Path dist\SeekPreview.exe,dist\libseekpreview_plugin.dll,dist\SeekPreview.lua,dist\SeekPreviewStartup.lua,dist\Install.cmd,dist\README.md,dist\LICENSE -DestinationPath dist\VLC-Seek-Preview.zip -Force" || exit /b 1
echo Built dist\VLC-Seek-Preview.zip
