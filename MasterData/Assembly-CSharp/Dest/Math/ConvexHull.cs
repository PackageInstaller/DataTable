using System.Collections.Generic;

namespace Dest.Math;

public static class ConvexHull
{
	public static bool Create2D(IList<Vector2D> _1, out int[] _1, out int _1, double _1 = 1E-05)
	{
		if (_1 == null || _1.Count == 0)
		{
			_1 = null;
			_1 = -1;
			return false;
		}
		_1 = ((_1 >= 0.0) ? _1 : 0.0);
		return ConvexHull2.Create(_1, _1, out _1, out _1);
	}

	public static bool Create3D(IList<Vector3D> _1, out int[] _1, out int _1, double _1 = 1E-05)
	{
		if (_1 == null || _1.Count == 0)
		{
			_1 = null;
			_1 = -1;
			return false;
		}
		_1 = ((_1 >= 0.0) ? _1 : 0.0);
		return ConvexHull3.Create(_1, _1, out _1, out _1);
	}
}
