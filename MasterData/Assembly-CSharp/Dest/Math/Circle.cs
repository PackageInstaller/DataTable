using System;

namespace Dest.Math;

public class Circle
{
	public static bool FindCircleNearestTangentPoint(Vector2D _1, double _1, Vector2D _1, bool _1, out Vector2D _1)
	{
		Vector2D vector2D = _1 - _1;
		double num = System.Math.Sqrt(vector2D.x * vector2D.x + vector2D.y * vector2D.y);
		_1 = default;
		if (num < _1)
		{
			_1 = Vector2D.zero;
			return false;
		}
		if (System.Math.Abs(num - _1) < 1E-05)
		{
			_1 = _1;
			return true;
		}
		double num2 = System.Math.Asin(_1 / num);
		double num3 = System.Math.Atan2(vector2D.y, vector2D.x);
		if (_1)
		{
			double num4 = num3 + num2;
			_1.x += _1 * (0.0 - System.Math.Sin(num4));
			_1.y += _1 * System.Math.Cos(num4);
		}
		else
		{
			double num5 = num3 - num2;
			_1.x += _1 * System.Math.Sin(num5);
			_1.y += _1 * (0.0 - System.Math.Cos(num5));
		}
		return true;
	}

	public static Vector2D FindCircleNearestPoint(Vector2D _1, double _1, Vector2D _1)
	{
		Vector2D vector2D = _1 - _1;
		double num = System.Math.Sqrt(vector2D.x * vector2D.x + vector2D.y * vector2D.y);
		if (num > 0.0)
		{
			return _1 - vector2D * (_1 / num);
		}
		return _1 + new Vector2D(_1, 0.0);
	}
}
