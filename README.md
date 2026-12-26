# Watch 0.2 | One-off visual help on Windows

Download the [project ZIP](https://github.com/tiveroz/dive-makeup/archive/refs/heads/main.zip). Stop the previous copy, extract to a fresh local folder, then run Windows/Start.cmd. Keep the old folder until the new one passes the tests. Do not run as administrator.

**Manual route** Select area for ChatGPT hides Watch. Confirm, drag over a harmless area, review the actual pixels and choose copy or discard. Press Esc to cancel. Paste into a chat with Ctrl+V and review before sending. Only the preview determines what will be shared, particularly on scaled displays. Clipboard history and sync can retain copies. No automatic posting or account access.

**Reminder test** Click Test reminder in 30s. Check the local activity list for REMINDER FIRED even if Windows suppresses the generic banner. Folder polling remains every 15 seconds.

**Optional experimental Desktop plugin** Run Windows/MakePlugin.cmd after a successful build. The [0.2.2 generator](https://github.com/tiveroz/dive-makeup/blob/3f5a9fac3425aa06b123d1bd12edf33265e865bf/Windows/MakePlugin.cmd) creates WatchDesktop-0.2.2.zip alongside WatchPilot.exe. Check that the console confirms creation before choosing that exact archive under Plugins > Add > Upload plugin archive. Older ZIPs are left in place. The package contains two JSON files and an SVG icon. Its MCP configuration includes your absolute executable path. The separate Watch MCP server still identifies itself as 0.2.0. Keep this private, check the path before installing and never commit the ZIP. If available in your account, use Plugins > Add ZIP file on ChatGPT web, then enable the plugin in ChatGPT Desktop on this computer. The web chat alone cannot run the local tools. If unavailable use the manual route. Do not publish the plugin.

1. Keep Watch visible. Ask the Desktop plugin to call watch_status only. No image is requested.
2. Ask for watch_selection and discard the first request. Verify that no image arrives. Then explicitly request a second selection with harmless content and approve the preview. An approved image goes to the requesting client and may be sent to its provider. Decline unexpected requests. There is no client identity verification in the preview.
3. Hide Watch to pause new selections. The local stdio helper has no desktop action tools. It can stay idle while connected. Disable and remove the plugin in ChatGPT, exit Desktop, then use Stop.cmd before rebuilding or Remove.cmd before deleting this folder and ZIPs. Check Task Manager for WatchPilot.exe. Account records and sent chats are independent of local removal.

This is a separate Watch implementation. The only upstream Dive connection is diagnostic report import. No automatic observation, app history recording, desktop input, API key or MCP execution consent for Dive. This version needs Windows and Desktop testing. The build self-test checks tool discovery, not end-to-end plugin operation.

## Folder monitoring

Download the [source ZIP](https://github.com/tiveroz/dive-makeup/archive/refs/heads/main.zip) and extract it into a fresh local folder. Open Windows and double-click Start.cmd as your ordinary user. Requires the Windows .NET Framework 4.x compiler and WinForms. No installer, NuGet packages, administrator rights or policy changes. If Windows blocks execution, stop and review the warning.

Start compiles Watch.cs into WatchPilot.exe in that folder and runs --test before launch. The self-check compares synthetic snapshots, checks quiet alert suppression and reset, parses a sample Dive diagnostic and checks that it can see the source file. If the check fails the main app does not start. Windows runtime verification is pending.

1. Click Downloads. Confirm the folder path and baseline. Use Add folder for a custom browser location or additional folders.
2. Click Test alert. Look for the activity entry and a generic Windows notification. Windows may suppress banners. Double-click the tray icon for details.
3. Save a new file directly in Downloads. Check the activity list after 15–30 seconds. No files are changed by the monitor. Remove watch only stops tracking the selected folder.
4. Optional quiet alert applies to every watched folder. Set 1 minute to test, or 0 to disable. A quiet folder does not prove a stalled process. Reminders and monitoring require an awake PC and an open Watch session.
5. Close the window or use Stop and exit in the tray. Stop.cmd independently targets only WatchPilot.exe running from this folder. Remove.cmd calls Stop, deletes the generated executable and checks its absence. Delete the extracted project and ZIP to finish. Windows may retain standard notification, file history or execution records.

Only direct file names, sizes and modification times are compared. Reparse point files are skipped. Maximum 25,000 files per folder. Temporary downloads may appear, brief changes between checks may be missed and a failed scan resets the baseline. No Watch database, autostart, network client, continuous capture or credentials. Choose local folders to avoid network shares or cloud sync. Names and reminder text appear in the local window.

## Dive support

Read Dive report accepts a manually selected JSON report from the upstream dive-launcher --doctor --json command. It reads the selected report contents, shows failed check IDs and never executes proposed fixes. This optional integration uses the [upstream diagnostic schema](https://github.com/web-casa/divemakeup/blob/f767e2d9c00d81adfc9ac87b578ab79f4241f739/internal/launcher/diagnostics_v040.go). No Dive binaries are included or started. The optional Watch plugin is independent.

## Earlier browser prototype (restricted folders)

Download Watch.html and open the saved file in desktop Edge or Chrome. Click **Test an alert**, then choose a small local working folder. Set quiet time to 1 minute for a quick trial. Create a file in the folder and wait for the next check. Change it again to re-arm the quiet alert. Set a follow-up using local time. Sound is optional.

The first scan establishes a baseline. Every 30 seconds the page compares direct file names, sizes and modification times. It does not read file contents. Limit 500 directory entries including subfolders. Changes between polls can be missed. A quiet folder can mean a finished export or a job still processing. Verify in the source application. Timers can be delayed by background throttling, sleep or suspension. No OS notifications. Keep the tab open. Reloading loses reminders.

**Stop & forget** clears the timers and session data. Close the tab and delete the downloaded file to remove the pilot. No installer, startup entry, browser extension, service, stored settings or network requests. The browser may keep history or folder permissions. Check site permissions if access was saved. Files you created yourself remain.

## Dive integration boundary

This independent pilot does not bundle, launch or modify Dive. Choose an extracted Windows portable folder to check the seven expected executable names against the [upstream packaging script](https://github.com/web-casa/divemakeup/blob/f767e2d9c00d81adfc9ac87b578ab79f4241f739/scripts/package_windows.sh). This cannot verify authenticity. The [launcher](https://github.com/web-casa/divemakeup/blob/f767e2d9c00d81adfc9ac87b578ab79f4241f739/internal/launcher/orchestrator.go) requires explicit execution consent for MCP stdio. Keep that disabled pending a separately verified observation-only integration. No AI, account connection or screen capture in this version.

Run node test.cjs for simulated checks without dependencies. Windows browser testing remains outstanding.
