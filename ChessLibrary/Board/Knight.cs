
namespace ChessLibrary.Board;

public class Knight
{
    public Color color;
    public bool IsMovedPossible(Coordinate source, Coordinate target)
    {
        if (source.Y == target.Y && source.X == target.X)
            return false;
        return (Math.Abs(source.X - target.X) == 2 && Math.Abs(source.Y - target.Y) == 1) || (Math.Abs(source.X - target.X) == 1 && Math.Abs(source.Y - target.Y) == 2);
    }
}
