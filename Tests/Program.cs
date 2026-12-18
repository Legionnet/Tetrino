using Tetrino.Plugin;

static void Check(bool passed, string scenario)
{
    if (!passed)
        throw new InvalidOperationException(scenario);
    Console.WriteLine($"PASS {scenario}");
}

var idle = new InputSnapshot(false, false, false, false, false);
var drop = idle with { HardDrop = true };
foreach (var fps in new[] { 30, 60, 144, 240 })
{
    var game = new GameState();
    game.Start();
    for (var i = 0; i < fps / 2; i++)
        game.Update(1f / fps, idle with { SoftDrop = true });
    Check(game.ActivePiece.Position.Y == 9, $"10 soft drops at {fps} FPS");
}

var square = TetrominoDefinitions.GetBlocks(PieceType.O, 0).ToHashSet();
for (var r = 1; r < 4; r++)
    Check(square.SetEquals(TetrominoDefinitions.GetBlocks(PieceType.O, r)), $"square rotation {r}");

var state = new GameState();
state.Start();
state.Update(0.6f, idle);
state.Update(0.1f, drop);
state.Update(0.1f, idle);
Check(state.ActivePiece.Position.Y == -1, "fresh gravity timer after hard drop");
state.Pause();
var before = state.ActivePiece;
state.Update(1f, drop);
Check(state.ActivePiece == before, "pause ignores input and gravity");
state.Start();
state.Update(1.22f, idle);
Check(state.ActivePiece.Position.Y == 1, "gravity retains time across frames");

static void Fill(GameBoard board, int row)
{
    for (var x = 0; x < board.Width; x++)
        board.Cells[row, x] = PieceType.T;
}

state.ResetGame();
state.Start();
Fill(state.Board, 19);
Fill(state.Board, 18);
state.Update(0, drop);
Check(state.Score == 300 && state.LinesCleared == 2, "consecutive row clear");
Fill(state.Board, 1);
state.Board.Cells[1, 0] = null;
state.Update(0, drop);
Check(state.Status == GameStatus.GameOver && state.Score == 300 &&
      state.LinesCleared == 2 && state.Board.Cells[1, 1] != null, "top out preserves results");
state.Start();
Check(state.Status == GameStatus.Running && state.Score == 0 &&
      state.Board.Cells.Cast<PieceType?>().All(cell => cell == null), "restart clears board and score");
