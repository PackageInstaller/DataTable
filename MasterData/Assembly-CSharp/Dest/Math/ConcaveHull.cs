namespace Dest.Math;

public static class ConcaveHull
{
	public static bool Create2D(Vector2D[] _1, out int[] _1, out int[] _1, double _1, double _1 = 1E-05)
	{
		if (_1 <= 0.0)
		{
			_1 = (_1 = null);
			return false;
		}
		if (!ConvexHull.Create2D(_1, out _1, out var _2, _1))
		{
			_1 = (_1 = null);
			return false;
		}
		if (_2 != 2)
		{
			_1 = (_1 = null);
			return false;
		}
		bool flag = ConcaveHull2.Create(_1, out _1, _1, _1, _1);
		if (!flag)
		{
			_1 = null;
		}
		return flag;
	}

	public static bool Create2D(Vector2D[] _1, out int[] _1, double _1, double _1 = 1E-05)
	{
		int[] _2;
		return Create2D(_1, out _1, out _2, _1, _1);
	}
}
