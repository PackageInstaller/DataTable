using System;

namespace Dest.Math;

public static class Distance
{
	public static double Line2Line2(ref Line2 p1, ref Line2 p2)
	{
		return System.Math.Sqrt(SqrLine2Line2(ref p1, ref p2));
	}

	public static double Line2Line2(ref Line2 p1, ref Line2 p2, out Vector2D p3, out Vector2D p4)
	{
		return System.Math.Sqrt(SqrLine2Line2(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrLine2Line2(ref Line2 p1, ref Line2 p2)
	{
		Vector2D p3 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p3.Dot(p1.Direction);
		double sqrMagnitude = p3.sqrMagnitude;
		double num3;
		if (System.Math.Abs(1.0 - num * num) >= 1E-05)
		{
			num3 = 0.0;
		}
		else
		{
			double num4 = 0.0 - num2;
			num3 = num2 * num4 + sqrMagnitude;
			if (num3 < 0.0)
			{
				num3 = 0.0;
			}
		}
		return num3;
	}

	public static double SqrLine2Line2(ref Line2 p1, ref Line2 p2, out Vector2D p3, out Vector2D p4)
	{
		Vector2D p5 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p5.Dot(p1.Direction);
		double sqrMagnitude = p5.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num6;
		double num7;
		double num8;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - p5.Dot(p2.Direction);
			double num5 = 1.0 / num3;
			num6 = (num * num4 - num2) * num5;
			num7 = (num * num2 - num4) * num5;
			num8 = 0.0;
		}
		else
		{
			num6 = 0.0 - num2;
			num7 = 0.0;
			num8 = num2 * num6 + sqrMagnitude;
			if (num8 < 0.0)
			{
				num8 = 0.0;
			}
		}
		p3 = p1.Center + num6 * p1.Direction;
		p4 = p2.Center + num7 * p2.Direction;
		return num8;
	}

	public static double Line2Ray2(ref Line2 p1, ref Ray2 p2)
	{
		return System.Math.Sqrt(SqrLine2Ray2(ref p1, ref p2));
	}

	public static double Line2Ray2(ref Line2 p1, ref Ray2 p2, out Vector2D p3, out Vector2D p4)
	{
		return System.Math.Sqrt(SqrLine2Ray2(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrLine2Ray2(ref Line2 p1, ref Ray2 p2)
	{
		Vector2D p3 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p3.Dot(p1.Direction);
		double sqrMagnitude = p3.sqrMagnitude;
		double num4;
		if (System.Math.Abs(1.0 - num * num) >= 1E-05)
		{
			double num3 = 0.0 - p3.Dot(p2.Direction);
			if (num * num2 - num3 >= 0.0)
			{
				num4 = 0.0;
			}
			else
			{
				double num5 = 0.0 - num2;
				num4 = num2 * num5 + sqrMagnitude;
				if (num4 < 0.0)
				{
					num4 = 0.0;
				}
			}
		}
		else
		{
			double num5 = 0.0 - num2;
			num4 = num2 * num5 + sqrMagnitude;
			if (num4 < 0.0)
			{
				num4 = 0.0;
			}
		}
		return num4;
	}

	public static double SqrLine2Ray2(ref Line2 p1, ref Ray2 p2, out Vector2D p3, out Vector2D p4)
	{
		Vector2D p5 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p5.Dot(p1.Direction);
		double sqrMagnitude = p5.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num7;
		double num5;
		double num8;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - p5.Dot(p2.Direction);
			num5 = num * num2 - num4;
			if (num5 >= 0.0)
			{
				double num6 = 1.0 / num3;
				num7 = (num * num4 - num2) * num6;
				num5 *= num6;
				num8 = 0.0;
			}
			else
			{
				num7 = 0.0 - num2;
				num5 = 0.0;
				num8 = num2 * num7 + sqrMagnitude;
				if (num8 < 0.0)
				{
					num8 = 0.0;
				}
			}
		}
		else
		{
			num7 = 0.0 - num2;
			num5 = 0.0;
			num8 = num2 * num7 + sqrMagnitude;
			if (num8 < 0.0)
			{
				num8 = 0.0;
			}
		}
		p3 = p1.Center + num7 * p1.Direction;
		p4 = p2.Center + num5 * p2.Direction;
		return num8;
	}

	public static double Line2Segment2(ref Line2 p1, ref Segment2 p2)
	{
		return System.Math.Sqrt(SqrLine2Segment2(ref p1, ref p2));
	}

	public static double Line2Segment2(ref Line2 p1, ref Segment2 p2, out Vector2D p3, out Vector2D p4)
	{
		return System.Math.Sqrt(SqrLine2Segment2(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrLine2Segment2(ref Line2 p1, ref Segment2 p2)
	{
		Vector2D p3 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p3.Dot(p1.Direction);
		double sqrMagnitude = p3.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num7;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - p3.Dot(p2.Direction);
			double num5 = num * num2 - num4;
			double num6 = p2.Extent * num3;
			if (num5 >= 0.0 - num6)
			{
				if (num5 <= num6)
				{
					num7 = 0.0;
				}
				else
				{
					num5 = p2.Extent;
					double num8 = 0.0 - (num * num5 + num2);
					num7 = (0.0 - num8) * num8 + num5 * (num5 + 2.0 * num4) + sqrMagnitude;
				}
			}
			else
			{
				num5 = 0.0 - p2.Extent;
				double num8 = 0.0 - (num * num5 + num2);
				num7 = (0.0 - num8) * num8 + num5 * (num5 + 2.0 * num4) + sqrMagnitude;
			}
		}
		else
		{
			double num5 = 0.0;
			double num8 = 0.0 - num2;
			num7 = num2 * num8 + sqrMagnitude;
		}
		if (num7 < 0.0)
		{
			num7 = 0.0;
		}
		return num7;
	}

	public static double SqrLine2Segment2(ref Line2 p1, ref Segment2 p2, out Vector2D p3, out Vector2D p4)
	{
		Vector2D p5 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p5.Dot(p1.Direction);
		double sqrMagnitude = p5.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num8;
		double num5;
		double num9;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - p5.Dot(p2.Direction);
			num5 = num * num2 - num4;
			double num6 = p2.Extent * num3;
			if (num5 >= 0.0 - num6)
			{
				if (num5 <= num6)
				{
					double num7 = 1.0 / num3;
					num8 = (num * num4 - num2) * num7;
					num5 *= num7;
					num9 = 0.0;
				}
				else
				{
					num5 = p2.Extent;
					num8 = 0.0 - (num * num5 + num2);
					num9 = (0.0 - num8) * num8 + num5 * (num5 + 2.0 * num4) + sqrMagnitude;
				}
			}
			else
			{
				num5 = 0.0 - p2.Extent;
				num8 = 0.0 - (num * num5 + num2);
				num9 = (0.0 - num8) * num8 + num5 * (num5 + 2.0 * num4) + sqrMagnitude;
			}
		}
		else
		{
			num5 = 0.0;
			num8 = 0.0 - num2;
			num9 = num2 * num8 + sqrMagnitude;
		}
		p3 = p1.Center + num8 * p1.Direction;
		p4 = p2.Center + num5 * p2.Direction;
		if (num9 < 0.0)
		{
			num9 = 0.0;
		}
		return num9;
	}

	public static double Point2AAB2(ref Vector2D p1, ref AAB2 p2)
	{
		double num = 0.0;
		double x = p1.x;
		if (x < p2.Min.x)
		{
			double num2 = p2.Min.x - x;
			num += num2 * num2;
		}
		else if (x > p2.Max.x)
		{
			double num2 = x - p2.Max.x;
			num += num2 * num2;
		}
		x = p1.y;
		if (x < p2.Min.y)
		{
			double num2 = p2.Min.y - x;
			num += num2 * num2;
		}
		else if (x > p2.Max.y)
		{
			double num2 = x - p2.Max.y;
			num += num2 * num2;
		}
		return System.Math.Sqrt(num);
	}

	public static double Point2AAB2(ref Vector2D p1, ref AAB2 p2, out Vector2D p3)
	{
		double num = 0.0;
		p3 = p1;
		double x = p1.x;
		if (x < p2.Min.x)
		{
			double num2 = p2.Min.x - x;
			num += num2 * num2;
			p3.x += num2;
		}
		else if (x > p2.Max.x)
		{
			double num2 = x - p2.Max.x;
			num += num2 * num2;
			p3.x -= num2;
		}
		x = p1.y;
		if (x < p2.Min.y)
		{
			double num2 = p2.Min.y - x;
			num += num2 * num2;
			p3.y += num2;
		}
		else if (x > p2.Max.y)
		{
			double num2 = x - p2.Max.y;
			num += num2 * num2;
			p3.y -= num2;
		}
		return System.Math.Sqrt(num);
	}

	public static double SqrPoint2AAB2(ref Vector2D p1, ref AAB2 p2)
	{
		double num = 0.0;
		double x = p1.x;
		if (x < p2.Min.x)
		{
			double num2 = p2.Min.x - x;
			num += num2 * num2;
		}
		else if (x > p2.Max.x)
		{
			double num2 = x - p2.Max.x;
			num += num2 * num2;
		}
		x = p1.y;
		if (x < p2.Min.y)
		{
			double num2 = p2.Min.y - x;
			num += num2 * num2;
		}
		else if (x > p2.Max.y)
		{
			double num2 = x - p2.Max.y;
			num += num2 * num2;
		}
		return num;
	}

	public static double SqrPoint2AAB2(ref Vector2D p1, ref AAB2 p2, out Vector2D p3)
	{
		double num = 0.0;
		p3 = p1;
		double x = p1.x;
		if (x < p2.Min.x)
		{
			double num2 = p2.Min.x - x;
			num += num2 * num2;
			p3.x += num2;
		}
		else if (x > p2.Max.x)
		{
			double num2 = x - p2.Max.x;
			num += num2 * num2;
			p3.x -= num2;
		}
		x = p1.y;
		if (x < p2.Min.y)
		{
			double num2 = p2.Min.y - x;
			num += num2 * num2;
			p3.y += num2;
		}
		else if (x > p2.Max.y)
		{
			double num2 = x - p2.Max.y;
			num += num2 * num2;
			p3.y -= num2;
		}
		return num;
	}

	public static double Point2Box2(ref Vector2D p1, ref Box2 p2)
	{
		return System.Math.Sqrt(SqrPoint2Box2(ref p1, ref p2));
	}

	public static double Point2Box2(ref Vector2D p1, ref Box2 p2, out Vector2D p3)
	{
		return System.Math.Sqrt(SqrPoint2Box2(ref p1, ref p2, out p3));
	}

	public static double SqrPoint2Box2(ref Vector2D p1, ref Box2 p2)
	{
		Vector2D p3 = p1 - p2.Center;
		double num = 0.0;
		double num2 = p3.Dot(p2.Axis0);
		double x = p2.Extents.x;
		if (num2 < 0.0 - x)
		{
			double num3 = num2 + x;
			num += num3 * num3;
		}
		else if (num2 > x)
		{
			double num3 = num2 - x;
			num += num3 * num3;
		}
		double num4 = p3.Dot(p2.Axis1);
		x = p2.Extents.y;
		if (num4 < 0.0 - x)
		{
			double num3 = num4 + x;
			num += num3 * num3;
		}
		else if (num4 > x)
		{
			double num3 = num4 - x;
			num += num3 * num3;
		}
		return num;
	}

	public static double SqrPoint2Box2(ref Vector2D p1, ref Box2 p2, out Vector2D p3)
	{
		Vector2D p4 = p1 - p2.Center;
		double num = 0.0;
		double num2 = p4.Dot(p2.Axis0);
		double x = p2.Extents.x;
		if (num2 < 0.0 - x)
		{
			double num3 = num2 + x;
			num += num3 * num3;
			num2 = 0.0 - x;
		}
		else if (num2 > x)
		{
			double num3 = num2 - x;
			num += num3 * num3;
			num2 = x;
		}
		double num4 = p4.Dot(p2.Axis1);
		x = p2.Extents.y;
		if (num4 < 0.0 - x)
		{
			double num3 = num4 + x;
			num += num3 * num3;
			num4 = 0.0 - x;
		}
		else if (num4 > x)
		{
			double num3 = num4 - x;
			num += num3 * num3;
			num4 = x;
		}
		p3 = p2.Center + num2 * p2.Axis0 + num4 * p2.Axis1;
		return num;
	}

	public static double Point2Circle2(ref Vector2D p1, ref Circle2 p2)
	{
		double num = (p1 - p2.Center).magnitude - p2.Radius;
		if (!(num > 0.0))
		{
			return 0.0;
		}
		return num;
	}

	public static double Point2Circle2(ref Vector2D p1, ref Circle2 p2, out Vector2D p3)
	{
		Vector2D vector2D = p1 - p2.Center;
		double sqrMagnitude = vector2D.sqrMagnitude;
		if (sqrMagnitude > p2.Radius * p2.Radius)
		{
			double num = System.Math.Sqrt(sqrMagnitude);
			p3 = p2.Center + vector2D * (p2.Radius / num);
			return num - p2.Radius;
		}
		p3 = p1;
		return 0.0;
	}

	public static double SqrPoint2Circle2(ref Vector2D p1, ref Circle2 p2)
	{
		double num = (p1 - p2.Center).magnitude - p2.Radius;
		if (!(num > 0.0))
		{
			return 0.0;
		}
		return num * num;
	}

	public static double SqrPoint2Circle2(ref Vector2D p1, ref Circle2 p2, out Vector2D p3)
	{
		Vector2D vector2D = p1 - p2.Center;
		double sqrMagnitude = vector2D.sqrMagnitude;
		if (sqrMagnitude > p2.Radius * p2.Radius)
		{
			double num = System.Math.Sqrt(sqrMagnitude);
			p3 = p2.Center + vector2D * (p2.Radius / num);
			double num2 = num - p2.Radius;
			return num2 * num2;
		}
		p3 = p1;
		return 0.0;
	}

	public static double Point2Line2(ref Vector2D p1, ref Line2 p2)
	{
		return System.Math.Sqrt(SqrPoint2Line2(ref p1, ref p2));
	}

	public static double Point2Line2(ref Vector2D p1, ref Line2 p2, out Vector2D p3)
	{
		return System.Math.Sqrt(SqrPoint2Line2(ref p1, ref p2, out p3));
	}

	public static double SqrPoint2Line2(ref Vector2D p1, ref Line2 p2)
	{
		Vector2D p3 = p1 - p2.Center;
		double num = p2.Direction.Dot(p3);
		return (p2.Center + num * p2.Direction - p1).sqrMagnitude;
	}

	public static double SqrPoint2Line2(ref Vector2D p1, ref Line2 p2, out Vector2D p3)
	{
		Vector2D p4 = p1 - p2.Center;
		double num = p2.Direction.Dot(p4);
		p3 = p2.Center + num * p2.Direction;
		return (p3 - p1).sqrMagnitude;
	}

	public static double Point2Ray2(ref Vector2D p1, ref Ray2 p2)
	{
		return System.Math.Sqrt(SqrPoint2Ray2(ref p1, ref p2));
	}

	public static double Point2Ray2(ref Vector2D p1, ref Ray2 p2, out Vector2D p3)
	{
		return System.Math.Sqrt(SqrPoint2Ray2(ref p1, ref p2, out p3));
	}

	public static double SqrPoint2Ray2(ref Vector2D p1, ref Ray2 p2)
	{
		Vector2D p3 = p1 - p2.Center;
		double num = p2.Direction.Dot(p3);
		Vector2D vector2D = ((!(num > 0.0)) ? p2.Center : (p2.Center + num * p2.Direction));
		return (vector2D - p1).sqrMagnitude;
	}

	public static double SqrPoint2Ray2(ref Vector2D p1, ref Ray2 p2, out Vector2D p3)
	{
		Vector2D p4 = p1 - p2.Center;
		double num = p2.Direction.Dot(p4);
		if (num > 0.0)
		{
			p3 = p2.Center + num * p2.Direction;
		}
		else
		{
			p3 = p2.Center;
		}
		return (p3 - p1).sqrMagnitude;
	}

	public static double Point2Segment2(ref Vector2D p1, ref Segment2 p2)
	{
		return System.Math.Sqrt(SqrPoint2Segment2(ref p1, ref p2));
	}

	public static double Point2Segment2(ref Vector2D p1, ref Segment2 p2, out Vector2D p3)
	{
		return System.Math.Sqrt(SqrPoint2Segment2(ref p1, ref p2, out p3));
	}

	public static double SqrPoint2Segment2(ref Vector2D p1, ref Segment2 p2)
	{
		Vector2D p3 = p1 - p2.Center;
		double num = p2.Direction.Dot(p3);
		Vector2D vector2D;
		if (0.0 - p2.Extent < num)
		{
			vector2D = ((!(num < p2.Extent)) ? p2.P1 : (p2.Center + num * p2.Direction));
		}
		else
		{
			vector2D = p2.P0;
		}
		return (vector2D - p1).sqrMagnitude;
	}

	public static double SqrPoint2Segment2(ref Vector2D p1, ref Segment2 p2, out Vector2D p3)
	{
		Vector2D p4 = p1 - p2.Center;
		double num = p2.Direction.Dot(p4);
		if (0.0 - p2.Extent < num)
		{
			if (num < p2.Extent)
			{
				p3 = p2.Center + num * p2.Direction;
			}
			else
			{
				p3 = p2.P1;
			}
		}
		else
		{
			p3 = p2.P0;
		}
		return (p3 - p1).sqrMagnitude;
	}

	public static double Point2Triangle2(ref Vector2D p1, ref Triangle2 p2)
	{
		if (p2.Contains(p1))
		{
			return 0.0;
		}
		Segment2 p3 = new Segment2(ref p2.V0, ref p2.V1);
		double num = Point2Segment2(ref p1, ref p3);
		Segment2 p4 = new Segment2(ref p2.V1, ref p2.V2);
		double num2 = Point2Segment2(ref p1, ref p4);
		Segment2 p5 = new Segment2(ref p2.V2, ref p2.V0);
		double num3 = Point2Segment2(ref p1, ref p5);
		if (num < num2)
		{
			if (num < num3)
			{
				return num;
			}
			if (num2 < num3)
			{
				return num2;
			}
			return num3;
		}
		if (num2 < num3)
		{
			return num2;
		}
		if (num < num3)
		{
			return num;
		}
		return num3;
	}

	public static double Point2Triangle2(ref Vector2D p1, ref Triangle2 p2, out Vector2D p3)
	{
		if (p2.Contains(p1))
		{
			p3 = p1;
			return 0.0;
		}
		Segment2 p4 = new Segment2(ref p2.V0, ref p2.V1);
		double num = Point2Segment2(ref p1, ref p4, out var p5);
		Segment2 p6 = new Segment2(ref p2.V1, ref p2.V2);
		double num2 = Point2Segment2(ref p1, ref p6, out var p7);
		Segment2 p8 = new Segment2(ref p2.V2, ref p2.V0);
		double num3 = Point2Segment2(ref p1, ref p8, out var p9);
		if (num < num2)
		{
			if (num < num3)
			{
				p3 = p5;
				return num;
			}
			if (num2 < num3)
			{
				p3 = p7;
				return num2;
			}
			p3 = p9;
			return num3;
		}
		if (num2 < num3)
		{
			p3 = p7;
			return num2;
		}
		if (num < num3)
		{
			p3 = p5;
			return num;
		}
		p3 = p9;
		return num3;
	}

	public static double SqrPoint2Triangle2(ref Vector2D p1, ref Triangle2 p2)
	{
		if (p2.Contains(p1))
		{
			return 0.0;
		}
		Segment2 p3 = new Segment2(ref p2.V0, ref p2.V1);
		double num = SqrPoint2Segment2(ref p1, ref p3);
		Segment2 p4 = new Segment2(ref p2.V1, ref p2.V2);
		double num2 = SqrPoint2Segment2(ref p1, ref p4);
		Segment2 p5 = new Segment2(ref p2.V2, ref p2.V0);
		double num3 = SqrPoint2Segment2(ref p1, ref p5);
		if (num < num2)
		{
			if (num < num3)
			{
				return num;
			}
			if (num2 < num3)
			{
				return num2;
			}
			return num3;
		}
		if (num2 < num3)
		{
			return num2;
		}
		if (num < num3)
		{
			return num;
		}
		return num3;
	}

	public static double SqrPoint2Triangle2(ref Vector2D p1, ref Triangle2 p2, out Vector2D p3)
	{
		if (p2.Contains(p1))
		{
			p3 = p1;
			return 0.0;
		}
		Segment2 p4 = new Segment2(ref p2.V0, ref p2.V1);
		double num = SqrPoint2Segment2(ref p1, ref p4, out var p5);
		Segment2 p6 = new Segment2(ref p2.V1, ref p2.V2);
		double num2 = SqrPoint2Segment2(ref p1, ref p6, out var p7);
		Segment2 p8 = new Segment2(ref p2.V2, ref p2.V0);
		double num3 = SqrPoint2Segment2(ref p1, ref p8, out var p9);
		if (num < num2)
		{
			if (num < num3)
			{
				p3 = p5;
				return num;
			}
			if (num2 < num3)
			{
				p3 = p7;
				return num2;
			}
			p3 = p9;
			return num3;
		}
		if (num2 < num3)
		{
			p3 = p7;
			return num2;
		}
		if (num < num3)
		{
			p3 = p5;
			return num;
		}
		p3 = p9;
		return num3;
	}

	public static double Ray2Ray2(ref Ray2 p1, ref Ray2 p2)
	{
		Vector2D p3;
		Vector2D p4;
		return System.Math.Sqrt(SqrRay2Ray2(ref p1, ref p2, out p3, out p4));
	}

	public static double Ray2Ray2(ref Ray2 p1, ref Ray2 p2, out Vector2D p3, out Vector2D p4)
	{
		return System.Math.Sqrt(SqrRay2Ray2(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrRay2Ray2(ref Ray2 p1, ref Ray2 p2)
	{
		Vector2D p3;
		Vector2D p4;
		return SqrRay2Ray2(ref p1, ref p2, out p3, out p4);
	}

	public static double SqrRay2Ray2(ref Ray2 p1, ref Ray2 p2, out Vector2D p3, out Vector2D p4)
	{
		Vector2D p5 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p5.Dot(p1.Direction);
		double sqrMagnitude = p5.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num5;
		double num6;
		double num8;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - p5.Dot(p2.Direction);
			num5 = num * num4 - num2;
			num6 = num * num2 - num4;
			if (num5 >= 0.0)
			{
				if (num6 >= 0.0)
				{
					double num7 = 1.0 / num3;
					num5 *= num7;
					num6 *= num7;
					num8 = 0.0;
				}
				else
				{
					num6 = 0.0;
					if (num2 >= 0.0)
					{
						num5 = 0.0;
						num8 = sqrMagnitude;
					}
					else
					{
						num5 = 0.0 - num2;
						num8 = num2 * num5 + sqrMagnitude;
					}
				}
			}
			else if (num6 >= 0.0)
			{
				num5 = 0.0;
				if (num4 >= 0.0)
				{
					num6 = 0.0;
					num8 = sqrMagnitude;
				}
				else
				{
					num6 = 0.0 - num4;
					num8 = num4 * num6 + sqrMagnitude;
				}
			}
			else if (num2 < 0.0)
			{
				num5 = 0.0 - num2;
				num6 = 0.0;
				num8 = num2 * num5 + sqrMagnitude;
			}
			else
			{
				num5 = 0.0;
				if (num4 >= 0.0)
				{
					num6 = 0.0;
					num8 = sqrMagnitude;
				}
				else
				{
					num6 = 0.0 - num4;
					num8 = num4 * num6 + sqrMagnitude;
				}
			}
		}
		else if (num > 0.0)
		{
			num6 = 0.0;
			if (num2 >= 0.0)
			{
				num5 = 0.0;
				num8 = sqrMagnitude;
			}
			else
			{
				num5 = 0.0 - num2;
				num8 = num2 * num5 + sqrMagnitude;
			}
		}
		else if (num2 >= 0.0)
		{
			double num4 = 0.0 - p5.Dot(p2.Direction);
			num5 = 0.0;
			num6 = 0.0 - num4;
			num8 = num4 * num6 + sqrMagnitude;
		}
		else
		{
			num5 = 0.0 - num2;
			num6 = 0.0;
			num8 = num2 * num5 + sqrMagnitude;
		}
		p3 = p1.Center + num5 * p1.Direction;
		p4 = p2.Center + num6 * p2.Direction;
		if (num8 < 0.0)
		{
			num8 = 0.0;
		}
		return num8;
	}

	public static double Ray2Segment2(ref Ray2 p1, ref Segment2 p2)
	{
		Vector2D p3;
		Vector2D p4;
		return System.Math.Sqrt(SqrRay2Segment2(ref p1, ref p2, out p3, out p4));
	}

	public static double Ray2Segment2(ref Ray2 p1, ref Segment2 p2, out Vector2D p3, out Vector2D p4)
	{
		return System.Math.Sqrt(SqrRay2Segment2(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrRay2Segment2(ref Ray2 p1, ref Segment2 p2)
	{
		Vector2D p3;
		Vector2D p4;
		return SqrRay2Segment2(ref p1, ref p2, out p3, out p4);
	}

	public static double SqrRay2Segment2(ref Ray2 p1, ref Segment2 p2, out Vector2D p3, out Vector2D p4)
	{
		Vector2D p5 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p5.Dot(p1.Direction);
		double num3 = 0.0 - p5.Dot(p2.Direction);
		double sqrMagnitude = p5.sqrMagnitude;
		double num4 = System.Math.Abs(1.0 - num * num);
		double num5;
		double num6;
		double num9;
		if (num4 >= 1E-05)
		{
			num5 = num * num3 - num2;
			num6 = num * num2 - num3;
			double num7 = p2.Extent * num4;
			if (num5 >= 0.0)
			{
				if (num6 >= 0.0 - num7)
				{
					if (num6 <= num7)
					{
						double num8 = 1.0 / num4;
						num5 *= num8;
						num6 *= num8;
						num9 = 0.0;
					}
					else
					{
						num6 = p2.Extent;
						num5 = 0.0 - (num * num6 + num2);
						if (num5 > 0.0)
						{
							num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else
						{
							num5 = 0.0;
							num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
					}
				}
				else
				{
					num6 = 0.0 - p2.Extent;
					num5 = 0.0 - (num * num6 + num2);
					if (num5 > 0.0)
					{
						num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else
					{
						num5 = 0.0;
						num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
				}
			}
			else if (num6 <= 0.0 - num7)
			{
				num5 = 0.0 - ((0.0 - num) * p2.Extent + num2);
				if (num5 > 0.0)
				{
					num6 = 0.0 - p2.Extent;
					num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else
				{
					num5 = 0.0;
					num6 = 0.0 - num3;
					if (num6 < 0.0 - p2.Extent)
					{
						num6 = 0.0 - p2.Extent;
					}
					else if (num6 > p2.Extent)
					{
						num6 = p2.Extent;
					}
					num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
			}
			else if (num6 <= num7)
			{
				num5 = 0.0;
				num6 = 0.0 - num3;
				if (num6 < 0.0 - p2.Extent)
				{
					num6 = 0.0 - p2.Extent;
				}
				else if (num6 > p2.Extent)
				{
					num6 = p2.Extent;
				}
				num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
			}
			else
			{
				num5 = 0.0 - (num * p2.Extent + num2);
				if (num5 > 0.0)
				{
					num6 = p2.Extent;
					num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else
				{
					num5 = 0.0;
					num6 = 0.0 - num3;
					if (num6 < 0.0 - p2.Extent)
					{
						num6 = 0.0 - p2.Extent;
					}
					else if (num6 > p2.Extent)
					{
						num6 = p2.Extent;
					}
					num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
			}
		}
		else
		{
			num6 = ((!(num > 0.0)) ? p2.Extent : (0.0 - p2.Extent));
			num5 = 0.0 - (num * num6 + num2);
			if (num5 > 0.0)
			{
				num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
			}
			else
			{
				num5 = 0.0;
				num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
			}
		}
		p3 = p1.Center + num5 * p1.Direction;
		p4 = p2.Center + num6 * p2.Direction;
		if (num9 < 0.0)
		{
			num9 = 0.0;
		}
		return num9;
	}

	public static double Segment2Segment2(ref Segment2 p1, ref Segment2 p2)
	{
		Vector2D p3;
		Vector2D p4;
		return System.Math.Sqrt(SqrSegment2Segment2(ref p1, ref p2, out p3, out p4));
	}

	public static double Segment2Segment2(ref Segment2 p1, ref Segment2 p2, out Vector2D p3, out Vector2D p4)
	{
		return System.Math.Sqrt(SqrSegment2Segment2(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrSegment2Segment2(ref Segment2 p1, ref Segment2 p2)
	{
		Vector2D p3;
		Vector2D p4;
		return SqrSegment2Segment2(ref p1, ref p2, out p3, out p4);
	}

	public static double SqrSegment2Segment2(ref Segment2 p1, ref Segment2 p2, out Vector2D p3, out Vector2D p4)
	{
		Vector2D p5 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p5.Dot(p1.Direction);
		double num3 = 0.0 - p5.Dot(p2.Direction);
		double sqrMagnitude = p5.sqrMagnitude;
		double num4 = System.Math.Abs(1.0 - num * num);
		double num5;
		double num6;
		double num10;
		if (num4 >= 1E-05)
		{
			num5 = num * num3 - num2;
			num6 = num * num2 - num3;
			double num7 = p1.Extent * num4;
			double num8 = p2.Extent * num4;
			if (num5 >= 0.0 - num7)
			{
				if (num5 <= num7)
				{
					if (num6 >= 0.0 - num8)
					{
						if (num6 <= num8)
						{
							double num9 = 1.0 / num4;
							num5 *= num9;
							num6 *= num9;
							num10 = 0.0;
						}
						else
						{
							num6 = p2.Extent;
							double num11 = 0.0 - (num * num6 + num2);
							if (num11 < 0.0 - p1.Extent)
							{
								num5 = 0.0 - p1.Extent;
								num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
							}
							else if (num11 <= p1.Extent)
							{
								num5 = num11;
								num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
							}
							else
							{
								num5 = p1.Extent;
								num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
							}
						}
					}
					else
					{
						num6 = 0.0 - p2.Extent;
						double num11 = 0.0 - (num * num6 + num2);
						if (num11 < 0.0 - p1.Extent)
						{
							num5 = 0.0 - p1.Extent;
							num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else if (num11 <= p1.Extent)
						{
							num5 = num11;
							num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else
						{
							num5 = p1.Extent;
							num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
					}
				}
				else if (num6 >= 0.0 - num8)
				{
					if (num6 <= num8)
					{
						num5 = p1.Extent;
						double num12 = 0.0 - (num * num5 + num3);
						if (num12 < 0.0 - p2.Extent)
						{
							num6 = 0.0 - p2.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else if (num12 <= p2.Extent)
						{
							num6 = num12;
							num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else
						{
							num6 = p2.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
					}
					else
					{
						num6 = p2.Extent;
						double num11 = 0.0 - (num * num6 + num2);
						if (num11 < 0.0 - p1.Extent)
						{
							num5 = 0.0 - p1.Extent;
							num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else if (num11 <= p1.Extent)
						{
							num5 = num11;
							num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else
						{
							num5 = p1.Extent;
							double num12 = 0.0 - (num * num5 + num3);
							if (num12 < 0.0 - p2.Extent)
							{
								num6 = 0.0 - p2.Extent;
								num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
							}
							else if (num12 <= p2.Extent)
							{
								num6 = num12;
								num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
							}
							else
							{
								num6 = p2.Extent;
								num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
							}
						}
					}
				}
				else
				{
					num6 = 0.0 - p2.Extent;
					double num11 = 0.0 - (num * num6 + num2);
					if (num11 < 0.0 - p1.Extent)
					{
						num5 = 0.0 - p1.Extent;
						num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else if (num11 <= p1.Extent)
					{
						num5 = num11;
						num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else
					{
						num5 = p1.Extent;
						double num12 = 0.0 - (num * num5 + num3);
						if (num12 > p2.Extent)
						{
							num6 = p2.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else if (num12 >= 0.0 - p2.Extent)
						{
							num6 = num12;
							num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else
						{
							num6 = 0.0 - p2.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
					}
				}
			}
			else if (num6 >= 0.0 - num8)
			{
				if (num6 <= num8)
				{
					num5 = 0.0 - p1.Extent;
					double num12 = 0.0 - (num * num5 + num3);
					if (num12 < 0.0 - p2.Extent)
					{
						num6 = 0.0 - p2.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else if (num12 <= p2.Extent)
					{
						num6 = num12;
						num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else
					{
						num6 = p2.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
				}
				else
				{
					num6 = p2.Extent;
					double num11 = 0.0 - (num * num6 + num2);
					if (num11 > p1.Extent)
					{
						num5 = p1.Extent;
						num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else if (num11 >= 0.0 - p1.Extent)
					{
						num5 = num11;
						num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else
					{
						num5 = 0.0 - p1.Extent;
						double num12 = 0.0 - (num * num5 + num3);
						if (num12 < 0.0 - p2.Extent)
						{
							num6 = 0.0 - p2.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else if (num12 <= p2.Extent)
						{
							num6 = num12;
							num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else
						{
							num6 = p2.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
					}
				}
			}
			else
			{
				num6 = 0.0 - p2.Extent;
				double num11 = 0.0 - (num * num6 + num2);
				if (num11 > p1.Extent)
				{
					num5 = p1.Extent;
					num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else if (num11 >= 0.0 - p1.Extent)
				{
					num5 = num11;
					num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else
				{
					num5 = 0.0 - p1.Extent;
					double num12 = 0.0 - (num * num5 + num3);
					if (num12 < 0.0 - p2.Extent)
					{
						num6 = 0.0 - p2.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else if (num12 <= p2.Extent)
					{
						num6 = num12;
						num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else
					{
						num6 = p2.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
				}
			}
		}
		else
		{
			double num13 = p1.Extent + p2.Extent;
			double num14 = ((num > 0.0) ? (-1.0) : 1.0);
			double num15 = 0.5 * (num2 - num14 * num3);
			double num16 = 0.0 - num15;
			if (num16 < 0.0 - num13)
			{
				num16 = 0.0 - num13;
			}
			else if (num16 > num13)
			{
				num16 = num13;
			}
			num6 = (0.0 - num14) * num16 * p2.Extent / num13;
			num5 = num16 + num14 * num6;
			num10 = num16 * (num16 + 2.0 * num15) + sqrMagnitude;
		}
		p3 = p1.Center + num5 * p1.Direction;
		p4 = p2.Center + num6 * p2.Direction;
		if (num10 < 0.0)
		{
			num10 = 0.0;
		}
		return num10;
	}

	private static void Face(ref Box3 p1, ref double p2, int p3, int p4, int p5, ref Vector3D p6, ref Vector3D p7, ref Vector3D p8, ref double p9)
	{
		Vector3D vector3D = new Vector3D
		{
			[p4] = p6[p4] + p1.Extents[p4],
			[p5] = p6[p5] + p1.Extents[p5]
		};
		double num3;
		double num2;
		if (p7[p3] * vector3D[p4] >= p7[p4] * p8[p3])
		{
			if (p7[p3] * vector3D[p5] >= p7[p5] * p8[p3])
			{
				p6[p3] = p1.Extents[p3];
				double num = 1.0 / p7[p3];
				p6[p4] -= p7[p4] * p8[p3] * num;
				p6[p5] -= p7[p5] * p8[p3] * num;
				p2 = (0.0 - p8[p3]) * num;
				return;
			}
			num2 = p7[p3] * p7[p3] + p7[p5] * p7[p5];
			num3 = num2 * vector3D[p4] - p7[p4] * (p7[p3] * p8[p3] + p7[p5] * vector3D[p5]);
			if (num3 <= 2.0 * num2 * p1.Extents[p4])
			{
				double num4 = num3 / num2;
				num2 += p7[p4] * p7[p4];
				num3 = vector3D[p4] - num4;
				double num5 = p7[p3] * p8[p3] + p7[p4] * num3 + p7[p5] * vector3D[p5];
				double num6 = (0.0 - num5) / num2;
				p9 += p8[p3] * p8[p3] + num3 * num3 + vector3D[p5] * vector3D[p5] + num5 * num6;
				p2 = num6;
				p6[p3] = p1.Extents[p3];
				p6[p4] = num4 - p1.Extents[p4];
				p6[p5] = 0.0 - p1.Extents[p5];
			}
			else
			{
				num2 += p7[p4] * p7[p4];
				double num5 = p7[p3] * p8[p3] + p7[p4] * p8[p4] + p7[p5] * vector3D[p5];
				double num6 = (0.0 - num5) / num2;
				p9 += p8[p3] * p8[p3] + p8[p4] * p8[p4] + vector3D[p5] * vector3D[p5] + num5 * num6;
				p2 = num6;
				p6[p3] = p1.Extents[p3];
				p6[p4] = p1.Extents[p4];
				p6[p5] = 0.0 - p1.Extents[p5];
			}
			return;
		}
		if (p7[p3] * vector3D[p5] >= p7[p5] * p8[p3])
		{
			num2 = p7[p3] * p7[p3] + p7[p4] * p7[p4];
			num3 = num2 * vector3D[p5] - p7[p5] * (p7[p3] * p8[p3] + p7[p4] * vector3D[p4]);
			if (num3 <= 2.0 * num2 * p1.Extents[p5])
			{
				double num4 = num3 / num2;
				num2 += p7[p5] * p7[p5];
				num3 = vector3D[p5] - num4;
				double num5 = p7[p3] * p8[p3] + p7[p4] * vector3D[p4] + p7[p5] * num3;
				double num6 = (0.0 - num5) / num2;
				p9 += p8[p3] * p8[p3] + vector3D[p4] * vector3D[p4] + num3 * num3 + num5 * num6;
				p2 = num6;
				p6[p3] = p1.Extents[p3];
				p6[p4] = 0.0 - p1.Extents[p4];
				p6[p5] = num4 - p1.Extents[p5];
			}
			else
			{
				num2 += p7[p5] * p7[p5];
				double num5 = p7[p3] * p8[p3] + p7[p4] * vector3D[p4] + p7[p5] * p8[p5];
				double num6 = (0.0 - num5) / num2;
				p9 += p8[p3] * p8[p3] + vector3D[p4] * vector3D[p4] + p8[p5] * p8[p5] + num5 * num6;
				p2 = num6;
				p6[p3] = p1.Extents[p3];
				p6[p4] = 0.0 - p1.Extents[p4];
				p6[p5] = p1.Extents[p5];
			}
			return;
		}
		num2 = p7[p3] * p7[p3] + p7[p5] * p7[p5];
		num3 = num2 * vector3D[p4] - p7[p4] * (p7[p3] * p8[p3] + p7[p5] * vector3D[p5]);
		if (num3 >= 0.0)
		{
			if (num3 <= 2.0 * num2 * p1.Extents[p4])
			{
				double num4 = num3 / num2;
				num2 += p7[p4] * p7[p4];
				num3 = vector3D[p4] - num4;
				double num5 = p7[p3] * p8[p3] + p7[p4] * num3 + p7[p5] * vector3D[p5];
				double num6 = (0.0 - num5) / num2;
				p9 += p8[p3] * p8[p3] + num3 * num3 + vector3D[p5] * vector3D[p5] + num5 * num6;
				p2 = num6;
				p6[p3] = p1.Extents[p3];
				p6[p4] = num4 - p1.Extents[p4];
				p6[p5] = 0.0 - p1.Extents[p5];
			}
			else
			{
				num2 += p7[p4] * p7[p4];
				double num5 = p7[p3] * p8[p3] + p7[p4] * p8[p4] + p7[p5] * vector3D[p5];
				double num6 = (0.0 - num5) / num2;
				p9 += p8[p3] * p8[p3] + p8[p4] * p8[p4] + vector3D[p5] * vector3D[p5] + num5 * num6;
				p2 = num6;
				p6[p3] = p1.Extents[p3];
				p6[p4] = p1.Extents[p4];
				p6[p5] = 0.0 - p1.Extents[p5];
			}
			return;
		}
		num2 = p7[p3] * p7[p3] + p7[p4] * p7[p4];
		num3 = num2 * vector3D[p5] - p7[p5] * (p7[p3] * p8[p3] + p7[p4] * vector3D[p4]);
		if (num3 >= 0.0)
		{
			if (num3 <= 2.0 * num2 * p1.Extents[p5])
			{
				double num4 = num3 / num2;
				num2 += p7[p5] * p7[p5];
				num3 = vector3D[p5] - num4;
				double num5 = p7[p3] * p8[p3] + p7[p4] * vector3D[p4] + p7[p5] * num3;
				double num6 = (0.0 - num5) / num2;
				p9 += p8[p3] * p8[p3] + vector3D[p4] * vector3D[p4] + num3 * num3 + num5 * num6;
				p2 = num6;
				p6[p3] = p1.Extents[p3];
				p6[p4] = 0.0 - p1.Extents[p4];
				p6[p5] = num4 - p1.Extents[p5];
			}
			else
			{
				num2 += p7[p5] * p7[p5];
				double num5 = p7[p3] * p8[p3] + p7[p4] * vector3D[p4] + p7[p5] * p8[p5];
				double num6 = (0.0 - num5) / num2;
				p9 += p8[p3] * p8[p3] + vector3D[p4] * vector3D[p4] + p8[p5] * p8[p5] + num5 * num6;
				p2 = num6;
				p6[p3] = p1.Extents[p3];
				p6[p4] = 0.0 - p1.Extents[p4];
				p6[p5] = p1.Extents[p5];
			}
		}
		else
		{
			num2 += p7[p5] * p7[p5];
			double num5 = p7[p3] * p8[p3] + p7[p4] * vector3D[p4] + p7[p5] * vector3D[p5];
			double num6 = (0.0 - num5) / num2;
			p9 += p8[p3] * p8[p3] + vector3D[p4] * vector3D[p4] + vector3D[p5] * vector3D[p5] + num5 * num6;
			p2 = num6;
			p6[p3] = p1.Extents[p3];
			p6[p4] = 0.0 - p1.Extents[p4];
			p6[p5] = 0.0 - p1.Extents[p5];
		}
	}

	private static void CaseNoZeros(ref Box3 p1, ref double p2, ref Vector3D p3, ref Vector3D p4, ref double p5)
	{
		Vector3D p6 = new Vector3D(p3.x - p1.Extents[0], p3.y - p1.Extents[1], p3.z - p1.Extents[2]);
		double num = p4.x * p6.y;
		if (p4.y * p6.x >= num)
		{
			double num2 = p4.z * p6.x;
			double num3 = p4.x * p6.z;
			if (num2 >= num3)
			{
				Face(ref p1, ref p2, 0, 1, 2, ref p3, ref p4, ref p6, ref p5);
			}
			else
			{
				Face(ref p1, ref p2, 2, 0, 1, ref p3, ref p4, ref p6, ref p5);
			}
		}
		else
		{
			double num4 = p4.z * p6.y;
			double num5 = p4.y * p6.z;
			if (num4 >= num5)
			{
				Face(ref p1, ref p2, 1, 2, 0, ref p3, ref p4, ref p6, ref p5);
			}
			else
			{
				Face(ref p1, ref p2, 2, 0, 1, ref p3, ref p4, ref p6, ref p5);
			}
		}
	}

	private static void Case0(ref Box3 p1, ref double p2, int p3, int p4, int p5, ref Vector3D p6, ref Vector3D p7, ref double p8)
	{
		double num = p6[p3] - p1.Extents[p3];
		double num2 = p6[p4] - p1.Extents[p4];
		double num3 = p7[p4] * num;
		double num4 = p7[p3] * num2;
		if (num3 >= num4)
		{
			p6[p3] = p1.Extents[p3];
			double num5 = p6[p4] + p1.Extents[p4];
			double num6 = num3 - p7[p3] * num5;
			if (num6 >= 0.0)
			{
				double num7 = 1.0 / (p7[p3] * p7[p3] + p7[p4] * p7[p4]);
				p8 += num6 * num6 * num7;
				p6[p4] = 0.0 - p1.Extents[p4];
				p2 = (0.0 - (p7[p3] * num + p7[p4] * num5)) * num7;
			}
			else
			{
				double num8 = 1.0 / p7[p3];
				p6[p4] -= num3 * num8;
				p2 = (0.0 - num) * num8;
			}
		}
		else
		{
			p6[p4] = p1.Extents[p4];
			double num9 = p6[p3] + p1.Extents[p3];
			double num6 = num4 - p7[p4] * num9;
			if (num6 >= 0.0)
			{
				double num7 = 1.0 / (p7[p3] * p7[p3] + p7[p4] * p7[p4]);
				p8 += num6 * num6 * num7;
				p6[p3] = 0.0 - p1.Extents[p3];
				p2 = (0.0 - (p7[p3] * num9 + p7[p4] * num2)) * num7;
			}
			else
			{
				double num8 = 1.0 / p7[p4];
				p6[p3] -= num4 * num8;
				p2 = (0.0 - num2) * num8;
			}
		}
		if (p6[p5] < 0.0 - p1.Extents[p5])
		{
			double num6 = p6[p5] + p1.Extents[p5];
			p8 += num6 * num6;
			p6[p5] = 0.0 - p1.Extents[p5];
		}
		else if (p6[p5] > p1.Extents[p5])
		{
			double num6 = p6[p5] - p1.Extents[p5];
			p8 += num6 * num6;
			p6[p5] = p1.Extents[p5];
		}
	}

	private static void Case00(ref Box3 p1, ref double p2, int p3, int p4, int p5, ref Vector3D p6, ref Vector3D p7, ref double p8)
	{
		p2 = (p1.Extents[p3] - p6[p3]) / p7[p3];
		p6[p3] = p1.Extents[p3];
		if (p6[p4] < 0.0 - p1.Extents[p4])
		{
			double num = p6[p4] + p1.Extents[p4];
			p8 += num * num;
			p6[p4] = 0.0 - p1.Extents[p4];
		}
		else if (p6[p4] > p1.Extents[p4])
		{
			double num = p6[p4] - p1.Extents[p4];
			p8 += num * num;
			p6[p4] = p1.Extents[p4];
		}
		if (p6[p5] < 0.0 - p1.Extents[p5])
		{
			double num = p6[p5] + p1.Extents[p5];
			p8 += num * num;
			p6[p5] = 0.0 - p1.Extents[p5];
		}
		else if (p6[p5] > p1.Extents[p5])
		{
			double num = p6[p5] - p1.Extents[p5];
			p8 += num * num;
			p6[p5] = p1.Extents[p5];
		}
	}

	private static void Case000(ref Box3 p1, ref double p2, ref Vector3D p3, ref double p4)
	{
		if (p3.x < 0.0 - p1.Extents[0])
		{
			double num = p3.x + p1.Extents[0];
			p4 += num * num;
			p3.x = 0.0 - p1.Extents[0];
		}
		else if (p3.x > p1.Extents[0])
		{
			double num = p3.x - p1.Extents[0];
			p4 += num * num;
			p3.x = p1.Extents[0];
		}
		if (p3.y < 0.0 - p1.Extents[1])
		{
			double num = p3.y + p1.Extents[1];
			p4 += num * num;
			p3.y = 0.0 - p1.Extents[1];
		}
		else if (p3.y > p1.Extents[1])
		{
			double num = p3.y - p1.Extents[1];
			p4 += num * num;
			p3.y = p1.Extents[1];
		}
		if (p3.z < 0.0 - p1.Extents[2])
		{
			double num = p3.z + p1.Extents[2];
			p4 += num * num;
			p3.z = 0.0 - p1.Extents[2];
		}
		else if (p3.z > p1.Extents[2])
		{
			double num = p3.z - p1.Extents[2];
			p4 += num * num;
			p3.z = p1.Extents[2];
		}
	}

	public static double Line3Box3(ref Line3 p1, ref Box3 p2, out Line3Box3Dist p3)
	{
		return System.Math.Sqrt(SqrLine3Box3(ref p1, ref p2, out p3));
	}

	public static double Line3Box3(ref Line3 p1, ref Box3 p2)
	{
		Line3Box3Dist p3;
		return System.Math.Sqrt(SqrLine3Box3(ref p1, ref p2, out p3));
	}

	public static double SqrLine3Box3(ref Line3 p1, ref Box3 p2, out Line3Box3Dist p3)
	{
		Vector3D p4 = p1.Center - p2.Center;
		Vector3D p5 = new Vector3D(p4.Dot(p2.Axis0), p4.Dot(p2.Axis1), p4.Dot(p2.Axis2));
		Vector3D p6 = new Vector3D(p1.Direction.Dot(p2.Axis0), p1.Direction.Dot(p2.Axis1), p1.Direction.Dot(p2.Axis2));
		bool flag;
		if (p6.x < 0.0)
		{
			p5.x = 0.0 - p5.x;
			p6.x = 0.0 - p6.x;
			flag = true;
		}
		else
		{
			flag = false;
		}
		bool flag2;
		if (p6.y < 0.0)
		{
			p5.y = 0.0 - p5.y;
			p6.y = 0.0 - p6.y;
			flag2 = true;
		}
		else
		{
			flag2 = false;
		}
		bool flag3;
		if (p6.z < 0.0)
		{
			p5.z = 0.0 - p5.z;
			p6.z = 0.0 - p6.z;
			flag3 = true;
		}
		else
		{
			flag3 = false;
		}
		double p7 = 0.0;
		double p8 = 0.0;
		if (p6.x > 0.0)
		{
			if (p6.y > 0.0)
			{
				if (p6.z > 0.0)
				{
					CaseNoZeros(ref p2, ref p8, ref p5, ref p6, ref p7);
				}
				else
				{
					Case0(ref p2, ref p8, 0, 1, 2, ref p5, ref p6, ref p7);
				}
			}
			else if (p6.z > 0.0)
			{
				Case0(ref p2, ref p8, 0, 2, 1, ref p5, ref p6, ref p7);
			}
			else
			{
				Case00(ref p2, ref p8, 0, 1, 2, ref p5, ref p6, ref p7);
			}
		}
		else if (p6.y > 0.0)
		{
			if (p6.z > 0.0)
			{
				Case0(ref p2, ref p8, 1, 2, 0, ref p5, ref p6, ref p7);
			}
			else
			{
				Case00(ref p2, ref p8, 1, 0, 2, ref p5, ref p6, ref p7);
			}
		}
		else if (p6.z > 0.0)
		{
			Case00(ref p2, ref p8, 2, 0, 1, ref p5, ref p6, ref p7);
		}
		else
		{
			Case000(ref p2, ref p8, ref p5, ref p7);
		}
		Vector3D closestPoint = p1.Center + p8 * p1.Direction;
		Vector3D center = p2.Center;
		if (flag)
		{
			p5.x = 0.0 - p5.x;
		}
		center += p5.x * p2.Axis0;
		if (flag2)
		{
			p5.y = 0.0 - p5.y;
		}
		center += p5.y * p2.Axis1;
		if (flag3)
		{
			p5.z = 0.0 - p5.z;
		}
		center += p5.z * p2.Axis2;
		p3.ClosestPoint0 = closestPoint;
		p3.ClosestPoint1 = center;
		p3.LineParameter = p8;
		return p7;
	}

	public static double SqrLine3Box3(ref Line3 p1, ref Box3 p2)
	{
		Line3Box3Dist p3;
		return SqrLine3Box3(ref p1, ref p2, out p3);
	}

	public static double Line3Line3(ref Line3 p1, ref Line3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return System.Math.Sqrt(SqrLine3Line3(ref p1, ref p2, out p3, out p4));
	}

	public static double Line3Line3(ref Line3 p1, ref Line3 p2, out Vector3D p3, out Vector3D p4)
	{
		return System.Math.Sqrt(SqrLine3Line3(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrLine3Line3(ref Line3 p1, ref Line3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return SqrLine3Line3(ref p1, ref p2, out p3, out p4);
	}

	public static double SqrLine3Line3(ref Line3 p1, ref Line3 p2, out Vector3D p3, out Vector3D p4)
	{
		Vector3D p5 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p5.Dot(p1.Direction);
		double sqrMagnitude = p5.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num6;
		double num7;
		double num8;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - p5.Dot(p2.Direction);
			double num5 = 1.0 / num3;
			num6 = (num * num4 - num2) * num5;
			num7 = (num * num2 - num4) * num5;
			num8 = num6 * (num6 + num * num7 + 2.0 * num2) + num7 * (num * num6 + num7 + 2.0 * num4) + sqrMagnitude;
		}
		else
		{
			num6 = 0.0 - num2;
			num7 = 0.0;
			num8 = num2 * num6 + sqrMagnitude;
		}
		p3 = p1.Center + num6 * p1.Direction;
		p4 = p2.Center + num7 * p2.Direction;
		if (num8 < 0.0)
		{
			num8 = 0.0;
		}
		return num8;
	}

	public static double Line3Ray3(ref Line3 p1, ref Ray3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return System.Math.Sqrt(SqrLine3Ray3(ref p1, ref p2, out p3, out p4));
	}

	public static double Line3Ray3(ref Line3 p1, ref Ray3 p2, out Vector3D p3, out Vector3D p4)
	{
		return System.Math.Sqrt(SqrLine3Ray3(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrLine3Ray3(ref Line3 p1, ref Ray3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return SqrLine3Ray3(ref p1, ref p2, out p3, out p4);
	}

	public static double SqrLine3Ray3(ref Line3 p1, ref Ray3 p2, out Vector3D p3, out Vector3D p4)
	{
		Vector3D p5 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p5.Dot(p1.Direction);
		double sqrMagnitude = p5.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num7;
		double num5;
		double num8;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - p5.Dot(p2.Direction);
			num5 = num * num2 - num4;
			if (num5 >= 0.0)
			{
				double num6 = 1.0 / num3;
				num7 = (num * num4 - num2) * num6;
				num5 *= num6;
				num8 = num7 * (num7 + num * num5 + 2.0 * num2) + num5 * (num * num7 + num5 + 2.0 * num4) + sqrMagnitude;
			}
			else
			{
				num7 = 0.0 - num2;
				num5 = 0.0;
				num8 = num2 * num7 + sqrMagnitude;
			}
		}
		else
		{
			num7 = 0.0 - num2;
			num5 = 0.0;
			num8 = num2 * num7 + sqrMagnitude;
		}
		p3 = p1.Center + num7 * p1.Direction;
		p4 = p2.Center + num5 * p2.Direction;
		if (num8 < 0.0)
		{
			num8 = 0.0;
		}
		return num8;
	}

	public static double Line3Segment3(ref Line3 p1, ref Segment3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return System.Math.Sqrt(SqrLine3Segment3(ref p1, ref p2, out p3, out p4));
	}

	public static double Line3Segment3(ref Line3 p1, ref Segment3 p2, out Vector3D p3, out Vector3D p4)
	{
		return System.Math.Sqrt(SqrLine3Segment3(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrLine3Segment3(ref Line3 p1, ref Segment3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return SqrLine3Segment3(ref p1, ref p2, out p3, out p4);
	}

	public static double SqrLine3Segment3(ref Line3 p1, ref Segment3 p2, out Vector3D p3, out Vector3D p4)
	{
		Vector3D p5 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p5.Dot(p1.Direction);
		double sqrMagnitude = p5.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num8;
		double num5;
		double num9;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - p5.Dot(p2.Direction);
			num5 = num * num2 - num4;
			double num6 = p2.Extent * num3;
			if (num5 >= 0.0 - num6)
			{
				if (num5 <= num6)
				{
					double num7 = 1.0 / num3;
					num8 = (num * num4 - num2) * num7;
					num5 *= num7;
					num9 = num8 * (num8 + num * num5 + 2.0 * num2) + num5 * (num * num8 + num5 + 2.0 * num4) + sqrMagnitude;
				}
				else
				{
					num5 = p2.Extent;
					num8 = 0.0 - (num * num5 + num2);
					num9 = (0.0 - num8) * num8 + num5 * (num5 + 2.0 * num4) + sqrMagnitude;
				}
			}
			else
			{
				num5 = 0.0 - p2.Extent;
				num8 = 0.0 - (num * num5 + num2);
				num9 = (0.0 - num8) * num8 + num5 * (num5 + 2.0 * num4) + sqrMagnitude;
			}
		}
		else
		{
			num5 = 0.0;
			num8 = 0.0 - num2;
			num9 = num2 * num8 + sqrMagnitude;
		}
		p3 = p1.Center + num8 * p1.Direction;
		p4 = p2.Center + num5 * p2.Direction;
		if (num9 < 0.0)
		{
			num9 = 0.0;
		}
		return num9;
	}

	public static double Point3AAB3(ref Vector3D p1, ref AAB3 p2)
	{
		double num = 0.0;
		double x = p1.x;
		if (x < p2.Min.x)
		{
			double num2 = p2.Min.x - x;
			num += num2 * num2;
		}
		else if (x > p2.Max.x)
		{
			double num2 = x - p2.Max.x;
			num += num2 * num2;
		}
		x = p1.y;
		if (x < p2.Min.y)
		{
			double num2 = p2.Min.y - x;
			num += num2 * num2;
		}
		else if (x > p2.Max.y)
		{
			double num2 = x - p2.Max.y;
			num += num2 * num2;
		}
		x = p1.z;
		if (x < p2.Min.z)
		{
			double num2 = p2.Min.z - x;
			num += num2 * num2;
		}
		else if (x > p2.Max.z)
		{
			double num2 = x - p2.Max.z;
			num += num2 * num2;
		}
		return System.Math.Sqrt(num);
	}

	public static double Point3AAB3(ref Vector3D p1, ref AAB3 p2, out Vector3D p3)
	{
		double num = 0.0;
		p3 = p1;
		double x = p1.x;
		if (x < p2.Min.x)
		{
			double num2 = p2.Min.x - x;
			num += num2 * num2;
			p3.x += num2;
		}
		else if (x > p2.Max.x)
		{
			double num2 = x - p2.Max.x;
			num += num2 * num2;
			p3.x -= num2;
		}
		x = p1.y;
		if (x < p2.Min.y)
		{
			double num2 = p2.Min.y - x;
			num += num2 * num2;
			p3.y += num2;
		}
		else if (x > p2.Max.y)
		{
			double num2 = x - p2.Max.y;
			num += num2 * num2;
			p3.y -= num2;
		}
		x = p1.z;
		if (x < p2.Min.z)
		{
			double num2 = p2.Min.z - x;
			num += num2 * num2;
			p3.z += num2;
		}
		else if (x > p2.Max.z)
		{
			double num2 = x - p2.Max.z;
			num += num2 * num2;
			p3.z -= num2;
		}
		return System.Math.Sqrt(num);
	}

	public static double SqrPoint3AAB3(ref Vector3D p1, ref AAB3 p2)
	{
		double num = 0.0;
		double x = p1.x;
		if (x < p2.Min.x)
		{
			double num2 = p2.Min.x - x;
			num += num2 * num2;
		}
		else if (x > p2.Max.x)
		{
			double num2 = x - p2.Max.x;
			num += num2 * num2;
		}
		x = p1.y;
		if (x < p2.Min.y)
		{
			double num2 = p2.Min.y - x;
			num += num2 * num2;
		}
		else if (x > p2.Max.y)
		{
			double num2 = x - p2.Max.y;
			num += num2 * num2;
		}
		x = p1.z;
		if (x < p2.Min.z)
		{
			double num2 = p2.Min.z - x;
			num += num2 * num2;
		}
		else if (x > p2.Max.z)
		{
			double num2 = x - p2.Max.z;
			num += num2 * num2;
		}
		return num;
	}

	public static double SqrPoint3AAB3(ref Vector3D p1, ref AAB3 p2, out Vector3D p3)
	{
		double num = 0.0;
		p3 = p1;
		double x = p1.x;
		if (x < p2.Min.x)
		{
			double num2 = p2.Min.x - x;
			num += num2 * num2;
			p3.x += num2;
		}
		else if (x > p2.Max.x)
		{
			double num2 = x - p2.Max.x;
			num += num2 * num2;
			p3.x -= num2;
		}
		x = p1.y;
		if (x < p2.Min.y)
		{
			double num2 = p2.Min.y - x;
			num += num2 * num2;
			p3.y += num2;
		}
		else if (x > p2.Max.y)
		{
			double num2 = x - p2.Max.y;
			num += num2 * num2;
			p3.y -= num2;
		}
		x = p1.z;
		if (x < p2.Min.z)
		{
			double num2 = p2.Min.z - x;
			num += num2 * num2;
			p3.z += num2;
		}
		else if (x > p2.Max.z)
		{
			double num2 = x - p2.Max.z;
			num += num2 * num2;
			p3.z -= num2;
		}
		return num;
	}

	public static double Point3Box3(ref Vector3D p1, ref Box3 p2)
	{
		return System.Math.Sqrt(SqrPoint3Box3(ref p1, ref p2));
	}

	public static double Point3Box3(ref Vector3D p1, ref Box3 p2, out Vector3D p3)
	{
		return System.Math.Sqrt(SqrPoint3Box3(ref p1, ref p2, out p3));
	}

	public static double SqrPoint3Box3(ref Vector3D p1, ref Box3 p2)
	{
		Vector3D p3 = p1 - p2.Center;
		double num = 0.0;
		double num2 = p3.Dot(p2.Axis0);
		double x = p2.Extents.x;
		if (num2 < 0.0 - x)
		{
			double num3 = num2 + x;
			num += num3 * num3;
		}
		else if (num2 > x)
		{
			double num3 = num2 - x;
			num += num3 * num3;
		}
		double num4 = p3.Dot(p2.Axis1);
		x = p2.Extents.y;
		if (num4 < 0.0 - x)
		{
			double num3 = num4 + x;
			num += num3 * num3;
		}
		else if (num4 > x)
		{
			double num3 = num4 - x;
			num += num3 * num3;
		}
		double num5 = p3.Dot(p2.Axis2);
		x = p2.Extents.z;
		if (num5 < 0.0 - x)
		{
			double num3 = num5 + x;
			num += num3 * num3;
		}
		else if (num5 > x)
		{
			double num3 = num5 - x;
			num += num3 * num3;
		}
		return num;
	}

	public static double SqrPoint3Box3(ref Vector3D p1, ref Box3 p2, out Vector3D p3)
	{
		Vector3D p4 = p1 - p2.Center;
		double num = 0.0;
		double num2 = p4.Dot(p2.Axis0);
		double x = p2.Extents.x;
		if (num2 < 0.0 - x)
		{
			double num3 = num2 + x;
			num += num3 * num3;
			num2 = 0.0 - x;
		}
		else if (num2 > x)
		{
			double num3 = num2 - x;
			num += num3 * num3;
			num2 = x;
		}
		double num4 = p4.Dot(p2.Axis1);
		x = p2.Extents.y;
		if (num4 < 0.0 - x)
		{
			double num3 = num4 + x;
			num += num3 * num3;
			num4 = 0.0 - x;
		}
		else if (num4 > x)
		{
			double num3 = num4 - x;
			num += num3 * num3;
			num4 = x;
		}
		double num5 = p4.Dot(p2.Axis2);
		x = p2.Extents.z;
		if (num5 < 0.0 - x)
		{
			double num3 = num5 + x;
			num += num3 * num3;
			num5 = 0.0 - x;
		}
		else if (num5 > x)
		{
			double num3 = num5 - x;
			num += num3 * num3;
			num5 = x;
		}
		p3 = p2.Center + num2 * p2.Axis0 + num4 * p2.Axis1 + num5 * p2.Axis2;
		return num;
	}

	public static double Point3Circle3(ref Vector3D p1, ref Circle3 p2, bool p3 = true)
	{
		Vector3D p4;
		return System.Math.Sqrt(SqrPoint3Circle3(ref p1, ref p2, out p4, p3));
	}

	public static double Point3Circle3(ref Vector3D p1, ref Circle3 p2, out Vector3D p3, bool p4 = true)
	{
		return System.Math.Sqrt(SqrPoint3Circle3(ref p1, ref p2, out p3, p4));
	}

	public static double SqrPoint3Circle3(ref Vector3D p1, ref Circle3 p2, bool p3 = true)
	{
		Vector3D p4;
		return SqrPoint3Circle3(ref p1, ref p2, out p4, p3);
	}

	public static double SqrPoint3Circle3(ref Vector3D p1, ref Circle3 p2, out Vector3D p3, bool p4 = true)
	{
		if (p4)
		{
			Vector3D vector3D = p1 - p2.Center;
			double num = vector3D.Dot(p2.Normal);
			Vector3D vector3D2 = vector3D - num * p2.Normal;
			double sqrMagnitude = vector3D2.sqrMagnitude;
			if (sqrMagnitude > p2.Radius)
			{
				p3 = p2.Center + p2.Radius / System.Math.Sqrt(sqrMagnitude) * vector3D2;
				return (p1 - p3).sqrMagnitude;
			}
			p3 = p2.Center + vector3D2;
			return num * num;
		}
		Vector3D vector3D3 = p1 - p2.Center;
		double num2 = vector3D3.Dot(p2.Normal);
		Vector3D vector3D4 = vector3D3 - num2 * p2.Normal;
		double sqrMagnitude2 = vector3D4.sqrMagnitude;
		if (sqrMagnitude2 >= 1E-05)
		{
			p3 = p2.Center + p2.Radius / System.Math.Sqrt(sqrMagnitude2) * vector3D4;
			return (p1 - p3).sqrMagnitude;
		}
		p3 = p2.Eval(0.0);
		return p2.Radius * p2.Radius + num2 * num2;
	}

	public static double Point3Line3(ref Vector3D p1, ref Line3 p2)
	{
		return System.Math.Sqrt(SqrPoint3Line3(ref p1, ref p2));
	}

	public static double Point3Line3(ref Vector3D p1, ref Line3 p2, out Vector3D p3)
	{
		return System.Math.Sqrt(SqrPoint3Line3(ref p1, ref p2, out p3));
	}

	public static double SqrPoint3Line3(ref Vector3D p1, ref Line3 p2)
	{
		Vector3D p3 = p1 - p2.Center;
		double num = p2.Direction.Dot(p3);
		return (p2.Center + num * p2.Direction - p1).sqrMagnitude;
	}

	public static double SqrPoint3Line3(ref Vector3D p1, ref Line3 p2, out Vector3D p3)
	{
		Vector3D p4 = p1 - p2.Center;
		double num = p2.Direction.Dot(p4);
		p3 = p2.Center + num * p2.Direction;
		return (p3 - p1).sqrMagnitude;
	}

	public static double Point3Plane3(ref Vector3D p1, ref Plane3 p2)
	{
		return System.Math.Abs(p2.Normal.Dot(p1) - p2.Constant);
	}

	public static double Point3Plane3(ref Vector3D p1, ref Plane3 p2, out Vector3D p3)
	{
		double num = p2.Normal.Dot(p1) - p2.Constant;
		p3 = p1 - num * p2.Normal;
		return System.Math.Abs(num);
	}

	public static double SqrPoint3Plane3(ref Vector3D p1, ref Plane3 p2)
	{
		double num = p2.Normal.Dot(p1) - p2.Constant;
		return num * num;
	}

	public static double SqrPoint3Plane3(ref Vector3D p1, ref Plane3 p2, out Vector3D p3)
	{
		double num = p2.Normal.Dot(p1) - p2.Constant;
		p3 = p1 - num * p2.Normal;
		return num * num;
	}

	public static double Point3Ray3(ref Vector3D p1, ref Ray3 p2)
	{
		return System.Math.Sqrt(SqrPoint3Ray3(ref p1, ref p2));
	}

	public static double Point3Ray3(ref Vector3D p1, ref Ray3 p2, out Vector3D p3)
	{
		return System.Math.Sqrt(SqrPoint3Ray3(ref p1, ref p2, out p3));
	}

	public static double SqrPoint3Ray3(ref Vector3D p1, ref Ray3 p2)
	{
		Vector3D p3 = p1 - p2.Center;
		double num = p2.Direction.Dot(p3);
		Vector3D vector3D = ((!(num > 0.0)) ? p2.Center : (p2.Center + num * p2.Direction));
		return (vector3D - p1).sqrMagnitude;
	}

	public static double SqrPoint3Ray3(ref Vector3D p1, ref Ray3 p2, out Vector3D p3)
	{
		Vector3D p4 = p1 - p2.Center;
		double num = p2.Direction.Dot(p4);
		if (num > 0.0)
		{
			p3 = p2.Center + num * p2.Direction;
		}
		else
		{
			p3 = p2.Center;
		}
		return (p3 - p1).sqrMagnitude;
	}

	public static double Point3Rectangle3(ref Vector3D p1, ref Rectangle3 p2)
	{
		return System.Math.Sqrt(SqrPoint3Rectangle3(ref p1, ref p2));
	}

	public static double Point3Rectangle3(ref Vector3D p1, ref Rectangle3 p2, out Vector3D p3)
	{
		return System.Math.Sqrt(SqrPoint3Rectangle3(ref p1, ref p2, out p3));
	}

	public static double SqrPoint3Rectangle3(ref Vector3D p1, ref Rectangle3 p2)
	{
		Vector3D p3 = p2.Center - p1;
		double num = p3.Dot(p2.Axis0);
		double num2 = p3.Dot(p2.Axis1);
		double num3 = 0.0 - num;
		double num4 = 0.0 - num2;
		double sqrMagnitude = p3.sqrMagnitude;
		double x = p2.Extents.x;
		if (num3 < 0.0 - x)
		{
			num3 = 0.0 - x;
		}
		else if (num3 > x)
		{
			num3 = x;
		}
		sqrMagnitude += num3 * (num3 + 2.0 * num);
		x = p2.Extents.y;
		if (num4 < 0.0 - x)
		{
			num4 = 0.0 - x;
		}
		else if (num4 > x)
		{
			num4 = x;
		}
		sqrMagnitude += num4 * (num4 + 2.0 * num2);
		if (sqrMagnitude < 0.0)
		{
			sqrMagnitude = 0.0;
		}
		return sqrMagnitude;
	}

	public static double SqrPoint3Rectangle3(ref Vector3D p1, ref Rectangle3 p2, out Vector3D p3)
	{
		Vector3D p4 = p2.Center - p1;
		double num = p4.Dot(p2.Axis0);
		double num2 = p4.Dot(p2.Axis1);
		double num3 = 0.0 - num;
		double num4 = 0.0 - num2;
		double sqrMagnitude = p4.sqrMagnitude;
		double x = p2.Extents.x;
		if (num3 < 0.0 - x)
		{
			num3 = 0.0 - x;
		}
		else if (num3 > x)
		{
			num3 = x;
		}
		sqrMagnitude += num3 * (num3 + 2.0 * num);
		x = p2.Extents.y;
		if (num4 < 0.0 - x)
		{
			num4 = 0.0 - x;
		}
		else if (num4 > x)
		{
			num4 = x;
		}
		sqrMagnitude += num4 * (num4 + 2.0 * num2);
		if (sqrMagnitude < 0.0)
		{
			sqrMagnitude = 0.0;
		}
		p3 = p2.Center + num3 * p2.Axis0 + num4 * p2.Axis1;
		return sqrMagnitude;
	}

	public static double Point3Segment3(ref Vector3D p1, ref Segment3 p2)
	{
		return System.Math.Sqrt(SqrPoint3Segment3(ref p1, ref p2));
	}

	public static double Point3Segment3(ref Vector3D p1, ref Segment3 p2, out Vector3D p3)
	{
		return System.Math.Sqrt(SqrPoint3Segment3(ref p1, ref p2, out p3));
	}

	public static double SqrPoint3Segment3(ref Vector3D p1, ref Segment3 p2)
	{
		Vector3D p3 = p1 - p2.Center;
		double num = p2.Direction.Dot(p3);
		Vector3D vector3D;
		if (0.0 - p2.Extent < num)
		{
			vector3D = ((!(num < p2.Extent)) ? p2.P1 : (p2.Center + num * p2.Direction));
		}
		else
		{
			vector3D = p2.P0;
		}
		return (vector3D - p1).sqrMagnitude;
	}

	public static double SqrPoint3Segment3(ref Vector3D p1, ref Segment3 p2, out Vector3D p3)
	{
		Vector3D p4 = p1 - p2.Center;
		double num = p2.Direction.Dot(p4);
		if (0.0 - p2.Extent < num)
		{
			if (num < p2.Extent)
			{
				p3 = p2.Center + num * p2.Direction;
			}
			else
			{
				p3 = p2.P1;
			}
		}
		else
		{
			p3 = p2.P0;
		}
		return (p3 - p1).sqrMagnitude;
	}

	public static double Point3Sphere3(ref Vector3D p1, ref Sphere3 p2)
	{
		double num = (p1 - p2.Center).magnitude - p2.Radius;
		if (!(num > 0.0))
		{
			return 0.0;
		}
		return num;
	}

	public static double Point3Sphere3(ref Vector3D p1, ref Sphere3 p2, out Vector3D p3)
	{
		Vector3D vector3D = p1 - p2.Center;
		double sqrMagnitude = vector3D.sqrMagnitude;
		if (sqrMagnitude > p2.Radius * p2.Radius)
		{
			double num = System.Math.Sqrt(sqrMagnitude);
			p3 = p2.Center + vector3D * (p2.Radius / num);
			return num - p2.Radius;
		}
		p3 = p1;
		return 0.0;
	}

	public static double SqrPoint3Sphere3(ref Vector3D p1, ref Sphere3 p2)
	{
		double num = (p1 - p2.Center).magnitude - p2.Radius;
		if (!(num > 0.0))
		{
			return 0.0;
		}
		return num * num;
	}

	public static double SqrPoint3Sphere3(ref Vector3D p1, ref Sphere3 p2, out Vector3D p3)
	{
		Vector3D vector3D = p1 - p2.Center;
		double sqrMagnitude = vector3D.sqrMagnitude;
		if (sqrMagnitude > p2.Radius * p2.Radius)
		{
			double num = System.Math.Sqrt(sqrMagnitude);
			p3 = p2.Center + vector3D * (p2.Radius / num);
			double num2 = num - p2.Radius;
			return num2 * num2;
		}
		p3 = p1;
		return 0.0;
	}

	public static double Ray3Ray3(ref Ray3 p1, ref Ray3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return System.Math.Sqrt(SqrRay3Ray3(ref p1, ref p2, out p3, out p4));
	}

	public static double Ray3Ray3(ref Ray3 p1, ref Ray3 p2, out Vector3D p3, out Vector3D p4)
	{
		return System.Math.Sqrt(SqrRay3Ray3(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrRay3Ray3(ref Ray3 p1, ref Ray3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return SqrRay3Ray3(ref p1, ref p2, out p3, out p4);
	}

	public static double SqrRay3Ray3(ref Ray3 p1, ref Ray3 p2, out Vector3D p3, out Vector3D p4)
	{
		Vector3D p5 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p5.Dot(p1.Direction);
		double sqrMagnitude = p5.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num5;
		double num6;
		double num8;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - p5.Dot(p2.Direction);
			num5 = num * num4 - num2;
			num6 = num * num2 - num4;
			if (num5 >= 0.0)
			{
				if (num6 >= 0.0)
				{
					double num7 = 1.0 / num3;
					num5 *= num7;
					num6 *= num7;
					num8 = num5 * (num5 + num * num6 + 2.0 * num2) + num6 * (num * num5 + num6 + 2.0 * num4) + sqrMagnitude;
				}
				else
				{
					num6 = 0.0;
					if (num2 >= 0.0)
					{
						num5 = 0.0;
						num8 = sqrMagnitude;
					}
					else
					{
						num5 = 0.0 - num2;
						num8 = num2 * num5 + sqrMagnitude;
					}
				}
			}
			else if (num6 >= 0.0)
			{
				num5 = 0.0;
				if (num4 >= 0.0)
				{
					num6 = 0.0;
					num8 = sqrMagnitude;
				}
				else
				{
					num6 = 0.0 - num4;
					num8 = num4 * num6 + sqrMagnitude;
				}
			}
			else if (num2 < 0.0)
			{
				num5 = 0.0 - num2;
				num6 = 0.0;
				num8 = num2 * num5 + sqrMagnitude;
			}
			else
			{
				num5 = 0.0;
				if (num4 >= 0.0)
				{
					num6 = 0.0;
					num8 = sqrMagnitude;
				}
				else
				{
					num6 = 0.0 - num4;
					num8 = num4 * num6 + sqrMagnitude;
				}
			}
		}
		else if (num > 0.0)
		{
			num6 = 0.0;
			if (num2 >= 0.0)
			{
				num5 = 0.0;
				num8 = sqrMagnitude;
			}
			else
			{
				num5 = 0.0 - num2;
				num8 = num2 * num5 + sqrMagnitude;
			}
		}
		else if (num2 >= 0.0)
		{
			double num4 = 0.0 - p5.Dot(p2.Direction);
			num5 = 0.0;
			num6 = 0.0 - num4;
			num8 = num4 * num6 + sqrMagnitude;
		}
		else
		{
			num5 = 0.0 - num2;
			num6 = 0.0;
			num8 = num2 * num5 + sqrMagnitude;
		}
		p3 = p1.Center + num5 * p1.Direction;
		p4 = p2.Center + num6 * p2.Direction;
		if (num8 < 0.0)
		{
			num8 = 0.0;
		}
		return num8;
	}

	public static double Ray3Segment3(ref Ray3 p1, ref Segment3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return System.Math.Sqrt(SqrRay3Segment3(ref p1, ref p2, out p3, out p4));
	}

	public static double Ray3Segment3(ref Ray3 p1, ref Segment3 p2, out Vector3D p3, out Vector3D p4)
	{
		return System.Math.Sqrt(SqrRay3Segment3(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrRay3Segment3(ref Ray3 p1, ref Segment3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return SqrRay3Segment3(ref p1, ref p2, out p3, out p4);
	}

	public static double SqrRay3Segment3(ref Ray3 p1, ref Segment3 p2, out Vector3D p3, out Vector3D p4)
	{
		Vector3D p5 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p5.Dot(p1.Direction);
		double num3 = 0.0 - p5.Dot(p2.Direction);
		double sqrMagnitude = p5.sqrMagnitude;
		double num4 = System.Math.Abs(1.0 - num * num);
		double num5;
		double num6;
		double num9;
		if (num4 >= 1E-05)
		{
			num5 = num * num3 - num2;
			num6 = num * num2 - num3;
			double num7 = p2.Extent * num4;
			if (num5 >= 0.0)
			{
				if (num6 >= 0.0 - num7)
				{
					if (num6 <= num7)
					{
						double num8 = 1.0 / num4;
						num5 *= num8;
						num6 *= num8;
						num9 = num5 * (num5 + num * num6 + 2.0 * num2) + num6 * (num * num5 + num6 + 2.0 * num3) + sqrMagnitude;
					}
					else
					{
						num6 = p2.Extent;
						num5 = 0.0 - (num * num6 + num2);
						if (num5 > 0.0)
						{
							num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else
						{
							num5 = 0.0;
							num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
					}
				}
				else
				{
					num6 = 0.0 - p2.Extent;
					num5 = 0.0 - (num * num6 + num2);
					if (num5 > 0.0)
					{
						num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else
					{
						num5 = 0.0;
						num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
				}
			}
			else if (num6 <= 0.0 - num7)
			{
				num5 = 0.0 - ((0.0 - num) * p2.Extent + num2);
				if (num5 > 0.0)
				{
					num6 = 0.0 - p2.Extent;
					num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else
				{
					num5 = 0.0;
					num6 = 0.0 - num3;
					if (num6 < 0.0 - p2.Extent)
					{
						num6 = 0.0 - p2.Extent;
					}
					else if (num6 > p2.Extent)
					{
						num6 = p2.Extent;
					}
					num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
			}
			else if (num6 <= num7)
			{
				num5 = 0.0;
				num6 = 0.0 - num3;
				if (num6 < 0.0 - p2.Extent)
				{
					num6 = 0.0 - p2.Extent;
				}
				else if (num6 > p2.Extent)
				{
					num6 = p2.Extent;
				}
				num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
			}
			else
			{
				num5 = 0.0 - (num * p2.Extent + num2);
				if (num5 > 0.0)
				{
					num6 = p2.Extent;
					num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else
				{
					num5 = 0.0;
					num6 = 0.0 - num3;
					if (num6 < 0.0 - p2.Extent)
					{
						num6 = 0.0 - p2.Extent;
					}
					else if (num6 > p2.Extent)
					{
						num6 = p2.Extent;
					}
					num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
			}
		}
		else
		{
			num6 = ((!(num > 0.0)) ? p2.Extent : (0.0 - p2.Extent));
			num5 = 0.0 - (num * num6 + num2);
			if (num5 > 0.0)
			{
				num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
			}
			else
			{
				num5 = 0.0;
				num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
			}
		}
		p3 = p1.Center + num5 * p1.Direction;
		p4 = p2.Center + num6 * p2.Direction;
		if (num9 < 0.0)
		{
			num9 = 0.0;
		}
		return num9;
	}

	public static double Segment3Box3(ref Segment3 p1, ref Box3 p2, out Vector3D p3, out Vector3D p4)
	{
		return System.Math.Sqrt(SqrSegment3Box3(ref p1, ref p2, out p3, out p4));
	}

	public static double Segment3Box3(ref Segment3 p1, ref Box3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return System.Math.Sqrt(SqrSegment3Box3(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrSegment3Box3(ref Segment3 p1, ref Box3 p2, out Vector3D p3, out Vector3D p4)
	{
		Line3 p5 = new Line3(p1.Center, p1.Direction);
		double result = SqrLine3Box3(ref p5, ref p2, out var p6);
		double lineParameter = p6.LineParameter;
		if (lineParameter >= 0.0 - p1.Extent)
		{
			if (lineParameter <= p1.Extent)
			{
				p3 = p6.ClosestPoint0;
				p4 = p6.ClosestPoint1;
			}
			else
			{
				p3 = p1.P1;
				result = SqrPoint3Box3(ref p1.P1, ref p2, out p4);
			}
		}
		else
		{
			p3 = p1.P0;
			result = SqrPoint3Box3(ref p1.P0, ref p2, out p4);
		}
		return result;
	}

	public static double SqrSegment3Box3(ref Segment3 p1, ref Box3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return SqrSegment3Box3(ref p1, ref p2, out p3, out p4);
	}

	public static double Segment3Segment3(ref Segment3 p1, ref Segment3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return System.Math.Sqrt(SqrSegment3Segment3(ref p1, ref p2, out p3, out p4));
	}

	public static double Segment3Segment3(ref Segment3 p1, ref Segment3 p2, out Vector3D p3, out Vector3D p4)
	{
		return System.Math.Sqrt(SqrSegment3Segment3(ref p1, ref p2, out p3, out p4));
	}

	public static double SqrSegment3Segment3(ref Segment3 p1, ref Segment3 p2)
	{
		Vector3D p3;
		Vector3D p4;
		return SqrSegment3Segment3(ref p1, ref p2, out p3, out p4);
	}

	public static double SqrSegment3Segment3(ref Segment3 p1, ref Segment3 p2, out Vector3D p3, out Vector3D p4)
	{
		Vector3D p5 = p1.Center - p2.Center;
		double num = 0.0 - p1.Direction.Dot(p2.Direction);
		double num2 = p5.Dot(p1.Direction);
		double num3 = 0.0 - p5.Dot(p2.Direction);
		double sqrMagnitude = p5.sqrMagnitude;
		double num4 = System.Math.Abs(1.0 - num * num);
		double num5;
		double num6;
		double num10;
		if (num4 >= 1E-05)
		{
			num5 = num * num3 - num2;
			num6 = num * num2 - num3;
			double num7 = p1.Extent * num4;
			double num8 = p2.Extent * num4;
			if (num5 >= 0.0 - num7)
			{
				if (num5 <= num7)
				{
					if (num6 >= 0.0 - num8)
					{
						if (num6 <= num8)
						{
							double num9 = 1.0 / num4;
							num5 *= num9;
							num6 *= num9;
							num10 = num5 * (num5 + num * num6 + 2.0 * num2) + num6 * (num * num5 + num6 + 2.0 * num3) + sqrMagnitude;
						}
						else
						{
							num6 = p2.Extent;
							double num11 = 0.0 - (num * num6 + num2);
							if (num11 < 0.0 - p1.Extent)
							{
								num5 = 0.0 - p1.Extent;
								num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
							}
							else if (num11 <= p1.Extent)
							{
								num5 = num11;
								num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
							}
							else
							{
								num5 = p1.Extent;
								num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
							}
						}
					}
					else
					{
						num6 = 0.0 - p2.Extent;
						double num11 = 0.0 - (num * num6 + num2);
						if (num11 < 0.0 - p1.Extent)
						{
							num5 = 0.0 - p1.Extent;
							num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else if (num11 <= p1.Extent)
						{
							num5 = num11;
							num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else
						{
							num5 = p1.Extent;
							num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
					}
				}
				else if (num6 >= 0.0 - num8)
				{
					if (num6 <= num8)
					{
						num5 = p1.Extent;
						double num12 = 0.0 - (num * num5 + num3);
						if (num12 < 0.0 - p2.Extent)
						{
							num6 = 0.0 - p2.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else if (num12 <= p2.Extent)
						{
							num6 = num12;
							num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else
						{
							num6 = p2.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
					}
					else
					{
						num6 = p2.Extent;
						double num11 = 0.0 - (num * num6 + num2);
						if (num11 < 0.0 - p1.Extent)
						{
							num5 = 0.0 - p1.Extent;
							num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else if (num11 <= p1.Extent)
						{
							num5 = num11;
							num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else
						{
							num5 = p1.Extent;
							double num12 = 0.0 - (num * num5 + num3);
							if (num12 < 0.0 - p2.Extent)
							{
								num6 = 0.0 - p2.Extent;
								num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
							}
							else if (num12 <= p2.Extent)
							{
								num6 = num12;
								num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
							}
							else
							{
								num6 = p2.Extent;
								num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
							}
						}
					}
				}
				else
				{
					num6 = 0.0 - p2.Extent;
					double num11 = 0.0 - (num * num6 + num2);
					if (num11 < 0.0 - p1.Extent)
					{
						num5 = 0.0 - p1.Extent;
						num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else if (num11 <= p1.Extent)
					{
						num5 = num11;
						num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else
					{
						num5 = p1.Extent;
						double num12 = 0.0 - (num * num5 + num3);
						if (num12 > p2.Extent)
						{
							num6 = p2.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else if (num12 >= 0.0 - p2.Extent)
						{
							num6 = num12;
							num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else
						{
							num6 = 0.0 - p2.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
					}
				}
			}
			else if (num6 >= 0.0 - num8)
			{
				if (num6 <= num8)
				{
					num5 = 0.0 - p1.Extent;
					double num12 = 0.0 - (num * num5 + num3);
					if (num12 < 0.0 - p2.Extent)
					{
						num6 = 0.0 - p2.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else if (num12 <= p2.Extent)
					{
						num6 = num12;
						num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else
					{
						num6 = p2.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
				}
				else
				{
					num6 = p2.Extent;
					double num11 = 0.0 - (num * num6 + num2);
					if (num11 > p1.Extent)
					{
						num5 = p1.Extent;
						num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else if (num11 >= 0.0 - p1.Extent)
					{
						num5 = num11;
						num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else
					{
						num5 = 0.0 - p1.Extent;
						double num12 = 0.0 - (num * num5 + num3);
						if (num12 < 0.0 - p2.Extent)
						{
							num6 = 0.0 - p2.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else if (num12 <= p2.Extent)
						{
							num6 = num12;
							num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else
						{
							num6 = p2.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
					}
				}
			}
			else
			{
				num6 = 0.0 - p2.Extent;
				double num11 = 0.0 - (num * num6 + num2);
				if (num11 > p1.Extent)
				{
					num5 = p1.Extent;
					num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else if (num11 >= 0.0 - p1.Extent)
				{
					num5 = num11;
					num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else
				{
					num5 = 0.0 - p1.Extent;
					double num12 = 0.0 - (num * num5 + num3);
					if (num12 < 0.0 - p2.Extent)
					{
						num6 = 0.0 - p2.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else if (num12 <= p2.Extent)
					{
						num6 = num12;
						num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else
					{
						num6 = p2.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
				}
			}
		}
		else
		{
			double num13 = p1.Extent + p2.Extent;
			double num14 = ((num > 0.0) ? (-1.0) : 1.0);
			double num15 = 0.5 * (num2 - num14 * num3);
			double num16 = 0.0 - num15;
			if (num16 < 0.0 - num13)
			{
				num16 = 0.0 - num13;
			}
			else if (num16 > num13)
			{
				num16 = num13;
			}
			num6 = (0.0 - num14) * num16 * p2.Extent / num13;
			num5 = num16 + num14 * num6;
			num10 = num16 * (num16 + 2.0 * num15) + sqrMagnitude;
		}
		p3 = p1.Center + num5 * p1.Direction;
		p4 = p2.Center + num6 * p2.Direction;
		if (num10 < 0.0)
		{
			num10 = 0.0;
		}
		return num10;
	}
}
