public class Pawn : Piece
{
    public Pawn()
    {
        PieceName = "Pawn";
    }

    public override List<(int x, int y)> GetAllowedMoves(Board board)
    {
        var moves = new List<(int x, int y)>();

        int direction = IsWhite ? 1 : -1;
        int x = Position.x, y = Position.y;

        int forwardOne = y + direction;
        if (board.IsInsideBoard(x, forwardOne) && !board.IsOccupied(x, forwardOne))
            moves.Add((x, forwardOne));

        int startRank = IsWhite ? 1 : 6;
        if (y == startRank)
        {
            int mid = y + direction;
            int forwardTwo = y + 2 * direction;
            if (board.IsInsideBoard(x, forwardTwo) &&
                !board.IsOccupied(x, mid) &&
                !board.IsOccupied(x, forwardTwo))
                moves.Add((x, forwardTwo));
        }

        foreach (int dx in new[] { -1, 1 })
        {
            int cx = x + dx, cy = y + direction;
            if (!board.IsInsideBoard(cx, cy))
                continue;
            Piece? target = board.GetPiece(cx, cy);
            if (target != null && target.IsWhite != IsWhite)
                moves.Add((cx, cy));
        }

        return moves;
    }
}
