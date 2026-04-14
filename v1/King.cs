public class King : Piece
{
    public King()
    {
        PieceName = "King";
    }

    public override List<(int x, int y)> GetAllowedMoves(Board board)
    {
        var moves = new List<(int x, int y)>();
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0)
                    continue;
                int nx = Position.x + dx, ny = Position.y + dy;
                if (!board.IsInsideBoard(nx, ny))
                    continue;
                Piece? target = board.GetPiece(nx, ny);
                if (target == null || target.IsWhite != IsWhite)
                    moves.Add((nx, ny));
            }
        }

        return moves;
    }
}
