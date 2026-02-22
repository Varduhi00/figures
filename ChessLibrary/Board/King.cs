
namespace ChessLibrary.Board;

public class King
{
    public Color color;
    public bool IsMovedPossible(Coordinate source, Coordinate target)
    {
        if (source.Y == target.Y && source.X == target.X)
            return false;
        return Math.Abs((int)source.X - (int)target.X) <= 1 && Math.Abs(source.Y - target.Y) <= 1;
    }
}
