using System;

namespace GameLogic.Helper;

[Serializable]
public class VecStr2
{
	public string x;

	public string y;

	public static VecStr2 zero => new VecStr2("", "");

	public VecStr2(string in_x, string in_y)
	{
		x = in_x;
		y = in_y;
	}

	public bool Equals(VecStr2 other)
	{
		if (x == other.x)
		{
			return y == other.y;
		}
		return false;
	}
}
