


namespace ChessLibrary.Board;

public class Queen
{
    public Color color;
    public bool IsMovedPossible(Coordinate source, Coordinate target)
    {
        if (source.Y == target.Y && source.X == target.X)
            return false;
        return (Math.Abs(source.X - target.X) == Math.Abs(source.Y - target.Y)) ||
               (source.X == target.X || source.Y == target.Y);
    }
}
