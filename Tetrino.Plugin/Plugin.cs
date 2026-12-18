using System.Numerics;
using Dalamud.Game.ClientState.Keys;
using Dalamud.Game.Command;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Client.System.Framework;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Dalamud.Bindings.ImGui;

namespace Tetrino.Plugin;

public sealed class Plugin : IDalamudPlugin
{
    public string Name => "Tetrino Plugin";

    private const string Command = "/tetrino";
    private readonly IDalamudPluginInterface pluginInterface;
    private readonly ICommandManager commands;
    private readonly IKeyState keys;
    private readonly GameState gameState = new();
    private bool visible;
    private int lastFrame = -1;

    public Plugin(IDalamudPluginInterface pluginInterface, ICommandManager commands, IKeyState keys)
    {
        this.pluginInterface = pluginInterface;
        this.commands = commands;
        this.keys = keys;
        commands.AddHandler(Command, new CommandInfo((_, _) => SetVisible(!visible))
        {
            HelpMessage = "Show or hide Tetrino.",
        });
        pluginInterface.UiBuilder.OpenMainUi += Open;
        pluginInterface.UiBuilder.Draw += DrawUi;
    }

    public void Dispose()
    {
        commands.RemoveHandler(Command);
        pluginInterface.UiBuilder.OpenMainUi -= Open;
        pluginInterface.UiBuilder.Draw -= DrawUi;
    }

    private void Open() => SetVisible(true);

    private void SetVisible(bool show)
    {
        visible = show;
        if (!show)
            gameState.Pause();
    }

    private static unsafe bool CanPlay()
    {
        var framework = Framework.Instance();
        var atk = RaptureAtkModule.Instance();
        return ImGui.IsWindowFocused() && !ImGui.GetIO().WantTextInput
            && framework != null && !framework->WindowInactive
            && atk != null && !atk->IsTextInputActive();
    }

    private void UpdateGame()
    {
        // Read ImGui's independent key history before clearing the game's bindings.
        var input = new InputSnapshot(
            ImGui.IsKeyPressed(ImGuiKey.LeftArrow, false),
            ImGui.IsKeyPressed(ImGuiKey.RightArrow, false),
            ImGui.IsKeyDown(ImGuiKey.DownArrow),
            ImGui.IsKeyPressed(ImGuiKey.UpArrow, false),
            ImGui.IsKeyPressed(ImGuiKey.Space, false));

        keys[VirtualKey.LEFT] = false;
        keys[VirtualKey.RIGHT] = false;
        keys[VirtualKey.DOWN] = false;
        keys[VirtualKey.UP] = false;
        keys[VirtualKey.SPACE] = false;
        gameState.Update(Math.Min(ImGui.GetIO().DeltaTime, 0.25f), input);
    }

    private void DrawUi()
    {
        if (!visible)
            return;

        var frame = ImGui.GetFrameCount();
        if (frame != lastFrame + 1)
            gameState.Pause();
        lastFrame = frame;

        ImGui.SetNextWindowSize(new Vector2(320, 520), ImGuiCond.FirstUseEver);
        var expanded = ImGui.Begin("Tetrino", ref visible, ImGuiWindowFlags.NoNavInputs);
        try
        {
            if (!expanded || !visible)
            {
                gameState.Pause();
                return;
            }

            if (!CanPlay())
                gameState.Pause();
            else if (gameState.Status == GameStatus.Running)
                UpdateGame();

            var label = gameState.Status switch
            {
                GameStatus.Paused => "Resume",
                GameStatus.GameOver => "Play again",
                _ => "Start",
            };
            if (gameState.Status == GameStatus.Running)
            {
                if (ImGui.Button("Pause"))
                    gameState.Pause();
            }
            else if (ImGui.Button(label) && CanPlay())
            {
                gameState.Start();
            }

            ImGui.SameLine();
            if (ImGui.Button("Reset"))
                gameState.ResetGame();
            ImGui.Text(gameState.Status == GameStatus.GameOver ? "Game over" : gameState.Status.ToString());
            DrawBoard();
        }
        finally
        {
            ImGui.End();
        }
    }

    private void DrawBoard()
    {
        ImGui.Text($"Score: {gameState.Score}");
        ImGui.Text($"Lines: {gameState.LinesCleared}");
        ImGui.Separator();

        var cellSize = 18f;
        var boardPixelSize = new Vector2(gameState.Board.Width * cellSize, gameState.Board.Height * cellSize);
        var topLeft = ImGui.GetCursorScreenPos();
        var drawList = ImGui.GetWindowDrawList();

        DrawBoardBackground(drawList, topLeft, boardPixelSize);
        DrawBoardCells(drawList, topLeft, cellSize);

        ImGui.Dummy(boardPixelSize);
    }

    private void DrawBoardBackground(ImDrawListPtr drawList, Vector2 topLeft, Vector2 size)
    {
        var backgroundColor = ImGui.ColorConvertFloat4ToU32(new Vector4(0.1f, 0.1f, 0.1f, 1f));
        var borderColor = ImGui.ColorConvertFloat4ToU32(new Vector4(0.4f, 0.4f, 0.4f, 1f));
        drawList.AddRectFilled(topLeft, topLeft + size, backgroundColor);
        drawList.AddRect(topLeft, topLeft + size, borderColor, 0f, ImDrawFlags.None, 2f);
    }

    private void DrawBoardCells(ImDrawListPtr drawList, Vector2 topLeft, float cellSize)
    {
        for (var y = 0; y < gameState.Board.Height; y++)
        {
            for (var x = 0; x < gameState.Board.Width; x++)
            {
                var cellType = gameState.Board.Cells[y, x];
                if (cellType is null)
                {
                    continue;
                }

                DrawCell(drawList, topLeft, cellSize, x, y, TetrominoDefinitions.GetColor(cellType.Value));
            }
        }

        if (gameState.Status is GameStatus.GameOver or GameStatus.Stopped)
            return;

        foreach (var block in gameState.ActivePieceBlocks)
        {
            if (block.Y < 0)
            {
                continue;
            }

            DrawCell(drawList, topLeft, cellSize, block.X, block.Y, TetrominoDefinitions.GetColor(gameState.ActivePiece.Type));
        }
    }

    private static void DrawCell(ImDrawListPtr drawList, Vector2 topLeft, float cellSize, int x, int y, Vector4 color)
    {
        var cellTopLeft = topLeft + new Vector2(x * cellSize, y * cellSize);
        var cellBottomRight = cellTopLeft + new Vector2(cellSize, cellSize);
        var fillColor = ImGui.ColorConvertFloat4ToU32(color);
        var borderColor = ImGui.ColorConvertFloat4ToU32(new Vector4(0f, 0f, 0f, 0.6f));

        drawList.AddRectFilled(cellTopLeft + new Vector2(1f, 1f), cellBottomRight - new Vector2(1f, 1f), fillColor);
        drawList.AddRect(cellTopLeft, cellBottomRight, borderColor);
    }
}
