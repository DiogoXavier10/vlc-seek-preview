@echo off
setlocal
cd /d "%~dp0" || exit /b 1
set "compiler=%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%compiler%" (
    echo Missing x64 .NET Framework compiler.
    exit /b 1
)
if not exist "dist" mkdir "dist" || exit /b 1
"%compiler%" /nologo /target:winexe /platform:x64 /out:dist\SeekPreview.exe src\SeekPreview.cs || exit /b 1
copy /y src\SeekPreview.lua dist\ >nul || exit /b 1
copy /y Install.cmd dist\ >nul || exit /b 1
copy /y README.md dist\ >nul || exit /b 1
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; $env:PSModulePath=$PSHOME+'\Modules'; Compress-Archive -Path dist\SeekPreview.exe,dist\SeekPreview.lua,dist\Install.cmd,dist\README.md -DestinationPath dist\VLC-Seek-Preview.zip -Force" || exit /b 1
echo Built dist\VLC-Seek-Preview.zip


