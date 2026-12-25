using System;

namespace Dest.Math;

public class Circle
{
	public static bool FindCircleNearestTangentPoint(Vector2D p1, double p2, Vector2D p3, bool p4, out Vector2D p5)
	{
		Vector2D vector2D = p1 - p3;
		double num = System.Math.Sqrt(vector2D.x * vector2D.x + vector2D.y * vector2D.y);
		p5 = default;
		if (num < p2)
		{
			p5 = Vector2D.zero;
			return false;
		}
		if (System.Math.Abs(num - p2) < 1E-05)
		{
			p5 = p3;
			return true;
		}
		double num2 = System.Math.Asin(p2 / num);
		double num3 = System.Math.Atan2(vector2D.y, vector2D.x);
		if (p4)
		{
			double num4 = num3 + num2;
			p5.x = p1.x + p2 * (0.0 - System.Math.Sin(num4));
			p5.y = p1.y + p2 * System.Math.Cos(num4);
		}
		else
		{
			double num5 = num3 - num2;
			p5.x = p1.x + p2 * System.Math.Sin(num5);
			p5.y = p1.y + p2 * (0.0 - System.Math.Cos(num5));
		}
		return true;
	}

	public static Vector2D FindCircleNearestPoint(Vector2D p1, double p2, Vector2D p3)
	{
		Vector2D vector2D = p1 - p3;
		double num = System.Math.Sqrt(vector2D.x * vector2D.x + vector2D.y * vector2D.y);
		if (num > 0.0)
		{
			return p1 - vector2D * (p2 / num);
		}
		return p1 + new Vector2D(p2, 0.0);
	}
}
