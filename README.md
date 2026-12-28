<p align="center"><img src="icon.png" width="160" alt="Untargetable Enemy Casts logo"></p>

# Untargetable Enemy Casts

When enemies become untargetable, the game hides their cast bar — so you have no idea what they are casting or when it will finish. **Untargetable Enemy Casts** fixes that.

This Dalamud plugin for Final Fantasy XIV (via XIVLauncher) shows cast bars for untargetable enemies in its own overlay, with the enemy name, the action being cast, the remaining cast time, and interruptible casts highlighted in red. Bars are sorted by time remaining, so the cast that finishes first is always on top.

You can drag the bars anywhere on your screen, resize them, and lock them in place. While locked, clicks pass through the bars to the game, so they never get in the way of your mouse during combat.

## Features

- Shows casts from untargetable enemies by default (can be switched to every casting enemy in settings).
- Enemy casts in one clear overlay, sorted by time remaining.
- Enemy name, action name and remaining cast time.
- Interruptible casts highlighted in red.
- Marks your current target and focus target.
- Configurable number of bars.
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
