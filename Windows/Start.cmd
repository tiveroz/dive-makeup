@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" goto fail
"%CSC%" /nologo /target:winexe /platform:anycpu /out:WatchPilot.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll /r:System.Web.Extensions.dll Watch.cs
if errorlevel 1 goto fail
start "" /wait "%CD%\WatchPilot.exe" --test
if errorlevel 1 goto fail
echo Self-check passed.
start "" "%CD%\WatchPilot.exe"
popd
exit /b 0
:fail
echo Build or self-check failed. Close any running Watch instance and check .NET Framework 4.x.
pause
popd
exit /b 1
