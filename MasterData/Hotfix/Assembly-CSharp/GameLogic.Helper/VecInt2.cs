namespace GameLogic.Helper;

public struct VecInt2
{
	public int x;

	public int y;

	public int acquireId => x;

	public int stepId => y;

	public static VecInt2 zero => new VecInt2(0, 0);

	public static VecInt2 minusOne => new VecInt2(-1, -1);

	public static VecInt2 one => new VecInt2(1, 1);

	public VecInt2(int in_x, int in_y)
	{
		x = in_x;
		y = in_y;
	}

	public bool Equals(VecInt2 other)
	{
		if (x == other.x)
		{
			return y == other.y;
		}
		return false;
	}

	public static VecInt2 operator -(VecInt2 x, VecInt2 y)
	{
		if (x.x == y.x)
		{
			return new VecInt2(x.x, x.y - y.y);
		}
		return minusOne;
	}
}
