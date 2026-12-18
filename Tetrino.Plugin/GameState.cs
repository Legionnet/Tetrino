namespace Tetrino.Plugin;

public enum GameStatus
{
    Stopped,
    Running,
    Paused,
    GameOver,
}

public sealed class GameState
{
    private const double BaseDropIntervalSeconds = 0.65;
    private readonly Random random = new();
    private const double SoftDropSeconds = 0.05;
    private double dropProgress;

    public GameState()
    {
        Board = new GameBoard(10, 20);
        ActivePiece = CreateRandomPiece();
        Status = GameStatus.Stopped;
    }

    public GameBoard Board { get; }
    public TetrominoInstance ActivePiece { get; private set; }
    public int Score { get; private set; }
    public int LinesCleared { get; private set; }
    public GameStatus Status { get; private set; }

    public IEnumerable<GridPoint> ActivePieceBlocks =>
        TetrominoDefinitions.GetBlocks(ActivePiece.Type, ActivePiece.Rotation)
            .Select(block => block.Offset(ActivePiece.Position.X, ActivePiece.Position.Y));

    public void Update(float deltaSeconds, InputSnapshot input)
    {
        if (Status != GameStatus.Running)
        {
            return;
        }

        if (input.MoveLeft)
        {
            TryMove(-1, 0);
        }

        if (input.MoveRight)
        {
            TryMove(1, 0);
        }

        if (input.Rotate)
        {
            TryRotate();
        }

        if (input.HardDrop)
        {
            HardDrop();
            return;
        }

        var interval = input.SoftDrop ? SoftDropSeconds : BaseDropIntervalSeconds;
        dropProgress += deltaSeconds / interval;
        while (dropProgress >= 1.0)
        {
            dropProgress -= 1.0;
            if (!TryMove(0, 1))
            {
                LockPiece();
                return;
            }
        }
    }

    private bool TryMove(int dx, int dy)
    {
        var candidate = ActivePiece.WithPosition(ActivePiece.Position.Offset(dx, dy));
        if (!Board.CanPlace(candidate))
        {
            return false;
        }

        ActivePiece = candidate;
        return true;
    }

    private void TryRotate()
    {
        var rotated = ActivePiece.WithRotation((ActivePiece.Rotation + 1) % 4);
        // Try small horizontal kicks before rejecting a rotation at a wall.
        ReadOnlySpan<int> offsets = [0, -1, 1, -2, 2];
        foreach (var dx in offsets)
        {
            var candidate = rotated.WithPosition(rotated.Position.Offset(dx, 0));
            if (Board.CanPlace(candidate))
            {
                ActivePiece = candidate;
                return;
            }
        }
    }

    private void HardDrop()
    {
        while (TryMove(0, 1))
        {
        }

        LockPiece();
    }

    private void LockPiece()
    {
        dropProgress = 0;
        if (ActivePieceBlocks.Any(block => block.Y < 0))
        {
            Status = GameStatus.GameOver;
            return;
        }

        Board.Place(ActivePiece);
        var cleared = Board.ClearCompletedLines();
        if (cleared > 0)
        {
            LinesCleared += cleared;
            Score += cleared switch
            {
                1 => 100,
                2 => 300,
                3 => 500,
                _ => 800,
            };
        }

        ActivePiece = CreateRandomPiece();
        if (!Board.CanPlace(ActivePiece))
        {
            Status = GameStatus.GameOver;
        }
    }

    private TetrominoInstance CreateRandomPiece()
    {
        var values = Enum.GetValues<PieceType>();
        var type = values[random.Next(values.Length)];
        return new TetrominoInstance(type, new GridPoint(3, -1), 0);
    }

    public void Start()
    {
        if (Status is GameStatus.Stopped or GameStatus.GameOver)
        {
            Reset();
        }

        Status = GameStatus.Running;
    }

    public void Pause()
    {
        if (Status == GameStatus.Running)
        {
            Status = GameStatus.Paused;
        }
    }

    public void ResetGame()
    {
        Reset();
        Status = GameStatus.Stopped;
    }

    private void Reset()
    {
        Board.Clear();
        Score = 0;
        LinesCleared = 0;
        ActivePiece = CreateRandomPiece();
        dropProgress = 0f;
    }
}
