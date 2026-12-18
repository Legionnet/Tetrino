using System.Numerics;

namespace Tetrino.Plugin;

public static class TetrominoDefinitions
{
    private static readonly Dictionary<PieceType, TetrominoDefinition> Definitions = new()
    {
        [PieceType.I] = new TetrominoDefinition(
            PieceType.I,
            new[,]
            {
                { false, false, false, false },
                { true, true, true, true },
                { false, false, false, false },
                { false, false, false, false },
            },
            new Vector4(0.2f, 0.8f, 0.9f, 1f)),
        [PieceType.O] = new TetrominoDefinition(
            PieceType.O,
            new[,]
            {
                { false, true, true, false },
                { false, true, true, false },
                { false, false, false, false },
                { false, false, false, false },
            },
            new Vector4(0.9f, 0.85f, 0.2f, 1f)),
        [PieceType.T] = new TetrominoDefinition(
            PieceType.T,
            new[,]
            {
                { false, true, false, false },
                { true, true, true, false },
                { false, false, false, false },
                { false, false, false, false },
            },
            new Vector4(0.7f, 0.3f, 0.9f, 1f)),
        [PieceType.S] = new TetrominoDefinition(
            PieceType.S,
            new[,]
            {
                { false, true, true, false },
                { true, true, false, false },
                { false, false, false, false },
                { false, false, false, false },
            },
            new Vector4(0.3f, 0.9f, 0.4f, 1f)),
        [PieceType.Z] = new TetrominoDefinition(
            PieceType.Z,
            new[,]
            {
                { true, true, false, false },
                { false, true, true, false },
                { false, false, false, false },
                { false, false, false, false },
            },
            new Vector4(0.9f, 0.3f, 0.3f, 1f)),
        [PieceType.J] = new TetrominoDefinition(
            PieceType.J,
            new[,]
            {
                { true, false, false, false },
                { true, true, true, false },
                { false, false, false, false },
                { false, false, false, false },
            },
            new Vector4(0.3f, 0.4f, 0.9f, 1f)),
        [PieceType.L] = new TetrominoDefinition(
            PieceType.L,
            new[,]
            {
                { false, false, true, false },
                { true, true, true, false },
                { false, false, false, false },
                { false, false, false, false },
            },
            new Vector4(0.9f, 0.55f, 0.2f, 1f)),
    };

    public static TetrominoDefinition GetDefinition(PieceType type) => Definitions[type];

    public static Vector4 GetColor(PieceType type) => Definitions[type].Color;

    public static IEnumerable<GridPoint> GetBlocks(PieceType type, int rotation)
    {
        var definition = Definitions[type];
        var shape = definition.Shape;
        // The square stays fixed. Only the long bar uses the full 4x4 pivot.
        var rotationNormalized = type == PieceType.O ? 0 : ((rotation % 4) + 4) % 4;
        var edge = type == PieceType.I ? 3 : 2;

        for (var y = 0; y < 4; y++)
        {
            for (var x = 0; x < 4; x++)
            {
                if (!shape[y, x])
                {
                    continue;
                }

                var rotated = rotationNormalized switch
                {
                    0 => new GridPoint(x, y),
                    1 => new GridPoint(edge - y, x),
                    2 => new GridPoint(edge - x, edge - y),
                    3 => new GridPoint(y, edge - x),
                    _ => new GridPoint(x, y),
                };

                yield return rotated;
            }
        }
    }
}
