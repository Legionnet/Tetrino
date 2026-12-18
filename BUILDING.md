# Building Tetrino (Dalamud Plugin)

## Prerequisites
- **XIVLauncher + Dalamud** installed and updated (so the Dalamud dev hooks are present).
- **.NET 10 SDK and Dalamud API 15. The SDK sets the target to `net10.0-windows`.

## Build commands
From the repo root:
```bash
dotnet restore Tetrino.sln
dotnet build Tetrino.sln -c Release
```

## Output path (for Dev Plugin Locations)
After a successful Release build, point Dalamud at:
```
Tetrino.Plugin/bin/Release
```
This folder contains `TetrinoPlugin.dll` and `TetrinoPlugin.json`.

## Add to Dalamud
1. Open Dalamud Settings.
2. Go to **Experimental**.
3. Add the TetrinoPlugin.dll file from the folder above to **Dev Plugin Locations**.

## Troubleshooting
- **Dalamud not found**: ensure XIVLauncher + Dalamud are installed and that the dev hooks are present. You can also set `DALAMUD_HOME` to your Dalamud Hooks/dev directory if you use a custom path.
- **API level mismatch**: update Dalamud via XIVLauncher or align your plugin SDK/API level to match the installed Dalamud.
- **Logs**: check `Dalamud.log` and `PluginLog.log` under your Dalamud log directory (from Dalamud Settings → Troubleshooting).
