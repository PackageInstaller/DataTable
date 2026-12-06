namespace GameLogic.Helper;

public class VecInt4
{
	public int x;

	public int y;

	public int z;

	public int w;

	public static VecInt4 zero => new VecInt4(0, 0, 0, 0);

	public VecInt4(int in_x, int in_y, int in_z, int in_w)
	{
		x = in_x;
		y = in_y;
		z = in_z;
		w = in_w;
	}

	public bool Equals(VecInt4 other)
	{
		if (x == other.x && y == other.y && z == other.z)
		{
			return w == other.w;
		}
		return false;
	}
}
