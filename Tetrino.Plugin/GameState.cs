namespace Tetrino.Plugin;

public enum GameStatus
{
    Stopped,
    Running,
    Paused,
}

public sealed class GameState
{
    private const float BaseDropIntervalSeconds = 0.65f;
    private readonly Random random = new();
    private float dropTimer;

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

        HandleInput(input);

        dropTimer += deltaSeconds;
        if (dropTimer >= BaseDropIntervalSeconds)
        {
            dropTimer = 0f;
            if (!TryMove(0, 1))
            {
                LockPiece();
            }
        }
    }

    private void HandleInput(InputSnapshot input)
    {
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

        if (input.SoftDrop)
        {
            if (!TryMove(0, 1))
            {
                LockPiece();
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
        if (Board.CanPlace(rotated))
        {
            ActivePiece = rotated;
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
            Reset();
            Status = GameStatus.Stopped;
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
        if (Status == GameStatus.Stopped)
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
        dropTimer = 0f;
    }
}
