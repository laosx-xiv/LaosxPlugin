# Laosx Plugin

Better enemy cast bars for Final Fantasy XIV, built as a Dalamud plugin for XIVLauncher.

Made for the moments when enemies become **untargetable** and the game UI stops showing their cast bar: Laosx Plugin keeps showing it in its own overlay.

## Features

- Shows casts from untargetable enemies by default (can be switched to every casting enemy in settings).
- Enemy casts in one clear overlay, sorted by time remaining.
- Enemy name, action name and remaining cast time.
- Interruptible casts highlighted in red.
- Marks your current target and focus target.
- Configurable number of bars, bar width and bar height.
- Lockable overlay window.

## Commands

- `/laosx` — toggle the cast bar overlay.
- `/laosx config` — open settings.

## Building

Requires XIVLauncher with Dalamud installed and run at least once, plus the .NET SDK used by the current Dalamud SDK.

```powershell
dotnet build LaosxPlugin/LaosxPlugin.csproj --configuration Release
```

The resulting plugin files are written under `LaosxPlugin/bin/x64/Release/LaosxPlugin/`.

## Notes

This is an unofficial third-party plugin and is not affiliated with Square Enix. Use at your own risk.

Developed with AI assistance.
