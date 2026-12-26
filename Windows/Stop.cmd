@echo off
setlocal
set "WATCH_TARGET=%~dp0WatchPilot.exe"
powershell.exe -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop';try {foreach($p in [Diagnostics.Process]::GetProcessesByName('WatchPilot')){if($p.MainModule.FileName -eq $env:WATCH_TARGET){$p.Kill();$p.WaitForExit()}}} catch {Write-Error $_; exit 1}"
if errorlevel 1 (echo Could not verify stop. Check Task Manager. & pause & exit /b 1)
echo No matching Watch process left in this folder.
