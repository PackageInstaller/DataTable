namespace Dest.Math;

public static class ConcaveHull
{
	public static bool Create2D(Vector2D[] p1, out int[] p2, out int[] p3, double p4, double p5 = 1E-05)
	{
		if (p4 <= 0.0)
		{
			p2 = (p3 = null);
			return false;
		}
		if (!ConvexHull.Create2D(p1, out p3, out var p6, p5))
		{
			p2 = (p3 = null);
			return false;
		}
		if (p6 != 2)
		{
			p2 = (p3 = null);
			return false;
		}
		bool flag = ConcaveHull2.Create(p1, out p2, p3, p4, p5);
		if (!flag)
		{
			p3 = null;
		}
		return flag;
	}

	public static bool Create2D(Vector2D[] p1, out int[] p2, double p3, double p4 = 1E-05)
	{
		int[] p5;
		return Create2D(p1, out p2, out p5, p3, p4);
	}
}
