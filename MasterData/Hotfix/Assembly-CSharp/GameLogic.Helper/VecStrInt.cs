namespace GameLogic.Helper;

public class VecStrInt
{
	public string x;

	public int y;

	public static VecStrInt zeroForRead = new VecStrInt(string.Empty, 0);

	public string Str
	{
		get
		{
			return x;
		}
		set
		{
			x = value;
		}
	}

	public int Int
	{
		get
		{
			return y;
		}
		set
		{
			y = value;
		}
	}

	public static VecStrInt zero => new VecStrInt(string.Empty, 0);

	public VecStrInt(string in_x, int in_y)
	{
		x = in_x;
		y = in_y;
	}

	public bool Equals(VecStrInt other)
	{
		if (x == other.x)
		{
			return y == other.y;
		}
		return false;
	}
}
