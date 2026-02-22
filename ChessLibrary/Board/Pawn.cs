
namespace ChessLibrary.Board;

public class Pawn
{
    public Color color;
    public bool WasMoved;
    public bool IsMovePossible(Coordinate start, Coordinate target)
    {
        if (color == Color.White)
        {
            if (target.X - start.X == 0 && target.Y - start.Y == 1)
                return true;
            if (target.X - start.X == 0 && target.Y - start.Y == 2 && !WasMoved)
                return true;
            if (Math.Abs(target.X - start.X) == 1 && target.Y - start.Y == 1)
                return true;
        }
        if (color == Color.Black)
        {
            if (target.X - start.X == 0 && target.Y - start.Y == -1)
                return true;
            if (target.X - start.X == 0 && target.Y - start.Y == -2 && !WasMoved)
                return true;
            if (Math.Abs(target.X - start.X) == 1 && target.Y - start.Y == -1)
                return true;
        }
        return false;
    }
}
