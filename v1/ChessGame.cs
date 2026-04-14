public class ChessGame
{
    private readonly Board _board;
    private bool _whiteToMove = true;
    private string? _lastMoveUci;

    public ChessGame()
    {
        _board = new Board();
    }

    public ChessGame(Board board)
    {
        _board = board;
    }

    /// <summary>
    /// Renders the board: empty squares as 0; pieces as the first letter of
    /// <see cref="Piece.PieceName"/> (uppercase for white, lowercase for black).
    /// </summary>
    public void Render()
    {
        // File axis (top): corner + gap column + a–h (one space between letters); aligns with rank rows
        Console.Write("   ");
        Console.Write('a');
        for (int x = 1; x < 8; x++)
        {
            Console.Write(' ');
            Console.Write((char)('a' + x));
        }

        Console.WriteLine(' ');

        // Blank line separates coordinate axes from the board grid
        Console.WriteLine();

        for (int y = 7; y >= 0; y--)
        {
            // Rank axis + one space before board (same horizontal start as file letters)
            Console.Write($"{y + 1} ");
            Console.Write(' ');
            for (int x = 0; x < 8; x++)
            {
                Piece? piece = _board.GetPiece(x, y);
                if (piece == null)
                {
                    Console.Write("0 ");
                }
                else
                {
                    char letter = piece.DisplayLetter;
                    if (!piece.IsWhite)
                        letter = char.ToLowerInvariant(letter);
                    Console.Write($"{letter} ");
                }
            }
            Console.WriteLine();
        }
    }

    private static void TryClearConsole()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // No console buffer (some hosts / pipes) — continue without clearing.
        }
    }

    private static void RenderLegend()
    {
        Console.WriteLine("Legend: 0 = empty square");
        Console.WriteLine("  Uppercase = White    lowercase = Black");
        Console.WriteLine("  P = Pawn   R = Rook   N = Knight   B = Bishop   Q = Queen   K = King");
    }

    private void RenderHeader()
    {
        Console.WriteLine("=== Chess (console) ===");
        string side = _whiteToMove ? "White" : "Black";
        string last = _lastMoveUci != null ? _lastMoveUci : "— (none yet)";
        Console.WriteLine($"{side} to move    |    Last move: {last}");
        Console.WriteLine();
    }

    private void RenderFullScreen()
    {
        TryClearConsole();
        RenderHeader();
        RenderLegend();
        Console.WriteLine();
        Render();
        Console.WriteLine();
        Console.WriteLine("Commands:  help  ?  board  quit  (q)");
        Console.WriteLine("Moves (UCI): four characters from-square then to-square, e.g. e2e4  or  e2 e4");
    }

    private static void ShowHelp()
    {
        Console.WriteLine();
        Console.WriteLine("--- Help ---");
        Console.WriteLine("Moves use UCI square names: file a–h and rank 1–8.");
        Console.WriteLine("  Example: e2e4  moves from e2 to e4 (pawn advances).");
        Console.WriteLine("  You may also write the two squares with a space: e2 e4");
        Console.WriteLine();
        Console.WriteLine("Commands:");
        Console.WriteLine("  help, ?     Show this text.");
        Console.WriteLine("  board       Redraw the board and legend.");
        Console.WriteLine("  quit, q     Exit the game.");
        Console.WriteLine();
        Console.WriteLine("Rules note: castling and en passant are not implemented.");
        Console.WriteLine("Moves are not filtered for check — a king may move into attack.");
        Console.WriteLine("Pawn reaching the last rank promotes to a queen automatically.");
        Console.WriteLine("------------");
        Console.WriteLine("Press Enter to return to the game...");
        Console.ReadLine();
    }

    public void Run()
    {
        RenderFullScreen();
        Console.WriteLine();

        while (true)
        {
            string side = _whiteToMove ? "White" : "Black";
            Console.Write($"{side} to move. Enter UCI move or command: ");

            string? line = Console.ReadLine();
            if (line == null)
                break;

            line = line.Trim();
            if (line.Length == 0)
                continue;

            if (TryHandleCommand(line, out bool shouldExit))
            {
                if (shouldExit)
                    break;
                continue;
            }

            if (!TryParseUciMove(line, out int fx, out int fy, out int tx, out int ty, out string? parseError))
            {
                Console.WriteLine(parseError ?? "Could not read that as a UCI move.");
                PauseToRead();
                RenderFullScreen();
                continue;
            }

            string fromSq = SquareToUci(fx, fy);
            string toSq = SquareToUci(tx, ty);

            Piece? piece = _board.GetPiece(fx, fy);
            if (piece == null)
            {
                Console.WriteLine($"There is no piece on {fromSq}. Pick a square that has one of your pieces.");
                PauseToRead();
                RenderFullScreen();
                continue;
            }

            if (piece.IsWhite != _whiteToMove)
            {
                string owner = piece.IsWhite ? "White" : "Black";
                string turn = _whiteToMove ? "White" : "Black";
                Console.WriteLine(
                    $"The piece on {fromSq} belongs to {owner}, but it is {turn}'s turn. Move one of {turn}'s pieces instead.");
                PauseToRead();
                RenderFullScreen();
                continue;
            }

            var allowed = piece.GetAllowedMoves(_board);
            if (!allowed.Contains((tx, ty)))
            {
                string pieceLabel = piece.PieceName.ToLowerInvariant();
                string allowedText = FormatAllowedDestinations(allowed);
                Console.WriteLine(
                    $"A {pieceLabel} cannot go from {fromSq} to {toSq} with the current rules.");
                Console.WriteLine($"Legal destination squares from {fromSq}: {allowedText}");
                PauseToRead();
                RenderFullScreen();
                continue;
            }

            _board.MovePiece((fx, fy), (tx, ty));
            _lastMoveUci = $"{fromSq}{toSq}";
            _whiteToMove = !_whiteToMove;
            RenderFullScreen();
        }
    }

    private bool TryHandleCommand(string line, out bool shouldExit)
    {
        shouldExit = false;
        if (line.Equals("quit", StringComparison.OrdinalIgnoreCase) ||
            line.Equals("q", StringComparison.OrdinalIgnoreCase))
        {
            shouldExit = true;
            return true;
        }

        if (line.Equals("help", StringComparison.OrdinalIgnoreCase) ||
            line.Equals("?", StringComparison.OrdinalIgnoreCase))
        {
            ShowHelp();
            RenderFullScreen();
            return true;
        }

        if (line.Equals("board", StringComparison.OrdinalIgnoreCase))
        {
            RenderFullScreen();
            return true;
        }

        return false;
    }

    private static void PauseToRead()
    {
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }

    /// <summary>UCI square: a1–h8 → internal (x, y) with rank 1 at y=0.</summary>
    private static string SquareToUci(int x, int y)
    {
        return $"{(char)('a' + x)}{y + 1}";
    }

    private static bool TryParseSquare(string twoChars, out int x, out int y)
    {
        x = y = 0;
        if (twoChars.Length != 2)
            return false;

        char file = char.ToLowerInvariant(twoChars[0]);
        char rank = twoChars[1];
        if (file < 'a' || file > 'h')
            return false;
        if (rank < '1' || rank > '8')
            return false;

        x = file - 'a';
        y = rank - '1';
        return true;
    }

    private static bool TryParseUciMove(string line, out int fx, out int fy, out int tx, out int ty, out string? error)
    {
        fx = fy = tx = ty = 0;
        error = null;

        string trimmed = line.Trim();
        string fromToken;
        string toToken;

        if (trimmed.Length == 4 && !char.IsWhiteSpace(trimmed[0]))
        {
            fromToken = trimmed.Substring(0, 2);
            toToken = trimmed.Substring(2, 2);
        }
        else
        {
            string[] parts = trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
            {
                error =
                    "A UCI move looks like e2e4 (from-square then to-square, four letters/digits), or e2 e4 with a space. " +
                    "Files are a–h; ranks are 1–8. Type help for examples.";
                return false;
            }

            fromToken = parts[0];
            toToken = parts[1];
        }

        if (!TryParseSquare(fromToken, out fx, out fy))
        {
            error =
                $"“{fromToken}” is not a valid square. Use a file a–h and a rank 1–8, for example e2 or h8.";
            return false;
        }

        if (!TryParseSquare(toToken, out tx, out ty))
        {
            error =
                $"“{toToken}” is not a valid square. Use a file a–h and a rank 1–8, for example e4 or a1.";
            return false;
        }

        return true;
    }

    private static string FormatAllowedDestinations(List<(int x, int y)> allowed)
    {
        if (allowed.Count == 0)
            return "(none — this piece has no legal moves right now.)";

        return string.Join(", ", allowed.Select(m => SquareToUci(m.x, m.y)));

    }

    public static void Main(string[] args)
    {
        new ChessGame().Run();
    }
}
