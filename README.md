# Watch for Windows

Download the [source ZIP](https://github.com/tiveroz/dive-makeup/archive/refs/heads/main.zip) and extract it into a fresh local folder. Open Windows and double-click Start.cmd as your ordinary user. Requires the Windows .NET Framework 4.x compiler and WinForms. No installer, NuGet packages, administrator rights or policy changes. If Windows blocks execution, stop and review the warning.

Start compiles Watch.cs into WatchPilot.exe in that folder and runs --test before launch. The self-check compares synthetic snapshots, checks quiet alert suppression and reset, parses a sample Dive diagnostic and checks that it can see the source file. If the check fails the main app does not start. Windows runtime verification is pending.

1. Click Downloads. Confirm the folder path and baseline. Use Add folder for a custom browser location or additional folders.
2. Click Test alert. Look for the activity entry and a generic Windows notification. Windows may suppress banners. Double-click the tray icon for details.
3. Save a new file directly in Downloads. Check the activity list after 15–30 seconds. No files are changed by the monitor. Remove watch only stops tracking the selected folder.
4. Optional quiet alert applies to every watched folder. Set 1 minute to test, or 0 to disable. A quiet folder does not prove a stalled process. Reminders and monitoring require an awake PC and an open Watch session.
5. Close the window or use Stop and exit in the tray. Stop.cmd independently targets only WatchPilot.exe running from this folder. Remove.cmd calls Stop, deletes the generated executable and checks its absence. Delete the extracted project and ZIP to finish. Windows may retain standard notification, file history or execution records.

Only direct file names, sizes and modification times are compared. Reparse point files are skipped. Maximum 25,000 files per folder. Temporary downloads may appear, brief changes between checks may be missed and a failed scan resets the baseline. No Watch database, autostart, network client, screen capture or credentials. Choose local folders to avoid network shares or cloud sync. Names and reminder text appear in the local window.

## Dive support

Read Dive report accepts a manually selected JSON report from the upstream dive-launcher --doctor --json command. It reads the selected report contents, shows failed check IDs and never executes proposed fixes. This optional integration uses the [upstream diagnostic schema](https://github.com/web-casa/divemakeup/blob/f767e2d9c00d81adfc9ac87b578ab79f4241f739/internal/launcher/diagnostics_v040.go). No Dive binaries are included or started. No AI or MCP connection is active.

## Earlier browser prototype (restricted folders)

Download Watch.html and open the saved file in desktop Edge or Chrome. Click **Test an alert**, then choose a small local working folder. Set quiet time to 1 minute for a quick trial. Create a file in the folder and wait for the next check. Change it again to re-arm the quiet alert. Set a follow-up using local time. Sound is optional.

The first scan establishes a baseline. Every 30 seconds the page compares direct file names, sizes and modification times. It does not read file contents. Limit 500 directory entries including subfolders. Changes between polls can be missed. A quiet folder can mean a finished export or a job still processing. Verify in the source application. Timers can be delayed by background throttling, sleep or suspension. No OS notifications. Keep the tab open. Reloading loses reminders.

**Stop & forget** clears the timers and session data. Close the tab and delete the downloaded file to remove the pilot. No installer, startup entry, browser extension, service, stored settings or network requests. The browser may keep history or folder permissions. Check site permissions if access was saved. Files you created yourself remain.

## Dive integration boundary

This independent pilot does not bundle, launch or modify Dive. Choose an extracted Windows portable folder to check the seven expected executable names against the [upstream packaging script](https://github.com/web-casa/divemakeup/blob/f767e2d9c00d81adfc9ac87b578ab79f4241f739/scripts/package_windows.sh). This cannot verify authenticity. The [launcher](https://github.com/web-casa/divemakeup/blob/f767e2d9c00d81adfc9ac87b578ab79f4241f739/internal/launcher/orchestrator.go) requires explicit execution consent for MCP stdio. Keep that disabled pending a separately verified observation-only integration. No AI, account connection or screen capture in this version.

Run node test.cjs for simulated checks without dependencies. Windows browser testing remains outstanding.
