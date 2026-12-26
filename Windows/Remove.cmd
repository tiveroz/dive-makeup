@echo off
call "%~dp0Stop.cmd"
if errorlevel 1 exit /b 1
if exist "%~dp0WatchPilot.exe" del /q "%~dp0WatchPilot.exe"
if exist "%~dp0WatchPilot.exe" (echo Removal failed. & pause & exit /b 1)
echo Generated executable removed. You can delete the extracted project and ZIP yourself.
pause
