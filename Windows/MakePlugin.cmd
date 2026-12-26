@echo off
setlocal
set "WATCH_HOME=%~dp0"
if not exist "%~dp0WatchPilot.exe" (echo Run Start.cmd first. & pause & exit /b 1)
powershell.exe -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; Add-Type -AssemblyName System.IO.Compression; Add-Type -AssemblyName System.IO.Compression.FileSystem; $path=Join-Path $env:WATCH_HOME 'WatchDesktop.zip'; $exe=Join-Path $env:WATCH_HOME 'WatchPilot.exe'; $manifest=@{name='watch-local';version='0.2.0';description='Request one manually reviewed image from Watch on Windows';mcpServers='./.mcp.json'}; $servers=@{mcpServers=@{watch=@{command=$exe;args=@('--mcp')}}}; $zip=[IO.Compression.ZipFile]::Open($path,'Create'); try {foreach($pair in (@{'.codex-plugin/plugin.json'=$manifest;'.mcp.json'=$servers}).GetEnumerator()){ $entry=$zip.CreateEntry($pair.Key.Trim()); $writer=[IO.StreamWriter]::new($entry.Open()); try{$writer.Write(($pair.Value | ConvertTo-Json -Depth 8))}finally{$writer.Dispose()} }}finally{$zip.Dispose()}; Write-Host 'Created WatchDesktop.zip. This file contains the local executable path. Keep it private.'"
if errorlevel 1 echo Failed. If WatchDesktop.zip already exists, move it first.
pause
