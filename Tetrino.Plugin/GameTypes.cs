using System.Numerics;

namespace Tetrino.Plugin;

public enum PieceType
{
    I,
    O,
    T,
    S,
    Z,
    J,
    L,
}

public readonly record struct GridPoint(int X, int Y)
{
    public GridPoint Offset(int dx, int dy) => new(X + dx, Y + dy);
}

public sealed record TetrominoInstance(PieceType Type, GridPoint Position, int Rotation)
{
    public TetrominoInstance WithPosition(GridPoint position) => this with { Position = position };

    public TetrominoInstance WithRotation(int rotation) => this with { Rotation = rotation };
}

public sealed record InputSnapshot(
    bool MoveLeft,
    bool MoveRight,
    bool SoftDrop,
    bool Rotate,
    bool HardDrop);

public sealed class TetrominoDefinition
{
    public TetrominoDefinition(PieceType type, bool[,] shape, Vector4 color)
    {
        Type = type;
        Shape = shape;
        Color = color;
    }

    public PieceType Type { get; }
    public bool[,] Shape { get; }
    public Vector4 Color { get; }
}
