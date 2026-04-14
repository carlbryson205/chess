public class Board
{
    private Piece?[,] grid = new Piece[8, 8];

    public Board()
    {
        InitializeStandardBoard();
    }

    /// <summary>
    /// Sliding moves: empty squares along the ray, then optionally one capture of an enemy.
    /// </summary>
    public void AppendRayMoves(int x, int y, int dx, int dy, bool isWhite, List<(int x, int y)> moves)
    {
        int nx = x + dx, ny = y + dy;
        while (IsInsideBoard(nx, ny))
        {
            Piece? p = GetPiece(nx, ny);
            if (p == null)
            {
                moves.Add((nx, ny));
                nx += dx;
                ny += dy;
                continue;
            }

            if (p.IsWhite != isWhite)
                moves.Add((nx, ny));
            break;
        }
    }

    private void InitializeStandardBoard()
    {
        grid[0, 7] = new Rook { Position = (0, 7), IsWhite = false };
        grid[1, 7] = new Knight { Position = (1, 7), IsWhite = false };
        grid[2, 7] = new Bishop { Position = (2, 7), IsWhite = false };
        grid[3, 7] = new Queen { Position = (3, 7), IsWhite = false };
        grid[4, 7] = new King { Position = (4, 7), IsWhite = false };
        grid[5, 7] = new Bishop { Position = (5, 7), IsWhite = false };
        grid[6, 7] = new Knight { Position = (6, 7), IsWhite = false };
        grid[7, 7] = new Rook { Position = (7, 7), IsWhite = false };
        for (int x = 0; x < 8; x++)
            grid[x, 6] = new Pawn { Position = (x, 6), IsWhite = false };

        grid[0, 0] = new Rook { Position = (0, 0), IsWhite = true };
        grid[1, 0] = new Knight { Position = (1, 0), IsWhite = true };
        grid[2, 0] = new Bishop { Position = (2, 0), IsWhite = true };
        grid[3, 0] = new Queen { Position = (3, 0), IsWhite = true };
        grid[4, 0] = new King { Position = (4, 0), IsWhite = true };
        grid[5, 0] = new Bishop { Position = (5, 0), IsWhite = true };
        grid[6, 0] = new Knight { Position = (6, 0), IsWhite = true };
        grid[7, 0] = new Rook { Position = (7, 0), IsWhite = true };
        for (int x = 0; x < 8; x++)
            grid[x, 1] = new Pawn { Position = (x, 1), IsWhite = true };
    }

    public Piece? GetPiece(int x, int y)
    {
        return grid[x, y];
    }

    public bool IsInsideBoard(int x, int y)
    {
        return x >= 0 && x < 8 && y >= 0 && y < 8;
    }

    public void MovePiece((int x, int y) from, (int x, int y) to)
    {
        Piece? piece = grid[from.x, from.y];

        grid[to.x, to.y] = piece;
        grid[from.x, from.y] = null;

        if (piece != null)
        {
            piece.Position = to;
            if (piece is Pawn pawn && (to.y == 7 || to.y == 0))
            {
                var queen = new Queen { Position = to, IsWhite = pawn.IsWhite };
                grid[to.x, to.y] = queen;
            }
        }
    }

    public bool IsOccupied(int x, int y)
    {
        return grid[x, y] != null;
    }
}
