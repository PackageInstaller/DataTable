namespace GameLogic.Helper;

public class VecStrStrInt
{
	public string x;

	public string y;

	public int z;

	public static VecStrStrInt zeroForRead = new VecStrStrInt(string.Empty, string.Empty, 0);

	public static VecStrStrInt zero => new VecStrStrInt(string.Empty, string.Empty, 0);

	public VecStrStrInt(string in_x, string in_y, int in_z)
	{
		x = in_x;
		y = in_y;
		z = in_z;
	}

	public bool Equals(VecStrStrInt other)
	{
		if (x == other.x && y == other.y)
		{
			return z == other.z;
		}
		return false;
	}
}
