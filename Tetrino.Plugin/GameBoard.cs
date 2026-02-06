namespace Tetrino.Plugin;

public sealed class GameBoard
{
    public GameBoard(int width, int height)
    {
        Width = width;
        Height = height;
        Cells = new PieceType?[height, width];
    }

    public int Width { get; }
    public int Height { get; }
    public PieceType?[,] Cells { get; }

    public void Clear()
    {
        Array.Clear(Cells, 0, Cells.Length);
    }

    public bool CanPlace(TetrominoInstance piece)
    {
        foreach (var block in TetrominoDefinitions.GetBlocks(piece.Type, piece.Rotation))
        {
            var x = piece.Position.X + block.X;
            var y = piece.Position.Y + block.Y;

            if (x < 0 || x >= Width)
            {
                return false;
            }

            if (y >= Height)
            {
                return false;
            }

            if (y < 0)
            {
                continue;
            }

            if (Cells[y, x] is not null)
            {
                return false;
            }
        }

        return true;
    }

    public void Place(TetrominoInstance piece)
    {
        foreach (var block in TetrominoDefinitions.GetBlocks(piece.Type, piece.Rotation))
        {
            var x = piece.Position.X + block.X;
            var y = piece.Position.Y + block.Y;
            if (y < 0 || y >= Height || x < 0 || x >= Width)
            {
                continue;
            }

            Cells[y, x] = piece.Type;
        }
    }

    public int ClearCompletedLines()
    {
        var cleared = 0;
        for (var y = Height - 1; y >= 0; y--)
        {
            var full = true;
            for (var x = 0; x < Width; x++)
            {
                if (Cells[y, x] is null)
                {
                    full = false;
                    break;
                }
            }

            if (!full)
            {
                continue;
            }

            cleared++;
            for (var pullRow = y; pullRow > 0; pullRow--)
            {
                for (var x = 0; x < Width; x++)
                {
                    Cells[pullRow, x] = Cells[pullRow - 1, x];
                }
            }

            for (var x = 0; x < Width; x++)
            {
                Cells[0, x] = null;
            }

            y++;
        }

        return cleared;
    }
}
