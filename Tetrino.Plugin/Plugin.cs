using System.Numerics;
using Dalamud.Game.ClientState.Keys;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using ImGuiNET;

namespace Tetrino.Plugin;

public sealed class Plugin : IDalamudPlugin
{
    public string Name => "Tetrino Plugin";

    private readonly IPluginLog pluginLog;
    private readonly IDalamudPluginInterface pluginInterface;
    private readonly IFramework framework;
    private readonly IKeyState keyState;
    private readonly GameState gameState = new();
    private readonly Dictionary<VirtualKey, bool> previousKeyState = new();
    private DateTime lastUpdateTime = DateTime.UtcNow;

    public Plugin(IPluginLog pluginLog, IDalamudPluginInterface pluginInterface, IFramework framework, IKeyState keyState)
    {
        this.pluginLog = pluginLog;
        this.pluginInterface = pluginInterface;
        this.framework = framework;
        this.keyState = keyState;
        InitializeKeyTracking();
        this.framework.Update += OnFrameworkUpdate;
        this.pluginInterface.UiBuilder.Draw += DrawUi;
        this.pluginLog.Information("Tetrino Plugin initialized.");
    }

    public void Dispose()
    {
        framework.Update -= OnFrameworkUpdate;
        pluginInterface.UiBuilder.Draw -= DrawUi;
        pluginLog.Information("Tetrino Plugin disposed.");
    }

    private void InitializeKeyTracking()
    {
        var keys = new[]
        {
            VirtualKey.LEFT,
            VirtualKey.RIGHT,
            VirtualKey.DOWN,
            VirtualKey.UP,
            VirtualKey.SPACE,
        };

        foreach (var key in keys)
        {
            previousKeyState[key] = false;
        }
    }

    private void OnFrameworkUpdate(IFramework _)
    {
        var now = DateTime.UtcNow;
        var deltaSeconds = (float)(now - lastUpdateTime).TotalSeconds;
        lastUpdateTime = now;

        var input = CaptureInput();
        gameState.Update(deltaSeconds, input);
        UpdatePreviousKeys();
    }

    private InputSnapshot CaptureInput()
    {
        var moveLeft = WasPressed(VirtualKey.LEFT);
        var moveRight = WasPressed(VirtualKey.RIGHT);
        var rotate = WasPressed(VirtualKey.UP);
        var hardDrop = WasPressed(VirtualKey.SPACE);
        var softDrop = keyState[VirtualKey.DOWN];

        return new InputSnapshot(moveLeft, moveRight, softDrop, rotate, hardDrop);
    }

    private bool WasPressed(VirtualKey key)
    {
        var isDown = keyState[key];
        var wasDown = previousKeyState[key];
        return isDown && !wasDown;
    }

    private void UpdatePreviousKeys()
    {
        foreach (var key in previousKeyState.Keys.ToList())
        {
            previousKeyState[key] = keyState[key];
        }
    }

    private void DrawUi()
    {
        ImGui.SetNextWindowSize(new Vector2(320, 520), ImGuiCond.FirstUseEver);
        if (!ImGui.Begin("Tetrino"))
        {
            ImGui.End();
            return;
        }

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
        ImGui.End();

        ImGui.SetNextWindowSize(new Vector2(220, 120), ImGuiCond.FirstUseEver);
        if (!ImGui.Begin("Tetrino Controls"))
        {
            ImGui.End();
            return;
        }

        ImGui.Text($"Status: {gameState.Status}");
        if (ImGui.Button("Start"))
        {
            gameState.Start();
        }

        ImGui.SameLine();
        if (ImGui.Button("Pause"))
        {
            gameState.Pause();
        }

        ImGui.SameLine();
        if (ImGui.Button("Reset"))
        {
            gameState.ResetGame();
        }

        ImGui.End();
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
