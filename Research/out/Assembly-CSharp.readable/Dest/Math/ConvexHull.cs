using System.Collections.Generic;

namespace Dest.Math;

public static class ConvexHull
{
	public static bool Create2D(IList<Vector2D> p1, out int[] p2, out int p3, double p4 = 1E-05)
	{
		if (p1 == null || p1.Count == 0)
		{
			p2 = null;
			p3 = -1;
			return false;
		}
		p4 = ((p4 >= 0.0) ? p4 : 0.0);
		return ConvexHull2.Create(p1, p4, out p3, out p2);
	}

	public static bool Create3D(IList<Vector3D> p1, out int[] p2, out int p3, double p4 = 1E-05)
	{
		if (p1 == null || p1.Count == 0)
		{
			p2 = null;
			p3 = -1;
			return false;
		}
		p4 = ((p4 >= 0.0) ? p4 : 0.0);
		return ConvexHull3.Create(p1, p4, out p3, out p2);
	}
}
