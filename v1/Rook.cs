public class Rook : Piece
{
    public Rook()
    {
        PieceName = "Rook";
    }

    public override List<(int x, int y)> GetAllowedMoves(Board board)
    {
        var moves = new List<(int x, int y)>();
        foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            board.AppendRayMoves(Position.x, Position.y, dx, dy, IsWhite, moves);
        return moves;
    }
}
