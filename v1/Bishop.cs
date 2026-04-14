public class Bishop : Piece
{
    public Bishop()
    {
        PieceName = "Bishop";
    }

    public override List<(int x, int y)> GetAllowedMoves(Board board)
    {
        var moves = new List<(int x, int y)>();
        foreach ((int dx, int dy) in new[] { (1, 1), (-1, 1), (1, -1), (-1, -1) })
            board.AppendRayMoves(Position.x, Position.y, dx, dy, IsWhite, moves);
        return moves;
    }
}
