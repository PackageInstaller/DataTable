namespace GameLogic.Helper;

public class VecLongIntInt
{
	public long x;

	public int y;

	public int z;

	public static VecLongIntInt zero => new VecLongIntInt(0L, 0, 0);

	public VecLongIntInt(long in_x, int in_y, int in_z)
	{
		x = in_x;
		y = in_y;
		z = in_z;
	}

	public bool Equals(VecLongIntInt other)
	{
		if (x == other.x && y == other.y)
		{
			return z == other.z;
		}
		return false;
	}
}
