DESKTOP COUNTDOWN WIDGET - WINDOWS 11

Build a compact portable Windows executable with an hourglass icon.

REQUIREMENTS FOR BUILD ONLY: .NET 8 SDK, on Windows 11.

QUICK BUILD:
  Double-click BuildPortable.cmd (on your development PC).

Or from a terminal in this folder:
  dotnet publish CountdownWidget.csproj -c Release -r win-x64

OUTPUT:
  portable\CountdownWidget.exe

Share only CountdownWidget.exe if it is the only file in portable.
No .NET installation is required on the recipient PC.
Native runtime components may be extracted to a temporary cache at launch.

SMOKE TEST ON WINDOWS 11:
1. Open portable\CountdownWidget.exe.
2. Set a future date/time, choose 12/24-hour display and save.
3. Verify the countdown updates every second.
4. Enable Show event name, enter a name, save, then disable it.
5. Drag the widget and restart it to verify position persistence.
6. Open Settings, select Close application, confirm Yes; verify it closes.
7. Reopen and verify preferences are retained.
8. Copy only CountdownWidget.exe to another folder and repeat launch.

Settings are saved in:
  %APPDATA%\DesktopCountdownWidget\portable-settings.json

IMPORTANT: An unsigned portable EXE is not automatically approved by
corporate security. Follow your employer's software policies.

Source and project files are only needed for building, not for sharing.
