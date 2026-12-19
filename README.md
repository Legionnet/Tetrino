# Tetrino

![Tetrino icon](icon.png)

A falling-block puzzle plugin for FFXIV with Dalamud API 15.

## Install through Dalamud

Copy this URL into Dalamud’s custom plugin repositories.

```text
https://github.com/Legionnet/Tetrino/releases/latest/download/repo.json
```

1. Disable any development copy of Tetrino to avoid loading it twice.
2. Open `/xlsettings` → Experimental → Custom Plugin Repositories. Paste the feed URL, click +, enable the entry and save.
3. Open `/xlplugins`, search for **Tetrino Plugin** and install it. Future versions appear through Dalamud's plugin updater.

## Play

Type `/tetrino` to show or hide the board. Click Start and keep the window focused. Use Left and Right to move, Up to rotate, Down to soft drop and Space to hard drop.

Closing or collapsing the board, changing focus or entering chat pauses the game. Click Resume to continue. Game over keeps the score visible until you choose Play again or Reset.

## Gameplay checks

Run `dotnet run --project Tests` with .NET 10. The checks compile the gameplay source independently of Dalamud and exit with an error on failure.

## In-game checks

1. Load the Release DLL as a development plugin and open the board with `/tetrino`.
2. Check movement and drops while focused. Verify Space does not also jump.
3. Enter chat and type spaces. Confirm the board pauses and chat behaves normally.
4. Resume, then collapse, close and reopen the window. Verify the board and score persist.
5. Unload and reload the plugin. Check that the command still opens a single window.

## Publishing releases

Pull requests and pushes to main build and test the plugin. Download the **Tetrino** workflow artifact to inspect the package. Only pushing a matching version tag publishes a release.

GitHub Actions publishes directly to [Tetrino Releases](https://github.com/Legionnet/Tetrino/releases) using its built-in token. No separate repository or token is required.

For a new release, increase Version in the project and AssemblyVersion in the manifest together. Tag the corresponding commit with `vX.Y.Z`. The workflow rejects tags that disagree with the packaged version. Use a new version for each update.

The release contains `latest.zip`, `icon.png` and `repo.json`. Copy the stable feed URL from the release job summary. Verify it and the linked ZIP open while signed out before sharing. The feed points to version-specific assets so cached entries still download the matching build.

For local builds see [BUILDING.md](BUILDING.md). Run `python3 scripts/package.py Legionnet/Tetrino v0.2.0` after a Release build to preview the three files in `dist/` without publishing.
