namespace GameLogic.Helper;

public class VecInt3
{
	public int x;

	public int y;

	public int z;

	public static VecInt3 zero => new VecInt3(0, 0, 0);

	public VecInt3(int in_x, int in_y, int in_z)
	{
		x = in_x;
		y = in_y;
		z = in_z;
	}

	public bool Equals(VecInt3 other)
	{
		if (x == other.x && y == other.y)
		{
			return z == other.z;
		}
		return false;
	}
}
