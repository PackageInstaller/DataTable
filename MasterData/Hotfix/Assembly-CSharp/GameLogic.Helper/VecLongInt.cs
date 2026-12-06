namespace GameLogic.Helper;

public class VecLongInt
{
	public long x;

	public int y;

	public static VecLongInt zero => new VecLongInt(0L, 0);

	public VecLongInt(long in_x, int in_y)
	{
		x = in_x;
		y = in_y;
	}

	public bool Equals(VecLongInt other)
	{
		if (x == other.x)
		{
			return y == other.y;
		}
		return false;
	}
}
