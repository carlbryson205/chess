public abstract class Piece
{
    public string PieceName { get; protected set; } = "";

    public (int x, int y) Position { get; set; }

    public bool IsWhite { get; set; }

    /// <summary>Letter shown on the board (uppercase). Knight uses N, not K.</summary>
    public virtual char DisplayLetter => char.ToUpperInvariant(PieceName[0]);

    public abstract List<(int x, int y)> GetAllowedMoves(Board board);
}
