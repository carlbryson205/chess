public class Knight : Piece
{
    public Knight()
    {
        PieceName = "Knight";
    }

    public override char DisplayLetter => 'N';

    private static readonly (int dx, int dy)[] Offsets =
    {
        (1, 2), (2, 1), (-1, 2), (-2, 1), (1, -2), (2, -1), (-1, -2), (-2, -1),
    };

    public override List<(int x, int y)> GetAllowedMoves(Board board)
    {
        var moves = new List<(int x, int y)>();
        foreach ((int dx, int dy) in Offsets)
        {
            int nx = Position.x + dx, ny = Position.y + dy;
            if (!board.IsInsideBoard(nx, ny))
                continue;
            Piece? target = board.GetPiece(nx, ny);
            if (target == null || target.IsWhite != IsWhite)
                moves.Add((nx, ny));
        }

        return moves;
    }
}
