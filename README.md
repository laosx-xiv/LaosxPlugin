# Untargetable Enemy Casts

Cast bars for untargetable enemies in Final Fantasy XIV, built as a Dalamud plugin for XIVLauncher.

Made for the moments when enemies become **untargetable** and the game UI stops showing their cast bar: Untargetable Enemy Casts keeps showing it in its own overlay.

## Features

- Shows casts from untargetable enemies by default (can be switched to every casting enemy in settings).
- Enemy casts in one clear overlay, sorted by time remaining.
- Enemy name, action name and remaining cast time.
- Interruptible casts highlighted in red.
- Marks your current target and focus target.
- Configurable number of bars, bar width and bar height.
- Drag the bars to position them, then lock them in place; while locked, clicks pass through to the game (click-through can be turned off in settings).
- Bar width and height adjustable in settings.

## Installation

Add this custom plugin repository in Dalamud (`/xlsettings` → Experimental → Custom Plugin Repositories):

```
https://raw.githubusercontent.com/laosx-xiv/UntargetableEnemyCasts/master/repo.json
```

Then install **Untargetable Enemy Casts** from `/xlplugins`.

## Commands

- `/uecasts` — toggle the cast bar overlay.
- `/uecastsconfig` — open settings (also `/uecasts config`).

## Building

Requires XIVLauncher with Dalamud installed and run at least once, plus the .NET SDK used by the current Dalamud SDK.

```powershell
dotnet build UntargetableEnemyCasts/UntargetableEnemyCasts.csproj --configuration Release
```

The resulting plugin files are written under `UntargetableEnemyCasts/bin/x64/Release/UntargetableEnemyCasts/`.

## Notes

This is an unofficial third-party plugin and is not affiliated with Square Enix. Use at your own risk.

Developed with AI assistance.
