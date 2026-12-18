# Tetrino

A falling-block puzzle plugin for FFXIV with Dalamud API 15. See [BUILDING.md](BUILDING.md) for installation.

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
