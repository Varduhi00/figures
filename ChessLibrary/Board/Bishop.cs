
namespace ChessLibrary.Board;

public class Bishop
{
    public Color color;
    public bool IsMovedPossible(Coordinate source, Coordinate target)
    {
        int xDiff = Math.Abs(source.X - target.X);
        int yDiff = Math.Abs(source.Y - target.Y);
        if (xDiff == 0 && yDiff == 0)
            return false;
        return xDiff == yDiff;
    }
}
