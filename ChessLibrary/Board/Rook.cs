
namespace ChessLibrary.Board;

public class Rook
{
    public Color color;
    public bool IsMovedPossible(Coordinate source, Coordinate target)
    {
        if( source.Y == target.Y && source.X == target.X)
            return false;
        return  source.Y == target.Y || source.X == target.X;
    }
}
