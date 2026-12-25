using System;

namespace Dest.Math;

public static class Intersection
{
	public struct ContactInfo
	{
		public Vector3D Point;

		public Vector3D Normal;

		public double Depth;
	}

	private static double _intervalThreshold;

	private static double _dotThreshold;

	private static double _distanceThreshold;

	public static double IntervalThreshold
	{
		get
		{
			return _intervalThreshold;
		}
		set
		{
			if (value >= 0.0)
			{
				_intervalThreshold = value;
			}
		}
	}

	public static double DotThreshold
	{
		get
		{
			return _dotThreshold;
		}
		set
		{
			if (value >= 0.0)
			{
				_dotThreshold = value;
			}
		}
	}

	public static double DistanceThreshold
	{
		get
		{
			return _distanceThreshold;
		}
		set
		{
			if (value >= 0.0)
			{
				_distanceThreshold = value;
			}
		}
	}

	public static bool TestAAB2AAB2(ref AAB2 p1, ref AAB2 p2)
	{
		if (p1.Max.x < p2.Min.x || p1.Min.x > p2.Max.x)
		{
			return false;
		}
		if (p1.Max.y < p2.Min.y || p1.Min.y > p2.Max.y)
		{
			return false;
		}
		return true;
	}

	public static bool FindAAB2AAB2(ref AAB2 p1, ref AAB2 p2, out AAB2 p3)
	{
		p3 = default;
		if (p1.Max.x < p2.Min.x || p1.Min.x > p2.Max.x)
		{
			return false;
		}
		if (p1.Max.y < p2.Min.y || p1.Min.y > p2.Max.y)
		{
			return false;
		}
		p3.Max.x = ((p1.Max.x <= p2.Max.x) ? p1.Max.x : p2.Max.x);
		p3.Min.x = ((p1.Min.x <= p2.Min.x) ? p2.Min.x : p1.Min.x);
		p3.Max.y = ((p1.Max.y <= p2.Max.y) ? p1.Max.y : p2.Max.y);
		p3.Min.y = ((p1.Min.y <= p2.Min.y) ? p2.Min.y : p1.Min.y);
		return true;
	}

	public static bool TestAAB2AAB2OverlapX(ref AAB2 p1, ref AAB2 p2)
	{
		if (p1.Max.x >= p2.Min.x)
		{
			return p1.Min.x <= p2.Max.x;
		}
		return false;
	}

	public static bool TestAAB2AAB2OverlapY(ref AAB2 p1, ref AAB2 p2)
	{
		if (p1.Max.y >= p2.Min.y)
		{
			return p1.Min.y <= p2.Max.y;
		}
		return false;
	}

	public static bool TestAAB2Circle2(ref AAB2 p1, ref Circle2 p2)
	{
		double num = 0.0;
		double x = p2.Center.x;
		if (x < p1.Min.x)
		{
			double num2 = x - p1.Min.x;
			num += num2 * num2;
		}
		else if (x > p1.Max.x)
		{
			double num2 = x - p1.Max.x;
			num += num2 * num2;
		}
		x = p2.Center.y;
		if (x < p1.Min.y)
		{
			double num2 = x - p1.Min.y;
			num += num2 * num2;
		}
		else if (x > p1.Max.y)
		{
			double num2 = x - p1.Max.y;
			num += num2 * num2;
		}
		return num <= p2.Radius * p2.Radius;
	}

	public static bool TestBox2Box2(ref Box2 p1, ref Box2 p2)
	{
		Vector2D axis = p1.Axis0;
		Vector2D axis2 = p1.Axis1;
		Vector2D axis3 = p2.Axis0;
		Vector2D axis4 = p2.Axis1;
		double x = p1.Extents.x;
		double y = p1.Extents.y;
		double x2 = p2.Extents.x;
		double y2 = p2.Extents.y;
		Vector2D p3 = p2.Center - p1.Center;
		double num = System.Math.Abs(axis.Dot(axis3));
		double num2 = System.Math.Abs(axis.Dot(axis4));
		double num3 = System.Math.Abs(axis.Dot(p3));
		double num4 = x + x2 * num + y2 * num2;
		if (num3 > num4)
		{
			return false;
		}
		double num5 = System.Math.Abs(axis2.Dot(axis3));
		double num6 = System.Math.Abs(axis2.Dot(axis4));
		double num7 = System.Math.Abs(axis2.Dot(p3));
		num4 = y + x2 * num5 + y2 * num6;
		if (num7 > num4)
		{
			return false;
		}
		double num8 = System.Math.Abs(axis3.Dot(p3));
		num4 = x2 + x * num + y * num5;
		if (num8 > num4)
		{
			return false;
		}
		double num9 = System.Math.Abs(axis4.Dot(p3));
		num4 = y2 + x * num2 + y * num6;
		if (num9 > num4)
		{
			return false;
		}
		return true;
	}

	public static bool TestBox2Circle2(ref Box2 p1, ref Circle2 p2)
	{
		double num = 0.0;
		Vector2D p3 = p2.Center - p1.Center;
		double num2 = p3.Dot(p1.Axis0);
		double x = p1.Extents.x;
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
		num2 = p3.Dot(p1.Axis1);
		x = p1.Extents.y;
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
		return num <= p2.Radius * p2.Radius;
	}

	public static bool TestCircle2Circle2(ref Circle2 p1, ref Circle2 p2)
	{
		Vector2D vector2D = p1.Center - p2.Center;
		double num = p1.Radius + p2.Radius;
		return vector2D.sqrMagnitude <= num * num;
	}

	public static bool FindCircle2Circle2(ref Circle2 p1, ref Circle2 p2, out Circle2Circle2Intr p3)
	{
		p3.Point0 = (p3.Point1 = Vector2D.zero);
		Vector2D vector2D = p2.Center - p1.Center;
		double sqrMagnitude = vector2D.sqrMagnitude;
		double radius = p1.Radius;
		double radius2 = p2.Radius;
		double num = radius - radius2;
		if (sqrMagnitude < 1.0000000000000002E-10 && System.Math.Abs(num) < 1E-05)
		{
			p3.IntersectionType = IntersectionTypes.Other;
			p3.Quantity = 0;
			return true;
		}
		double num2 = num * num;
		if (sqrMagnitude < num2)
		{
			p3.IntersectionType = IntersectionTypes.Empty;
			p3.Quantity = 0;
			return false;
		}
		double num3 = radius + radius2;
		double num4 = num3 * num3;
		if (sqrMagnitude > num4)
		{
			p3.IntersectionType = IntersectionTypes.Empty;
			p3.Quantity = 0;
			return false;
		}
		if (sqrMagnitude < num4)
		{
			if (num2 < sqrMagnitude)
			{
				double num5 = 1.0 / sqrMagnitude;
				double num6 = 0.5 * ((radius * radius - radius2 * radius2) * num5 + 1.0);
				Vector2D vector2D2 = p1.Center + num6 * vector2D;
				double num7 = radius * radius * num5 - num6 * num6;
				if (num7 < 0.0)
				{
					num7 = 0.0;
				}
				double num8 = System.Math.Sqrt(num7);
				Vector2D vector2D3 = new Vector2D(vector2D.y, 0.0 - vector2D.x);
				p3.Quantity = 2;
				p3.Point0 = vector2D2 - num8 * vector2D3;
				p3.Point1 = vector2D2 + num8 * vector2D3;
			}
			else
			{
				p3.Quantity = 1;
				p3.Point0 = p1.Center + radius / num * vector2D;
			}
		}
		else
		{
			p3.Quantity = 1;
			p3.Point0 = p1.Center + radius / num3 * vector2D;
		}
		p3.IntersectionType = IntersectionTypes.Point;
		return true;
	}

	private static int WhichSide(Polygon2 p1, Vector2D p2, ref Vector2D p3)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < p1.VertexCount; i++)
		{
			double num4 = p3.Dot(p1[i] - p2);
			if (num4 > 0.0)
			{
				num++;
			}
			else if (num4 < 0.0)
			{
				num2++;
			}
			else
			{
				num3++;
			}
			if (num > 0 && num2 > 0)
			{
				return 0;
			}
		}
		if (num3 != 0)
		{
			return 0;
		}
		if (num <= 0)
		{
			return -1;
		}
		return 1;
	}

	public static bool TestConvexPolygon2ConvexPolygon2(Polygon2 p1, Polygon2 p2)
	{
		int i = 0;
		int p3 = p1.VertexCount - 1;
		for (; i < p1.VertexCount; i++)
		{
			Vector2D p4 = (p1[i] - p1[p3]).Perp();
			if (WhichSide(p2, p1[i], ref p4) > 0)
			{
				return false;
			}
			p3 = i;
		}
		int j = 0;
		int p5 = p2.VertexCount - 1;
		for (; j < p2.VertexCount; j++)
		{
			Vector2D p4 = (p2[j] - p2[p5]).Perp();
			if (WhichSide(p1, p2[j], ref p4) > 0)
			{
				return false;
			}
			p5 = j;
		}
		return true;
	}

	private static bool DoClipping(double p1, double p2, ref Vector2D p3, ref Vector2D p4, ref AAB2 p5, bool p6, out int p7, out Vector2D p8, out Vector2D p9, out IntersectionTypes p10)
	{
		p5.CalcCenterExtents(out var p11, out var p12);
		Vector2D vector2D = new Vector2D(p3.x - p11.x, p3.y - p11.y);
		double num = p1;
		double num2 = p2;
		if (Clip(p4.x, 0.0 - vector2D.x - p12.x, ref p1, ref p2) && Clip(0.0 - p4.x, vector2D.x - p12.x, ref p1, ref p2) && Clip(p4.y, 0.0 - vector2D.y - p12.y, ref p1, ref p2) && Clip(0.0 - p4.y, vector2D.y - p12.y, ref p1, ref p2) && (p6 || p1 != num || p2 != num2))
		{
			if (p2 > p1)
			{
				p10 = IntersectionTypes.Segment;
				p7 = 2;
				p8 = p3 + p1 * p4;
				p9 = p3 + p2 * p4;
			}
			else
			{
				p10 = IntersectionTypes.Point;
				p7 = 1;
				p8 = p3 + p1 * p4;
				p9 = Vector2Dex.Zero;
			}
		}
		else
		{
			p10 = IntersectionTypes.Empty;
			p7 = 0;
			p8 = Vector2Dex.Zero;
			p9 = Vector2Dex.Zero;
		}
		return p10 != IntersectionTypes.Empty;
	}

	public static bool TestLine2AAB2(ref Line2 p1, ref AAB2 p2)
	{
		Vector2D p3 = p1.Direction.Perp();
		Vector2D vector2D = default;
		Vector2D vector2D2 = default;
		if (p3.x >= 0.0)
		{
			vector2D.x = p2.Min.x;
			vector2D2.x = p2.Max.x;
		}
		else
		{
			vector2D.x = p2.Max.x;
			vector2D2.x = p2.Min.x;
		}
		if (p3.y >= 0.0)
		{
			vector2D.y = p2.Min.y;
			vector2D2.y = p2.Max.y;
		}
		else
		{
			vector2D.y = p2.Max.y;
			vector2D2.y = p2.Min.y;
		}
		if (p3.Dot(vector2D - p1.Center) >= 0.0)
		{
			return false;
		}
		return p3.Dot(vector2D2 - p1.Center) > 0.0;
	}

	public static bool FindLine2AAB2(ref Line2 p1, ref AAB2 p2, out Line2AAB2Intr p3)
	{
		return DoClipping(double.NegativeInfinity, double.PositiveInfinity, ref p1.Center, ref p1.Direction, ref p2, p6: true, out p3.Quantity, out p3.Point0, out p3.Point1, out p3.IntersectionType);
	}

	private static bool Clip(double p1, double p2, ref double p3, ref double p4)
	{
		if (p1 > 0.0)
		{
			if (p2 > p1 * p4)
			{
				return false;
			}
			if (p2 > p1 * p3)
			{
				p3 = p2 / p1;
			}
			return true;
		}
		if (p1 < 0.0)
		{
			if (p2 > p1 * p3)
			{
				return false;
			}
			if (p2 > p1 * p4)
			{
				p4 = p2 / p1;
			}
			return true;
		}
		return p2 <= 0.0;
	}

	private static bool DoClipping(double p1, double p2, ref Vector2D p3, ref Vector2D p4, ref Box2 p5, bool p6, out int p7, out Vector2D p8, out Vector2D p9, out IntersectionTypes p10)
	{
		Vector2D p11 = new Vector2D(p3.x - p5.Center.x, p3.y - p5.Center.y);
		Vector2D vector2D = new Vector2D(p11.Dot(p5.Axis0), p11.Dot(p5.Axis1));
		Vector2D vector2D2 = new Vector2D(p4.Dot(p5.Axis0), p4.Dot(p5.Axis1));
		double num = p1;
		double num2 = p2;
		if (Clip(vector2D2.x, 0.0 - vector2D.x - p5.Extents.x, ref p1, ref p2) && Clip(0.0 - vector2D2.x, vector2D.x - p5.Extents.x, ref p1, ref p2) && Clip(vector2D2.y, 0.0 - vector2D.y - p5.Extents.y, ref p1, ref p2) && Clip(0.0 - vector2D2.y, vector2D.y - p5.Extents.y, ref p1, ref p2) && (p6 || p1 != num || p2 != num2))
		{
			if (p2 > p1)
			{
				p10 = IntersectionTypes.Segment;
				p7 = 2;
				p8 = p3 + p1 * p4;
				p9 = p3 + p2 * p4;
			}
			else
			{
				p10 = IntersectionTypes.Point;
				p7 = 1;
				p8 = p3 + p1 * p4;
				p9 = Vector2Dex.Zero;
			}
		}
		else
		{
			p10 = IntersectionTypes.Empty;
			p7 = 0;
			p8 = Vector2Dex.Zero;
			p9 = Vector2Dex.Zero;
		}
		return p10 != IntersectionTypes.Empty;
	}

	public static bool TestLine2Box2(ref Line2 p1, ref Box2 p2)
	{
		Vector2D p3 = p1.Center - p2.Center;
		Vector2D p4 = p1.Direction.Perp();
		double num = System.Math.Abs(p4.Dot(p3));
		double num2 = System.Math.Abs(p4.Dot(p2.Axis0));
		double num3 = System.Math.Abs(p4.Dot(p2.Axis1));
		double num4 = p2.Extents.x * num2 + p2.Extents.y * num3;
		return num <= num4;
	}

	public static bool FindLine2Box2(ref Line2 p1, ref Box2 p2, out Line2Box2Intr p3)
	{
		return DoClipping(double.NegativeInfinity, double.PositiveInfinity, ref p1.Center, ref p1.Direction, ref p2, p6: true, out p3.Quantity, out p3.Point0, out p3.Point1, out p3.IntersectionType);
	}

	private static bool Find(ref Vector2D p1, ref Vector2D p2, ref Vector2D p3, double p4, out int p5, out double p6, out double p7)
	{
		Vector2D p8 = p1 - p3;
		double num = p8.sqrMagnitude - p4 * p4;
		double num2 = p2.Dot(p8);
		double num3 = num2 * num2 - num;
		if (num3 > 1E-05)
		{
			p5 = 2;
			num3 = System.Math.Sqrt(num3);
			p6 = 0.0 - num2 - num3;
			p7 = 0.0 - num2 + num3;
		}
		else if (num3 < -1E-05)
		{
			p5 = 0;
			p6 = (p7 = 0.0);
		}
		else
		{
			p5 = 1;
			p6 = 0.0 - num2;
			p7 = 0.0;
		}
		return p5 != 0;
	}

	public static bool TestLine2Circle2(ref Line2 p1, ref Circle2 p2)
	{
		Vector2D p3 = p1.Center - p2.Center;
		double num = p3.sqrMagnitude - p2.Radius * p2.Radius;
		if (num <= 1E-05)
		{
			return true;
		}
		double num2 = Vector2D.Dot(p1.Direction, p3);
		return num2 * num2 - num >= -1E-05;
	}

	public static bool FindLine2Circle2(ref Line2 p1, ref Circle2 p2, out Line2Circle2Intr p3)
	{
		if (Find(ref p1.Center, ref p1.Direction, ref p2.Center, p2.Radius, out var p4, out var p5, out var p6))
		{
			if (p4 == 1)
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point0 = p1.Center + p5 * p1.Direction;
				p3.Point1 = Vector2D.zero;
			}
			else
			{
				p3.IntersectionType = IntersectionTypes.Segment;
				p3.Point0 = p1.Center + p5 * p1.Direction;
				p3.Point1 = p1.Center + p6 * p1.Direction;
			}
		}
		else
		{
			p3.IntersectionType = IntersectionTypes.Empty;
			p3.Point0 = (p3.Point1 = Vector2D.zero);
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestLine2ConvexPolygon2(ref Line2 p1, Polygon2 p2)
	{
		Edge2[] edges = p2.Edges;
		int num = edges.Length;
		for (int i = 0; i < num; i++)
		{
			Segment2 p3 = new Segment2(ref edges[i].Point0, ref edges[i].Point1);
			if (TestLine2Segment2(ref p1, ref p3))
			{
				return true;
			}
		}
		return false;
	}

	public static bool FindLine2ConvexPolygon2(ref Line2 p1, Polygon2 p2, out Line2ConvexPolygon2Intr p3)
	{
		Edge2[] edges = p2.Edges;
		int num = edges.Length;
		double num2 = double.NegativeInfinity;
		double num3 = double.PositiveInfinity;
		Vector2D direction = p1.Direction;
		for (int i = 0; i < num; i++)
		{
			Vector2D vector2D = edges[i].Point1 - edges[i].Point0;
			Vector2D p4 = new Vector2D(vector2D.y, 0.0 - vector2D.x);
			double num4 = p4.Dot(edges[i].Point0 - p1.Center);
			double num5 = p4.Dot(direction);
			if (System.Math.Abs(num5) < 1E-05)
			{
				if (num4 < 0.0)
				{
					p3 = default;
					return false;
				}
				continue;
			}
			double num6 = num4 / num5;
			if (num5 < 0.0)
			{
				if (num6 > num2)
				{
					num2 = num6;
					if (num2 > num3)
					{
						p3 = default;
						return false;
					}
				}
			}
			else if (num6 < num3)
			{
				num3 = num6;
				if (num3 < num2)
				{
					p3 = default;
					return false;
				}
			}
		}
		if (num3 - num2 > 1E-05)
		{
			p3.IntersectionType = IntersectionTypes.Segment;
			p3.Quantity = 2;
			p3.Point0 = p1.Center + num2 * direction;
			p3.Point1 = p1.Center + num3 * direction;
			p3.Parameter0 = num2;
			p3.Parameter1 = num3;
		}
		else
		{
			p3.IntersectionType = IntersectionTypes.Point;
			p3.Quantity = 1;
			p3.Point0 = p1.Center + num2 * direction;
			p3.Point1 = Vector2Dex.Zero;
			p3.Parameter0 = num2;
			p3.Parameter1 = 0.0;
		}
		return true;
	}

	private static IntersectionTypes Classify(ref Line2 p1, ref Line2 p2, out double p3)
	{
		Vector2D p4 = p2.Center - p1.Center;
		p3 = 0.0;
		double num = p1.Direction.DotPerp(p2.Direction);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = p4.DotPerp(p2.Direction);
			p3 = num2 / num;
			return IntersectionTypes.Point;
		}
		p4.Normalize();
		if (System.Math.Abs(p4.DotPerp(p2.Direction)) <= _dotThreshold)
		{
			return IntersectionTypes.Line;
		}
		return IntersectionTypes.Empty;
	}

	public static bool TestLine2Line2(ref Line2 p1, ref Line2 p2, out IntersectionTypes p3)
	{
		p3 = Classify(ref p1, ref p2, out var _);
		return p3 != IntersectionTypes.Empty;
	}

	public static bool TestLine2Line2(ref Line2 p1, ref Line2 p2)
	{
		IntersectionTypes p3;
		return TestLine2Line2(ref p1, ref p2, out p3);
	}

	public static bool FindLine2Line2(ref Line2 p1, ref Line2 p2, out Line2Line2Intr p3)
	{
		p3.IntersectionType = Classify(ref p1, ref p2, out var p4);
		if (p3.IntersectionType == IntersectionTypes.Point)
		{
			p3.Point = p1.Center + p4 * p1.Direction;
			p3.Parameter = p4;
		}
		else
		{
			p3.Point = Vector2D.zero;
			p3.Parameter = 0.0;
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	private static IntersectionTypes Classify(ref Line2 p1, ref Ray2 p2, out double p3, out double p4)
	{
		Vector2D p5 = p2.Center - p1.Center;
		p3 = (p4 = 0.0);
		double num = p1.Direction.DotPerp(p2.Direction);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = 1.0 / num;
			double num3 = p5.DotPerp(p2.Direction);
			p3 = num3 * num2;
			double num4 = p5.DotPerp(p1.Direction);
			p4 = num4 * num2;
			return IntersectionTypes.Point;
		}
		p5.Normalize();
		if (System.Math.Abs(p5.DotPerp(p2.Direction)) <= _dotThreshold)
		{
			return IntersectionTypes.Ray;
		}
		return IntersectionTypes.Empty;
	}

	public static bool TestLine2Ray2(ref Line2 p1, ref Ray2 p2, out IntersectionTypes p3)
	{
		p3 = Classify(ref p1, ref p2, out var _, out var p5);
		if (p3 == IntersectionTypes.Point && !(p5 >= 0.0 - _intervalThreshold))
		{
			p3 = IntersectionTypes.Empty;
		}
		return p3 != IntersectionTypes.Empty;
	}

	public static bool TestLine2Ray2(ref Line2 p1, ref Ray2 p2)
	{
		IntersectionTypes p3;
		return TestLine2Ray2(ref p1, ref p2, out p3);
	}

	public static bool FindLine2Ray2(ref Line2 p1, ref Ray2 p2, out Line2Ray2Intr p3)
	{
		p3.IntersectionType = Classify(ref p1, ref p2, out var p4, out var p5);
		p3.Point = Vector2D.zero;
		p3.Parameter = 0.0;
		if (p3.IntersectionType == IntersectionTypes.Point)
		{
			if (p5 >= 0.0 - _intervalThreshold)
			{
				p3.Point = p1.Center + p4 * p1.Direction;
				p3.Parameter = p4;
			}
			else
			{
				p3.IntersectionType = IntersectionTypes.Empty;
			}
		}
		else if (p3.IntersectionType == IntersectionTypes.Ray)
		{
			p3.Point = p2.Center;
			p3.Parameter = p4;
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	private static IntersectionTypes Classify(ref Segment2 p1, ref Line2 p2, out double p3, out double p4)
	{
		Vector2D p5 = p1.Center - p2.Center;
		p3 = (p4 = 0.0);
		double num = p2.Direction.DotPerp(p1.Direction);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = 1.0 / num;
			double num3 = p5.DotPerp(p1.Direction);
			p3 = num3 * num2;
			double num4 = p5.DotPerp(p2.Direction);
			p4 = num4 * num2;
			return IntersectionTypes.Point;
		}
		p5.Normalize();
		if (System.Math.Abs(p5.DotPerp(p1.Direction)) <= _dotThreshold)
		{
			return IntersectionTypes.Segment;
		}
		return IntersectionTypes.Empty;
	}

	public static bool TestLine2Segment2(ref Line2 p1, ref Segment2 p2, out IntersectionTypes p3)
	{
		p3 = Classify(ref p2, ref p1, out var _, out var p5);
		if (p3 == IntersectionTypes.Point && !(System.Math.Abs(p5) <= p2.Extent))
		{
			p3 = IntersectionTypes.Empty;
		}
		return p3 != IntersectionTypes.Empty;
	}

	public static bool TestLine2Segment2(ref Line2 p1, ref Segment2 p2)
	{
		IntersectionTypes p3;
		return TestLine2Segment2(ref p1, ref p2, out p3);
	}

	public static bool FindLine2Segment2(ref Line2 p1, ref Segment2 p2, out Line2Segment2Intr p3)
	{
		p3.IntersectionType = Classify(ref p2, ref p1, out var p4, out var p5);
		p3.Point = Vector2D.zero;
		p3.Parameter = 0.0;
		if (p3.IntersectionType == IntersectionTypes.Point)
		{
			if (System.Math.Abs(p5) <= p2.Extent + _intervalThreshold)
			{
				p3.Point = p1.Center + p4 * p1.Direction;
				p3.Parameter = p4;
			}
			else
			{
				p3.IntersectionType = IntersectionTypes.Empty;
			}
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	private static void TriangleLineRelations(ref Vector2D p1, ref Vector2D p2, ref Triangle2 p3, out double p4, out double p5, out double p6, out int p7, out int p8, out int p9, out int p10, out int p11, out int p12)
	{
		p10 = 0;
		p11 = 0;
		p12 = 0;
		Vector2D p13 = p3.V0 - p1;
		p4 = p13.DotPerp(p2);
		if (p4 > 1E-05)
		{
			p7 = 1;
			p10++;
		}
		else if (p4 < -1E-05)
		{
			p7 = -1;
			p11++;
		}
		else
		{
			p4 = 0.0;
			p7 = 0;
			p12++;
		}
		p13 = p3.V1 - p1;
		p5 = p13.DotPerp(p2);
		if (p5 > 1E-05)
		{
			p8 = 1;
			p10++;
		}
		else if (p5 < -1E-05)
		{
			p8 = -1;
			p11++;
		}
		else
		{
			p5 = 0.0;
			p8 = 0;
			p12++;
		}
		p13 = p3.V2 - p1;
		p6 = p13.DotPerp(p2);
		if (p6 > 1E-05)
		{
			p9 = 1;
			p10++;
		}
		else if (p6 < -1E-05)
		{
			p9 = -1;
			p11++;
		}
		else
		{
			p6 = 0.0;
			p9 = 0;
			p12++;
		}
	}

	private static bool GetInterval(ref Vector2D p1, ref Vector2D p2, ref Triangle2 p3, double p4, double p5, double p6, int p7, int p8, int p9, out double p10, out double p11)
	{
		Vector2D p12 = p3.V0 - p1;
		double num = p2.Dot(p12);
		p12 = p3.V1 - p1;
		double num2 = p2.Dot(p12);
		p12 = p3.V2 - p1;
		double num3 = p2.Dot(p12);
		p10 = 0.0;
		p11 = 0.0;
		int num4 = 0;
		if (p9 * p7 < 0)
		{
			p10 = (p6 * num - p4 * num3) / (p6 - p4);
			num4++;
		}
		if (p7 * p8 < 0)
		{
			if (num4 == 0)
			{
				p10 = (p4 * num2 - p5 * num) / (p4 - p5);
			}
			else
			{
				p11 = (p4 * num2 - p5 * num) / (p4 - p5);
			}
			num4++;
		}
		if (p8 * p9 < 0)
		{
			if (num4 > 1)
			{
				return true;
			}
			if (num4 == 0)
			{
				p10 = (p5 * num3 - p6 * num2) / (p5 - p6);
			}
			else
			{
				p11 = (p5 * num3 - p6 * num2) / (p5 - p6);
			}
			num4++;
		}
		if (num4 < 2)
		{
			if (p7 == 0)
			{
				if (num4 > 1)
				{
					return true;
				}
				if (num4 == 0)
				{
					p10 = num;
				}
				else
				{
					p11 = num;
				}
				num4++;
			}
			if (p8 == 0)
			{
				if (num4 > 1)
				{
					return true;
				}
				if (num4 == 0)
				{
					p10 = num2;
				}
				else
				{
					p11 = num2;
				}
				num4++;
			}
			if (p9 == 0)
			{
				if (num4 > 1)
				{
					return true;
				}
				if (num4 == 0)
				{
					p10 = num3;
				}
				else
				{
					p11 = num3;
				}
				num4++;
			}
		}
		if (num4 < 1)
		{
			return true;
		}
		if (num4 == 2)
		{
			if (p10 > p11)
			{
				double num5 = p10;
				p10 = p11;
				p11 = num5;
			}
		}
		else
		{
			p11 = p10;
		}
		return false;
	}

	public static bool TestLine2Triangle2(ref Line2 p1, ref Triangle2 p2, out IntersectionTypes p3)
	{
		TriangleLineRelations(ref p1.Center, ref p1.Direction, ref p2, out var p4, out var p5, out var p6, out var p7, out var p8, out var p9, out var p10, out var p11, out var _);
		double p13;
		double p14;
		if (p10 == 3 || p11 == 3)
		{
			p3 = IntersectionTypes.Empty;
		}
		else if (GetInterval(ref p1.Center, ref p1.Direction, ref p2, p4, p5, p6, p7, p8, p9, out p13, out p14))
		{
			p3 = IntersectionTypes.Empty;
		}
		else
		{
			double p15;
			double p16;
			switch (FindSegment1Segment1(p13, p14, double.NegativeInfinity, double.PositiveInfinity, out p15, out p16))
			{
			case 2:
				p3 = IntersectionTypes.Segment;
				break;
			case 1:
				p3 = IntersectionTypes.Point;
				break;
			default:
				p3 = IntersectionTypes.Empty;
				break;
			}
		}
		return p3 != IntersectionTypes.Empty;
	}

	public static bool TestLine2Triangle2(ref Line2 p1, ref Triangle2 p2)
	{
		IntersectionTypes p3;
		return TestLine2Triangle2(ref p1, ref p2, out p3);
	}

	public static bool FindLine2Triangle2(ref Line2 p1, ref Triangle2 p2, out Line2Triangle2Intr p3)
	{
		TriangleLineRelations(ref p1.Center, ref p1.Direction, ref p2, out var p4, out var p5, out var p6, out var p7, out var p8, out var p9, out var p10, out var p11, out var _);
		double p13;
		double p14;
		if (p10 == 3 || p11 == 3)
		{
			p3.IntersectionType = IntersectionTypes.Empty;
			p3.Quantity = 0;
			p3.Point0 = Vector2D.zero;
			p3.Point1 = Vector2D.zero;
		}
		else if (GetInterval(ref p1.Center, ref p1.Direction, ref p2, p4, p5, p6, p7, p8, p9, out p13, out p14))
		{
			p3.IntersectionType = IntersectionTypes.Empty;
			p3.Quantity = 0;
			p3.Point0 = Vector2D.zero;
			p3.Point1 = Vector2D.zero;
		}
		else
		{
			p3.Quantity = FindSegment1Segment1(p13, p14, double.NegativeInfinity, double.PositiveInfinity, out var p15, out var p16);
			if (p3.Quantity == 2)
			{
				p3.IntersectionType = IntersectionTypes.Segment;
				p3.Point0 = p1.Center + p15 * p1.Direction;
				p3.Point1 = p1.Center + p16 * p1.Direction;
			}
			else if (p3.Quantity == 1)
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point0 = p1.Center + p15 * p1.Direction;
				p3.Point1 = Vector2D.zero;
			}
			else
			{
				p3.IntersectionType = IntersectionTypes.Empty;
				p3.Point0 = Vector2D.zero;
				p3.Point1 = Vector2D.zero;
			}
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestRay2AAB2(ref Ray2 p1, ref AAB2 p2)
	{
		p2.CalcCenterExtents(out var p3, out var p4);
		Vector2D p5 = p1.Center - p3;
		double x = p1.Direction.x;
		double x2 = p5.x;
		if (System.Math.Abs(x2) > p4.x && x2 * x >= 0.0)
		{
			return false;
		}
		double y = p1.Direction.y;
		double y2 = p5.y;
		if (System.Math.Abs(y2) > p4.y && y2 * y >= 0.0)
		{
			return false;
		}
		Vector2D p6 = p1.Direction.Perp();
		double num = System.Math.Abs(p6.Dot(p5));
		double num2 = System.Math.Abs(p6.x);
		double num3 = System.Math.Abs(p6.y);
		double num4 = p4.x * num2 + p4.y * num3;
		return num <= num4;
	}

	public static bool FindRay2AAB2(ref Ray2 p1, ref AAB2 p2, out Ray2AAB2Intr p3)
	{
		return DoClipping(0.0, double.PositiveInfinity, ref p1.Center, ref p1.Direction, ref p2, p6: true, out p3.Quantity, out p3.Point0, out p3.Point1, out p3.IntersectionType);
	}

	public static bool TestRay2Box2(ref Ray2 p1, ref Box2 p2)
	{
		Vector2D vector2D = p1.Center - p2.Center;
		double num = p1.Direction.Dot(p2.Axis0);
		double num2 = vector2D.Dot(p2.Axis0);
		if (System.Math.Abs(num2) > p2.Extents.x && num2 * num >= 0.0)
		{
			return false;
		}
		double num3 = p1.Direction.Dot(p2.Axis1);
		double num4 = vector2D.Dot(p2.Axis1);
		if (System.Math.Abs(num4) > p2.Extents.y && num4 * num3 >= 0.0)
		{
			return false;
		}
		Vector2D p3 = p1.Direction.Perp();
		double num5 = System.Math.Abs(p3.Dot(vector2D));
		double num6 = System.Math.Abs(p3.Dot(p2.Axis0));
		double num7 = System.Math.Abs(p3.Dot(p2.Axis1));
		double num8 = p2.Extents.x * num6 + p2.Extents.y * num7;
		return num5 <= num8;
	}

	public static bool FindRay2Box2(ref Ray2 p1, ref Box2 p2, out Ray2Box2Intr p3)
	{
		return DoClipping(0.0, double.PositiveInfinity, ref p1.Center, ref p1.Direction, ref p2, p6: true, out p3.Quantity, out p3.Point0, out p3.Point1, out p3.IntersectionType);
	}

	public static bool TestRay2Circle2(ref Ray2 p1, ref Circle2 p2)
	{
		Vector2D p3 = p1.Center - p2.Center;
		double num = p3.sqrMagnitude - p2.Radius * p2.Radius;
		if (num <= 1E-05)
		{
			return true;
		}
		double num2 = Vector2D.Dot(p1.Direction, p3);
		if (num2 >= 0.0)
		{
			return false;
		}
		return num2 * num2 - num >= -1E-05;
	}

	public static bool FindRay2Circle2(ref Ray2 p1, ref Circle2 p2, out Ray2Circle2Intr p3)
	{
		bool flag = Find(ref p1.Center, ref p1.Direction, ref p2.Center, p2.Radius, out var p4, out var p5, out var p6);
		p3.Point0 = (p3.Point1 = Vector2D.zero);
		if (flag)
		{
			if (p4 == 1)
			{
				if (p5 < 0.0)
				{
					p3.IntersectionType = IntersectionTypes.Empty;
				}
				else
				{
					p3.IntersectionType = IntersectionTypes.Point;
					p3.Point0 = p1.Center + p5 * p1.Direction;
				}
			}
			else if (p6 < 0.0)
			{
				p3.IntersectionType = IntersectionTypes.Empty;
			}
			else if (p5 < 0.0)
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point0 = p1.Center + p6 * p1.Direction;
			}
			else
			{
				p3.IntersectionType = IntersectionTypes.Segment;
				p3.Point0 = p1.Center + p5 * p1.Direction;
				p3.Point1 = p1.Center + p6 * p1.Direction;
			}
		}
		else
		{
			p3.IntersectionType = IntersectionTypes.Empty;
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestRay2ConvexPolygon2(ref Ray2 p1, Polygon2 p2)
	{
		Edge2[] edges = p2.Edges;
		int num = edges.Length;
		for (int i = 0; i < num; i++)
		{
			Segment2 p3 = new Segment2(ref edges[i].Point0, ref edges[i].Point1);
			if (TestRay2Segment2(ref p1, ref p3))
			{
				return true;
			}
		}
		return false;
	}

	public static bool FindRay2ConvexPolygon2(ref Ray2 p1, Polygon2 p2, out Ray2ConvexPolygon2Intr p3)
	{
		Edge2[] edges = p2.Edges;
		int num = edges.Length;
		double num2 = 0.0;
		double num3 = double.PositiveInfinity;
		Vector2D direction = p1.Direction;
		for (int i = 0; i < num; i++)
		{
			Vector2D vector2D = edges[i].Point1 - edges[i].Point0;
			Vector2D p4 = new Vector2D(vector2D.y, 0.0 - vector2D.x);
			double num4 = p4.Dot(edges[i].Point0 - p1.Center);
			double num5 = p4.Dot(direction);
			if (System.Math.Abs(num5) < 1E-05)
			{
				if (num4 < 0.0)
				{
					p3 = default;
					return false;
				}
				continue;
			}
			double num6 = num4 / num5;
			if (num5 < 0.0)
			{
				if (num6 > num2)
				{
					num2 = num6;
					if (num2 > num3)
					{
						p3 = default;
						return false;
					}
				}
			}
			else if (num6 < num3)
			{
				num3 = num6;
				if (num3 < num2)
				{
					p3 = default;
					return false;
				}
			}
		}
		if (num3 - num2 > 1E-05)
		{
			p3.IntersectionType = IntersectionTypes.Segment;
			p3.Quantity = 2;
			p3.Point0 = p1.Center + num2 * direction;
			p3.Point1 = p1.Center + num3 * direction;
			p3.Parameter0 = num2;
			p3.Parameter1 = num3;
		}
		else
		{
			p3.IntersectionType = IntersectionTypes.Point;
			p3.Quantity = 1;
			p3.Point0 = p1.Center + num2 * direction;
			p3.Point1 = Vector2Dex.Zero;
			p3.Parameter0 = num2;
			p3.Parameter1 = 0.0;
		}
		return true;
	}

	public static bool TestRay2Polygon2(ref Ray2 p1, Polygon2 p2)
	{
		Edge2[] edges = p2.Edges;
		int num = edges.Length;
		for (int i = 0; i < num; i++)
		{
			Segment2 p3 = new Segment2(ref edges[i].Point0, ref edges[i].Point1);
			if (TestRay2Segment2(ref p1, ref p3))
			{
				return true;
			}
		}
		return false;
	}

	public static bool TestRay2Polygon2(ref Ray2 p1, Segment2[] p2)
	{
		int num = p2.Length;
		for (int i = 0; i < num; i++)
		{
			if (TestRay2Segment2(ref p1, ref p2[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool FindRay2Polygon2(ref Ray2 p1, Polygon2 p2, out Ray2Polygon2Intr p3)
	{
		Edge2[] edges = p2.Edges;
		int num = edges.Length;
		Ray2Segment2Intr ray2Segment2Intr = default;
		double num2 = double.PositiveInfinity;
		for (int i = 0; i < num; i++)
		{
			Segment2 p4 = new Segment2(edges[i].Point0, edges[i].Point1);
			if (FindRay2Segment2(ref p1, ref p4, out var p5) && p5.Parameter0 < num2)
			{
				if (p5.IntersectionType == IntersectionTypes.Segment)
				{
					num2 = p5.Parameter0;
					ray2Segment2Intr = p5;
				}
				else if (num2 - p5.Parameter0 > 1E-05)
				{
					num2 = p5.Parameter0;
					ray2Segment2Intr = p5;
				}
			}
		}
		if (num2 != double.PositiveInfinity)
		{
			p3.IntersectionType = ray2Segment2Intr.IntersectionType;
			p3.Point0 = ray2Segment2Intr.Point0;
			p3.Point1 = ray2Segment2Intr.Point1;
			p3.Parameter0 = ray2Segment2Intr.Parameter0;
			p3.Parameter1 = ray2Segment2Intr.Parameter1;
			return true;
		}
		p3 = default;
		return false;
	}

	public static bool FindRay2Polygon2(ref Ray2 p1, Segment2[] p2, out Ray2Polygon2Intr p3)
	{
		int num = p2.Length;
		Ray2Segment2Intr ray2Segment2Intr = default;
		double num2 = double.PositiveInfinity;
		for (int i = 0; i < num; i++)
		{
			if (FindRay2Segment2(ref p1, ref p2[i], out var p4) && p4.Parameter0 < num2)
			{
				if (p4.IntersectionType == IntersectionTypes.Segment)
				{
					num2 = p4.Parameter0;
					ray2Segment2Intr = p4;
				}
				else if (num2 - p4.Parameter0 > 1E-05)
				{
					num2 = p4.Parameter0;
					ray2Segment2Intr = p4;
				}
			}
		}
		if (num2 != double.PositiveInfinity)
		{
			p3.IntersectionType = ray2Segment2Intr.IntersectionType;
			p3.Point0 = ray2Segment2Intr.Point0;
			p3.Point1 = ray2Segment2Intr.Point1;
			p3.Parameter0 = ray2Segment2Intr.Parameter0;
			p3.Parameter1 = ray2Segment2Intr.Parameter1;
			return true;
		}
		p3 = default;
		return false;
	}

	private static IntersectionTypes Classify(ref Ray2 p1, ref Ray2 p2, out double p3, out double p4)
	{
		Vector2D p5 = p2.Center - p1.Center;
		p3 = (p4 = 0.0);
		double num = p1.Direction.DotPerp(p2.Direction);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = 1.0 / num;
			double num3 = p5.DotPerp(p2.Direction);
			p3 = num3 * num2;
			double num4 = p5.DotPerp(p1.Direction);
			p4 = num4 * num2;
			return IntersectionTypes.Point;
		}
		p5.Normalize();
		if (System.Math.Abs(p5.DotPerp(p2.Direction)) <= _dotThreshold)
		{
			p3 = Vector2D.Dot(p2.Center - p1.Center, p1.Direction);
			return IntersectionTypes.Ray;
		}
		return IntersectionTypes.Empty;
	}

	public static bool TestRay2Ray2(ref Ray2 p1, ref Ray2 p2, out IntersectionTypes p3)
	{
		p3 = Classify(ref p1, ref p2, out var p4, out var p5);
		if (p3 == IntersectionTypes.Point)
		{
			if (!(p4 >= 0.0 - _intervalThreshold) || !(p5 >= 0.0 - _intervalThreshold))
			{
				p3 = IntersectionTypes.Empty;
			}
		}
		else if (p3 == IntersectionTypes.Ray)
		{
			if (System.Math.Abs(p4) == 0.0)
			{
				if (Vector2D.Dot(p1.Direction, p2.Direction) < 0.0)
				{
					p3 = IntersectionTypes.Point;
				}
			}
			else if (p4 < 0.0 && Vector2D.Dot(p1.Direction, p2.Direction) < 0.0)
			{
				p3 = IntersectionTypes.Empty;
			}
		}
		return p3 != IntersectionTypes.Empty;
	}

	public static bool TestRay2Ray2(ref Ray2 p1, ref Ray2 p2)
	{
		IntersectionTypes p3;
		return TestRay2Ray2(ref p1, ref p2, out p3);
	}

	public static bool FindRay2Ray2(ref Ray2 p1, ref Ray2 p2, out Ray2Ray2Intr p3)
	{
		p3.IntersectionType = Classify(ref p1, ref p2, out var p4, out var p5);
		p3.Point = Vector2D.zero;
		p3.Parameter = 0.0;
		if (p3.IntersectionType == IntersectionTypes.Point)
		{
			if (p4 >= 0.0 - _intervalThreshold && p5 >= 0.0 - _intervalThreshold)
			{
				if (p4 < 0.0)
				{
					p4 = 0.0;
				}
				p3.Point = p1.Center + p4 * p1.Direction;
				p3.Parameter = p4;
			}
			else
			{
				p3.IntersectionType = IntersectionTypes.Empty;
			}
		}
		else if (p3.IntersectionType == IntersectionTypes.Ray)
		{
			if (System.Math.Abs(p4) == 0.0)
			{
				if (Vector2D.Dot(p1.Direction, p2.Direction) < 0.0)
				{
					p3.IntersectionType = IntersectionTypes.Point;
				}
				p3.Point = p2.Center;
			}
			else if (p4 < 0.0)
			{
				if (Vector2D.Dot(p1.Direction, p2.Direction) < 0.0)
				{
					p3.IntersectionType = IntersectionTypes.Empty;
				}
				else
				{
					p3.Point = p2.Center;
					p3.Parameter = p4;
				}
			}
			else
			{
				p3.Point = p2.Center;
				p3.Parameter = p4;
			}
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	private static IntersectionTypes Classify(ref Ray2 p1, ref Segment2 p2, out double p3, out double p4)
	{
		Vector2D p5 = p2.Center - p1.Center;
		p3 = (p4 = 0.0);
		double num = p1.Direction.DotPerp(p2.Direction);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = 1.0 / num;
			double num3 = p5.DotPerp(p2.Direction);
			p3 = num3 * num2;
			double num4 = p5.DotPerp(p1.Direction);
			p4 = num4 * num2;
			return IntersectionTypes.Point;
		}
		p5.Normalize();
		if (System.Math.Abs(p5.DotPerp(p2.Direction)) <= _dotThreshold)
		{
			p3 = Vector2D.Dot(p2.P0 - p1.Center, p1.Direction);
			p4 = Vector2D.Dot(p2.P1 - p1.Center, p1.Direction);
			if (p3 > p4)
			{
				double num5 = p3;
				p3 = p4;
				p4 = num5;
			}
			return IntersectionTypes.Segment;
		}
		return IntersectionTypes.Empty;
	}

	public static bool TestRay2Segment2(ref Ray2 p1, ref Segment2 p2, out IntersectionTypes p3)
	{
		p3 = Classify(ref p1, ref p2, out var p4, out var p5);
		if (p3 == IntersectionTypes.Point)
		{
			if (!(p4 >= 0.0 - _intervalThreshold) || !(System.Math.Abs(p5) <= p2.Extent + _intervalThreshold))
			{
				p3 = IntersectionTypes.Empty;
			}
		}
		else if (p3 == IntersectionTypes.Segment)
		{
			double p6;
			double p7;
			switch (FindSegment1Segment1(0.0, double.PositiveInfinity, p4, p5, out p6, out p7))
			{
			case 1:
				p3 = IntersectionTypes.Point;
				break;
			case 0:
				p3 = IntersectionTypes.Empty;
				break;
			}
		}
		return p3 != IntersectionTypes.Empty;
	}

	public static bool TestRay2Segment2(ref Ray2 p1, ref Segment2 p2)
	{
		IntersectionTypes p3;
		return TestRay2Segment2(ref p1, ref p2, out p3);
	}

	public static bool FindRay2Segment2(ref Ray2 p1, ref Segment2 p2, out Ray2Segment2Intr p3)
	{
		p3.IntersectionType = Classify(ref p1, ref p2, out var p4, out var p5);
		p3.Point0 = (p3.Point1 = Vector2D.zero);
		p3.Parameter0 = (p3.Parameter1 = 0.0);
		if (p3.IntersectionType == IntersectionTypes.Point)
		{
			if (p4 >= 0.0 - _intervalThreshold && System.Math.Abs(p5) <= p2.Extent)
			{
				p3.Point0 = p1.Center + p4 * p1.Direction;
				p3.Parameter0 = p4;
			}
			else
			{
				p3.IntersectionType = IntersectionTypes.Empty;
			}
		}
		else if (p3.IntersectionType == IntersectionTypes.Segment)
		{
			double p6;
			double p7;
			switch (FindSegment1Segment1(0.0, double.PositiveInfinity, p4, p5, out p6, out p7))
			{
			case 2:
				p3.Point0 = p1.Center + p6 * p1.Direction;
				p3.Point1 = p1.Center + p7 * p1.Direction;
				p3.Parameter0 = p6;
				p3.Parameter1 = p7;
				break;
			case 1:
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point0 = p1.Center + p6 * p1.Direction;
				p3.Parameter0 = p6;
				break;
			default:
				p3.IntersectionType = IntersectionTypes.Empty;
				break;
			}
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestRay2Triangle2(ref Ray2 p1, ref Triangle2 p2, out IntersectionTypes p3)
	{
		TriangleLineRelations(ref p1.Center, ref p1.Direction, ref p2, out var p4, out var p5, out var p6, out var p7, out var p8, out var p9, out var p10, out var p11, out var _);
		double p13;
		double p14;
		if (p10 == 3 || p11 == 3)
		{
			p3 = IntersectionTypes.Empty;
		}
		else if (GetInterval(ref p1.Center, ref p1.Direction, ref p2, p4, p5, p6, p7, p8, p9, out p13, out p14))
		{
			p3 = IntersectionTypes.Empty;
		}
		else
		{
			double p15;
			double p16;
			switch (FindSegment1Segment1(p13, p14, 0.0, double.PositiveInfinity, out p15, out p16))
			{
			case 2:
				p3 = IntersectionTypes.Segment;
				break;
			case 1:
				p3 = IntersectionTypes.Point;
				break;
			default:
				p3 = IntersectionTypes.Empty;
				break;
			}
		}
		return p3 != IntersectionTypes.Empty;
	}

	public static bool TestRay2Triangle2(ref Ray2 p1, ref Triangle2 p2)
	{
		IntersectionTypes p3;
		return TestRay2Triangle2(ref p1, ref p2, out p3);
	}

	public static bool FindRay2Triangle2(ref Ray2 p1, ref Triangle2 p2, out Ray2Triangle2Intr p3)
	{
		TriangleLineRelations(ref p1.Center, ref p1.Direction, ref p2, out var p4, out var p5, out var p6, out var p7, out var p8, out var p9, out var p10, out var p11, out var _);
		double p13;
		double p14;
		if (p10 == 3 || p11 == 3)
		{
			p3.IntersectionType = IntersectionTypes.Empty;
			p3.Quantity = 0;
			p3.Point0 = Vector2D.zero;
			p3.Point1 = Vector2D.zero;
		}
		else if (GetInterval(ref p1.Center, ref p1.Direction, ref p2, p4, p5, p6, p7, p8, p9, out p13, out p14))
		{
			p3.IntersectionType = IntersectionTypes.Empty;
			p3.Quantity = 0;
			p3.Point0 = Vector2D.zero;
			p3.Point1 = Vector2D.zero;
		}
		else
		{
			p3.Quantity = FindSegment1Segment1(p13, p14, 0.0, double.PositiveInfinity, out var p15, out var p16);
			if (p3.Quantity == 2)
			{
				p3.IntersectionType = IntersectionTypes.Segment;
				p3.Point0 = p1.Center + p15 * p1.Direction;
				p3.Point1 = p1.Center + p16 * p1.Direction;
			}
			else if (p3.Quantity == 1)
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point0 = p1.Center + p15 * p1.Direction;
				p3.Point1 = Vector2D.zero;
			}
			else
			{
				p3.IntersectionType = IntersectionTypes.Empty;
				p3.Point0 = Vector2D.zero;
				p3.Point1 = Vector2D.zero;
			}
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestSegment2AAB2(ref Segment2 p1, ref AAB2 p2)
	{
		p2.CalcCenterExtents(out var p3, out var p4);
		Vector2D p5 = p1.Center - p3;
		double num = System.Math.Abs(p1.Direction.x);
		double num2 = System.Math.Abs(p5.x);
		double num3 = p4.x + p1.Extent * num;
		if (num2 > num3)
		{
			return false;
		}
		double num4 = System.Math.Abs(p1.Direction.y);
		double num5 = System.Math.Abs(p5.y);
		num3 = p4.y + p1.Extent * num4;
		if (num5 > num3)
		{
			return false;
		}
		Vector2D p6 = p1.Direction.Perp();
		double num6 = System.Math.Abs(p6.Dot(p5));
		double num7 = System.Math.Abs(p6.x);
		double num8 = System.Math.Abs(p6.y);
		num3 = p4.x * num7 + p4.y * num8;
		return num6 <= num3;
	}

	public static bool FindSegment2AAB2(ref Segment2 p1, ref AAB2 p2, out Segment2AAB2Intr p3)
	{
		return DoClipping(0.0 - p1.Extent, p1.Extent, ref p1.Center, ref p1.Direction, ref p2, p6: true, out p3.Quantity, out p3.Point0, out p3.Point1, out p3.IntersectionType);
	}

	public static bool TestSegment2Box2(ref Segment2 p1, ref Box2 p2)
	{
		Vector2D vector2D = p1.Center - p2.Center;
		double num = System.Math.Abs(p1.Direction.Dot(p2.Axis0));
		double num2 = System.Math.Abs(vector2D.Dot(p2.Axis0));
		double num3 = p2.Extents.x + p1.Extent * num;
		if (num2 > num3)
		{
			return false;
		}
		double num4 = System.Math.Abs(p1.Direction.Dot(p2.Axis1));
		double num5 = System.Math.Abs(vector2D.Dot(p2.Axis1));
		num3 = p2.Extents.y + p1.Extent * num4;
		if (num5 > num3)
		{
			return false;
		}
		Vector2D p3 = p1.Direction.Perp();
		double num6 = System.Math.Abs(p3.Dot(vector2D));
		double num7 = System.Math.Abs(p3.Dot(p2.Axis0));
		double num8 = System.Math.Abs(p3.Dot(p2.Axis1));
		num3 = p2.Extents.x * num7 + p2.Extents.y * num8;
		return num6 <= num3;
	}

	public static bool FindSegment2Box2(ref Segment2 p1, ref Box2 p2, out Segment2Box2Intr p3)
	{
		return DoClipping(0.0 - p1.Extent, p1.Extent, ref p1.Center, ref p1.Direction, ref p2, p6: true, out p3.Quantity, out p3.Point0, out p3.Point1, out p3.IntersectionType);
	}

	public static bool TestSegment2Circle2(ref Segment2 p1, ref Circle2 p2)
	{
		Vector2D p3 = p1.Center - p2.Center;
		double num = p3.sqrMagnitude - p2.Radius * p2.Radius;
		if (num <= 1E-05)
		{
			return true;
		}
		double num2 = Vector2D.Dot(p1.Direction, p3);
		if (num2 * num2 - num < -1E-05)
		{
			return false;
		}
		double num3 = System.Math.Abs(num2);
		if (!(p1.Extent * (p1.Extent - 2.0 * num3) + num <= 1E-05))
		{
			return num3 <= p1.Extent;
		}
		return true;
	}

	public static bool FindSegment2Circle2(ref Segment2 p1, ref Circle2 p2, out Segment2Circle2Intr p3)
	{
		bool flag = Find(ref p1.Center, ref p1.Direction, ref p2.Center, p2.Radius, out var p4, out var p5, out var p6);
		p3.Point0 = (p3.Point1 = Vector2D.zero);
		if (flag)
		{
			if (p4 == 1)
			{
				if (System.Math.Abs(p5) > p1.Extent + 1E-05)
				{
					p3.IntersectionType = IntersectionTypes.Empty;
				}
				else
				{
					p3.IntersectionType = IntersectionTypes.Point;
					p3.Point0 = p1.Center + p5 * p1.Direction;
				}
			}
			else
			{
				double num = p1.Extent + 1E-05;
				if (p6 < 0.0 - num || p5 > num)
				{
					p3.IntersectionType = IntersectionTypes.Empty;
				}
				else
				{
					if (p6 <= num)
					{
						if (p5 < 0.0 - num)
						{
							p4 = 1;
							p5 = p6;
						}
					}
					else
					{
						p4 = ((p5 >= 0.0 - num) ? 1 : 0);
					}
					switch (p4)
					{
					default:
						p3.IntersectionType = IntersectionTypes.Empty;
						break;
					case 1:
						p3.IntersectionType = IntersectionTypes.Point;
						p3.Point0 = p1.Center + p5 * p1.Direction;
						break;
					case 2:
						p3.IntersectionType = IntersectionTypes.Segment;
						p3.Point0 = p1.Center + p5 * p1.Direction;
						p3.Point1 = p1.Center + p6 * p1.Direction;
						break;
					}
				}
			}
		}
		else
		{
			p3.IntersectionType = IntersectionTypes.Empty;
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestSegment2ConvexPolygon2(ref Segment2 p1, Polygon2 p2)
	{
		Segment2ConvexPolygon2Intr p3;
		return FindSegment2ConvexPolygon2(ref p1, p2, out p3);
	}

	public static bool FindSegment2ConvexPolygon2(ref Segment2 p1, Polygon2 p2, out Segment2ConvexPolygon2Intr p3)
	{
		Edge2[] edges = p2.Edges;
		int num = edges.Length;
		double num2 = 0.0;
		double num3 = 1.0;
		Vector2D vector2D = p1.P1 - p1.P0;
		for (int i = 0; i < num; i++)
		{
			Vector2D vector2D2 = edges[i].Point1 - edges[i].Point0;
			Vector2D p4 = new Vector2D(vector2D2.y, 0.0 - vector2D2.x);
			double num4 = p4.Dot(edges[i].Point0 - p1.P0);
			double num5 = p4.Dot(vector2D);
			if (System.Math.Abs(num5) < 1E-05)
			{
				if (num4 < 0.0)
				{
					p3 = default;
					return false;
				}
				continue;
			}
			double num6 = num4 / num5;
			if (num5 < 0.0)
			{
				if (num6 > num2)
				{
					num2 = num6;
					if (num2 > num3)
					{
						p3 = default;
						return false;
					}
				}
			}
			else if (num6 < num3)
			{
				num3 = num6;
				if (num3 < num2)
				{
					p3 = default;
					return false;
				}
			}
		}
		if (num3 - num2 > 1E-05)
		{
			p3.IntersectionType = IntersectionTypes.Segment;
			p3.Quantity = 2;
			p3.Point0 = p1.P0 + num2 * vector2D;
			p3.Point1 = p1.P0 + num3 * vector2D;
			p3.Parameter0 = num2;
			p3.Parameter1 = num3;
		}
		else
		{
			p3.IntersectionType = IntersectionTypes.Point;
			p3.Quantity = 1;
			p3.Point0 = p1.P0 + num2 * vector2D;
			p3.Point1 = Vector2Dex.Zero;
			p3.Parameter0 = num2;
			p3.Parameter1 = 0.0;
		}
		return true;
	}

	private static IntersectionTypes Classify(ref Segment2 p1, ref Segment2 p2, out double p3, out double p4)
	{
		Vector2D p5 = p2.Center - p1.Center;
		p3 = (p4 = 0.0);
		double num = p1.Direction.DotPerp(p2.Direction);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = 1.0 / num;
			double num3 = p5.DotPerp(p2.Direction);
			p3 = num3 * num2;
			double num4 = p5.DotPerp(p1.Direction);
			p4 = num4 * num2;
			return IntersectionTypes.Point;
		}
		p5.Normalize();
		if (System.Math.Abs(p5.DotPerp(p2.Direction)) <= _dotThreshold)
		{
			p3 = Vector2D.Dot(p2.P0 - p1.Center, p1.Direction);
			p4 = Vector2D.Dot(p2.P1 - p1.Center, p1.Direction);
			if (p3 > p4)
			{
				double num5 = p3;
				p3 = p4;
				p4 = num5;
			}
			return IntersectionTypes.Segment;
		}
		return IntersectionTypes.Empty;
	}

	public static bool TestSegment2Segment2(ref Segment2 p1, ref Segment2 p2, out IntersectionTypes p3)
	{
		p3 = Classify(ref p1, ref p2, out var p4, out var p5);
		if (p3 == IntersectionTypes.Point)
		{
			if (!(System.Math.Abs(p4) <= p1.Extent + _intervalThreshold) || !(System.Math.Abs(p5) <= p2.Extent + _intervalThreshold))
			{
				p3 = IntersectionTypes.Empty;
			}
		}
		else if (p3 == IntersectionTypes.Segment)
		{
			double p6;
			double p7;
			switch (FindSegment1Segment1(0.0 - p1.Extent, p1.Extent, p4, p5, out p6, out p7))
			{
			case 1:
				p3 = IntersectionTypes.Point;
				break;
			case 0:
				p3 = IntersectionTypes.Empty;
				break;
			}
		}
		return p3 != IntersectionTypes.Empty;
	}

	public static bool TestSegment2Segment2(ref Segment2 p1, ref Segment2 p2)
	{
		IntersectionTypes p3;
		return TestSegment2Segment2(ref p1, ref p2, out p3);
	}

	public static bool FindSegment2Segment2(ref Segment2 p1, ref Segment2 p2, out Segment2Segment2Intr p3)
	{
		p3.IntersectionType = Classify(ref p1, ref p2, out var p4, out var p5);
		p3.Point0 = (p3.Point1 = Vector2D.zero);
		p3.Parameter0 = (p3.Parameter1 = 0.0);
		if (p3.IntersectionType == IntersectionTypes.Point)
		{
			if (System.Math.Abs(p4) <= p1.Extent + _intervalThreshold && System.Math.Abs(p5) <= p2.Extent + _intervalThreshold)
			{
				p3.Point0 = p1.Center + p4 * p1.Direction;
				p3.Parameter0 = p4 / (p1.Extent * 2.0) + 0.5;
			}
			else
			{
				p3.IntersectionType = IntersectionTypes.Empty;
			}
		}
		else if (p3.IntersectionType == IntersectionTypes.Segment)
		{
			double p6;
			double p7;
			switch (FindSegment1Segment1(0.0 - p1.Extent, p1.Extent, p4, p5, out p6, out p7))
			{
			case 2:
			{
				p3.Point0 = p1.Center + p6 * p1.Direction;
				p3.Point1 = p1.Center + p7 * p1.Direction;
				double num2 = p1.Extent * 2.0;
				p3.Parameter0 = p6 / num2 + 0.5;
				p3.Parameter1 = p7 / num2 + 0.5;
				break;
			}
			case 1:
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point0 = p1.Center + p6 * p1.Direction;
				double num = p1.Extent * 2.0;
				p3.Parameter0 = p6 / num + 0.5;
				break;
			}
			default:
				p3.IntersectionType = IntersectionTypes.Empty;
				break;
			}
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestSegment2Triangle2(ref Segment2 p1, ref Triangle2 p2, out IntersectionTypes p3)
	{
		TriangleLineRelations(ref p1.Center, ref p1.Direction, ref p2, out var p4, out var p5, out var p6, out var p7, out var p8, out var p9, out var p10, out var p11, out var _);
		double p13;
		double p14;
		if (p10 == 3 || p11 == 3)
		{
			p3 = IntersectionTypes.Empty;
		}
		else if (GetInterval(ref p1.Center, ref p1.Direction, ref p2, p4, p5, p6, p7, p8, p9, out p13, out p14))
		{
			p3 = IntersectionTypes.Empty;
		}
		else
		{
			double p15;
			double p16;
			switch (FindSegment1Segment1(p13, p14, 0.0 - p1.Extent, p1.Extent, out p15, out p16))
			{
			case 2:
				p3 = IntersectionTypes.Segment;
				break;
			case 1:
				p3 = IntersectionTypes.Point;
				break;
			default:
				p3 = IntersectionTypes.Empty;
				break;
			}
		}
		return p3 != IntersectionTypes.Empty;
	}

	public static bool TestSegment2Triangle2(ref Segment2 p1, ref Triangle2 p2)
	{
		IntersectionTypes p3;
		return TestSegment2Triangle2(ref p1, ref p2, out p3);
	}

	public static bool FindSegment2Triangle2(ref Segment2 p1, ref Triangle2 p2, out Segment2Triangle2Intr p3)
	{
		TriangleLineRelations(ref p1.Center, ref p1.Direction, ref p2, out var p4, out var p5, out var p6, out var p7, out var p8, out var p9, out var p10, out var p11, out var _);
		double p13;
		double p14;
		if (p10 == 3 || p11 == 3)
		{
			p3.IntersectionType = IntersectionTypes.Empty;
			p3.Quantity = 0;
			p3.Point0 = Vector2D.zero;
			p3.Point1 = Vector2D.zero;
		}
		else if (GetInterval(ref p1.Center, ref p1.Direction, ref p2, p4, p5, p6, p7, p8, p9, out p13, out p14))
		{
			p3.IntersectionType = IntersectionTypes.Empty;
			p3.Quantity = 0;
			p3.Point0 = Vector2D.zero;
			p3.Point1 = Vector2D.zero;
		}
		else
		{
			p3.Quantity = FindSegment1Segment1(p13, p14, 0.0 - p1.Extent, p1.Extent, out var p15, out var p16);
			if (p3.Quantity == 2)
			{
				p3.IntersectionType = IntersectionTypes.Segment;
				p3.Point0 = p1.Center + p15 * p1.Direction;
				p3.Point1 = p1.Center + p16 * p1.Direction;
			}
			else if (p3.Quantity == 1)
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point0 = p1.Center + p15 * p1.Direction;
				p3.Point1 = Vector3D.zero;
			}
			else
			{
				p3.IntersectionType = IntersectionTypes.Empty;
				p3.Point0 = Vector2D.zero;
				p3.Point1 = Vector2D.zero;
			}
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	private static int WhichSide(ref Triangle2 p1, ref Vector2D p2, ref Vector2D p3)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		double num4 = p3.Dot(p1.V0 - p2);
		if (num4 > 1E-05)
		{
			num++;
		}
		else if (num4 < -1E-05)
		{
			num2++;
		}
		else
		{
			num3++;
		}
		if (num > 0 && num2 > 0)
		{
			return 0;
		}
		num4 = p3.Dot(p1.V1 - p2);
		if (num4 > 1E-05)
		{
			num++;
		}
		else if (num4 < -1E-05)
		{
			num2++;
		}
		else
		{
			num3++;
		}
		if (num > 0 && num2 > 0)
		{
			return 0;
		}
		num4 = p3.Dot(p1.V2 - p2);
		if (num4 > 1E-05)
		{
			num++;
		}
		else if (num4 < -1E-05)
		{
			num2++;
		}
		else
		{
			num3++;
		}
		if (num > 0 && num2 > 0)
		{
			return 0;
		}
		if (num3 != 0)
		{
			return 0;
		}
		if (num <= 0)
		{
			return -1;
		}
		return 1;
	}

	private static void ClipConvexPolygonAgainstLine(ref Vector2D p1, ref Vector2D p2, ref int p3, ref Triangle2Triangle2Intr p4)
	{
		Vector2D p5 = new Vector2D(p1.y - p2.y, p2.x - p1.x);
		double num = p5.Dot(p1);
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = -1;
		Float6 @float = default;
		for (int i = 0; i < p3; i++)
		{
			double num6 = p5.Dot(p4[i]) - num;
			if (num6 > 1E-05)
			{
				num2++;
				if (num5 < 0)
				{
					num5 = i;
				}
			}
			else if (num6 < -1E-05)
			{
				num3++;
			}
			else
			{
				num6 = 0.0;
				num4++;
			}
			@float[i] = num6;
		}
		if (num2 > 0)
		{
			if (num3 <= 0)
			{
				return;
			}
			Triangle2Triangle2Intr triangle2Triangle2Intr = default;
			int num7 = 0;
			if (num5 > 0)
			{
				int num8 = num5;
				int p6 = num8 - 1;
				double num9 = @float[num8] / (@float[num8] - @float[p6]);
				triangle2Triangle2Intr[num7++] = p4[num8] + num9 * (p4[p6] - p4[num8]);
				while (num8 < p3 && @float[num8] > 0.0)
				{
					triangle2Triangle2Intr[num7++] = p4[num8++];
				}
				if (num8 < p3)
				{
					p6 = num8 - 1;
				}
				else
				{
					num8 = 0;
					p6 = p3 - 1;
				}
				num9 = @float[num8] / (@float[num8] - @float[p6]);
				triangle2Triangle2Intr[num7++] = p4[num8] + num9 * (p4[p6] - p4[num8]);
			}
			else
			{
				int num8 = 0;
				while (num8 < p3 && @float[num8] > 0.0)
				{
					triangle2Triangle2Intr[num7++] = p4[num8++];
				}
				int p6 = num8 - 1;
				double num10 = @float[num8] / (@float[num8] - @float[p6]);
				triangle2Triangle2Intr[num7++] = p4[num8] + num10 * (p4[p6] - p4[num8]);
				for (; num8 < p3 && @float[num8] <= 0.0; num8++)
				{
				}
				if (num8 < p3)
				{
					p6 = num8 - 1;
					num10 = @float[num8] / (@float[num8] - @float[p6]);
					triangle2Triangle2Intr[num7++] = p4[num8] + num10 * (p4[p6] - p4[num8]);
					while (num8 < p3 && @float[num8] > 0.0)
					{
						triangle2Triangle2Intr[num7++] = p4[num8++];
					}
				}
				else
				{
					p6 = p3 - 1;
					num10 = @float[0] / (@float[0] - @float[p6]);
					triangle2Triangle2Intr[num7++] = p4[0] + num10 * (p4[p6] - p4[0]);
				}
			}
			p3 = num7;
			p4 = triangle2Triangle2Intr;
			return;
		}
		if (num4 == 0)
		{
			p3 = 0;
			return;
		}
		int num11 = ((System.Math.Abs(p5.y) > System.Math.Abs(p5.x)) ? 1 : 0);
		double num12 = double.PositiveInfinity;
		double num13 = double.NegativeInfinity;
		double p7;
		double p8;
		if (num11 == 0)
		{
			for (int j = 0; j < p3; j++)
			{
				if (@float[j] == 0.0)
				{
					double y = p4[j].y;
					if (y > num13)
					{
						num13 = y;
					}
					if (y < num12)
					{
						num12 = y;
					}
				}
			}
			if (p1.y < p2.y)
			{
				p7 = p1.y;
				p8 = p2.y;
			}
			else
			{
				p7 = p2.y;
				p8 = p1.y;
			}
		}
		else
		{
			for (int k = 0; k < p3; k++)
			{
				if (@float[k] == 0.0)
				{
					double x = p4[k].x;
					if (x > num13)
					{
						num13 = x;
					}
					if (x < num12)
					{
						num12 = x;
					}
				}
			}
			if (p1.x < p2.x)
			{
				p7 = p1.x;
				p8 = p2.x;
			}
			else
			{
				p7 = p2.x;
				p8 = p1.x;
			}
		}
		int num14 = FindSegment1Segment1(num12, num13, p7, p8, out var p9, out var p10);
		if (num14 > 0)
		{
			if (num11 == 0)
			{
				p4.Point0 = new Vector2D((num - p5.y * p9) / p5.x, p9);
				if (num14 == 2)
				{
					p4.Point1 = new Vector2D((num - p5.y * p10) / p5.x, p10);
				}
			}
			else
			{
				p4.Point0 = new Vector2D(p9, (num - p5.x * p9) / p5.y);
				if (num14 == 2)
				{
					p4.Point1 = new Vector2D(p10, (num - p5.x * p10) / p5.y);
				}
			}
			p4.IntersectionType = ((num14 == 1) ? IntersectionTypes.Point : IntersectionTypes.Segment);
			p4.Quantity = num14;
			p3 = -1;
		}
		else
		{
			p3 = 0;
		}
	}

	public static bool TestTriangle2Triangle2(ref Triangle2 p1, ref Triangle2 p2)
	{
		Vector2D p3 = default;
		Vector2D vector2D = default;
		Vector2D vector2D2 = default;
		vector2D = p1.V0;
		vector2D2 = p1.V1;
		p3.x = vector2D2.y - vector2D.y;
		p3.y = vector2D.x - vector2D2.x;
		if (WhichSide(ref p2, ref vector2D, ref p3) > 0)
		{
			return false;
		}
		vector2D = p1.V1;
		vector2D2 = p1.V2;
		p3.x = vector2D2.y - vector2D.y;
		p3.y = vector2D.x - vector2D2.x;
		if (WhichSide(ref p2, ref vector2D, ref p3) > 0)
		{
			return false;
		}
		vector2D = p1.V2;
		vector2D2 = p1.V0;
		p3.x = vector2D2.y - vector2D.y;
		p3.y = vector2D.x - vector2D2.x;
		if (WhichSide(ref p2, ref vector2D, ref p3) > 0)
		{
			return false;
		}
		vector2D = p2.V0;
		vector2D2 = p2.V1;
		p3.x = vector2D2.y - vector2D.y;
		p3.y = vector2D.x - vector2D2.x;
		if (WhichSide(ref p1, ref vector2D, ref p3) > 0)
		{
			return false;
		}
		vector2D = p2.V1;
		vector2D2 = p2.V2;
		p3.x = vector2D2.y - vector2D.y;
		p3.y = vector2D.x - vector2D2.x;
		if (WhichSide(ref p1, ref vector2D, ref p3) > 0)
		{
			return false;
		}
		vector2D = p2.V2;
		vector2D2 = p2.V0;
		p3.x = vector2D2.y - vector2D.y;
		p3.y = vector2D.x - vector2D2.x;
		if (WhichSide(ref p1, ref vector2D, ref p3) > 0)
		{
			return false;
		}
		return true;
	}

	public static bool FindTriangle2Triangle2(ref Triangle2 p1, ref Triangle2 p2, out Triangle2Triangle2Intr p3)
	{
		p3 = default;
		p3.Point0 = p2.V0;
		p3.Point1 = p2.V1;
		p3.Point2 = p2.V2;
		int p4 = 3;
		ClipConvexPolygonAgainstLine(ref p1.V2, ref p1.V0, ref p4, ref p3);
		if (p4 == 0)
		{
			return false;
		}
		if (p4 < 0)
		{
			return true;
		}
		ClipConvexPolygonAgainstLine(ref p1.V0, ref p1.V1, ref p4, ref p3);
		if (p4 == 0)
		{
			return false;
		}
		if (p4 < 0)
		{
			return true;
		}
		ClipConvexPolygonAgainstLine(ref p1.V1, ref p1.V2, ref p4, ref p3);
		if (p4 == 0)
		{
			return false;
		}
		if (p4 < 0)
		{
			return true;
		}
		p3.IntersectionType = IntersectionTypes.Polygon;
		p3.Quantity = p4;
		return true;
	}

	public static bool TestAAB3AAB3(ref AAB3 p1, ref AAB3 p2)
	{
		if (p1.Max.x < p2.Min.x || p1.Min.x > p2.Max.x)
		{
			return false;
		}
		if (p1.Max.y < p2.Min.y || p1.Min.y > p2.Max.y)
		{
			return false;
		}
		if (p1.Max.z < p2.Min.z || p1.Min.z > p2.Max.z)
		{
			return false;
		}
		return true;
	}

	public static bool FindAAB3AAB3(ref AAB3 p1, ref AAB3 p2, out AAB3 p3)
	{
		p3 = default;
		if (p1.Max.x < p2.Min.x || p1.Min.x > p2.Max.x)
		{
			return false;
		}
		if (p1.Max.y < p2.Min.y || p1.Min.y > p2.Max.y)
		{
			return false;
		}
		if (p1.Max.z < p2.Min.z || p1.Min.z > p2.Max.z)
		{
			return false;
		}
		p3.Max.x = ((p1.Max.x <= p2.Max.x) ? p1.Max.x : p2.Max.x);
		p3.Min.x = ((p1.Min.x <= p2.Min.x) ? p2.Min.x : p1.Min.x);
		p3.Max.y = ((p1.Max.y <= p2.Max.y) ? p1.Max.y : p2.Max.y);
		p3.Min.y = ((p1.Min.y <= p2.Min.y) ? p2.Min.y : p1.Min.y);
		p3.Max.z = ((p1.Max.z <= p2.Max.z) ? p1.Max.z : p2.Max.z);
		p3.Min.z = ((p1.Min.z <= p2.Min.z) ? p2.Min.z : p1.Min.z);
		return true;
	}

	public static bool TestAAB3AAB3OverlapX(ref AAB3 p1, ref AAB3 p2)
	{
		if (p1.Max.x >= p2.Min.x)
		{
			return p1.Min.x <= p2.Max.x;
		}
		return false;
	}

	public static bool TestAAB3AAB3OverlapY(ref AAB3 p1, ref AAB3 p2)
	{
		if (p1.Max.y >= p2.Min.y)
		{
			return p1.Min.y <= p2.Max.y;
		}
		return false;
	}

	public static bool TestAAB3AAB3OverlapZ(ref AAB3 p1, ref AAB3 p2)
	{
		if (p1.Max.z >= p2.Min.z)
		{
			return p1.Min.z <= p2.Max.z;
		}
		return false;
	}

	public static bool TestAAB3Sphere3(ref AAB3 p1, ref Sphere3 p2)
	{
		double num = 0.0;
		double x = p2.Center.x;
		if (x < p1.Min.x)
		{
			double num2 = x - p1.Min.x;
			num += num2 * num2;
		}
		else if (x > p1.Max.x)
		{
			double num2 = x - p1.Max.x;
			num += num2 * num2;
		}
		x = p2.Center.y;
		if (x < p1.Min.y)
		{
			double num2 = x - p1.Min.y;
			num += num2 * num2;
		}
		else if (x > p1.Max.y)
		{
			double num2 = x - p1.Max.y;
			num += num2 * num2;
		}
		x = p2.Center.z;
		if (x < p1.Min.z)
		{
			double num2 = x - p1.Min.z;
			num += num2 * num2;
		}
		else if (x > p1.Max.z)
		{
			double num2 = x - p1.Max.z;
			num += num2 * num2;
		}
		return num <= p2.Radius * p2.Radius;
	}

	public static bool TestBox3Box3(ref Box3 p1, ref Box3 p2)
	{
		double num = 0.99999;
		bool flag = false;
		Vector3D axis = p1.Axis0;
		Vector3D axis2 = p1.Axis1;
		Vector3D axis3 = p1.Axis2;
		Vector3D axis4 = p2.Axis0;
		Vector3D axis5 = p2.Axis1;
		Vector3D axis6 = p2.Axis2;
		double x = p1.Extents.x;
		double y = p1.Extents.y;
		double z = p1.Extents.z;
		double x2 = p2.Extents.x;
		double y2 = p2.Extents.y;
		double z2 = p2.Extents.z;
		Vector3D p3 = p2.Center - p1.Center;
		double num2 = axis.Dot(axis4);
		double num3 = System.Math.Abs(num2);
		if (num3 > num)
		{
			flag = true;
		}
		double num4 = axis.Dot(axis5);
		double num5 = System.Math.Abs(num4);
		if (num5 > num)
		{
			flag = true;
		}
		double num6 = axis.Dot(axis6);
		double num7 = System.Math.Abs(num6);
		if (num7 > num)
		{
			flag = true;
		}
		double num8 = axis.Dot(p3);
		double num9 = System.Math.Abs(num8);
		double num10 = x2 * num3 + y2 * num5 + z2 * num7;
		double num11 = x + num10;
		if (num9 > num11)
		{
			return false;
		}
		double num12 = axis2.Dot(axis4);
		double num13 = System.Math.Abs(num12);
		if (num13 > num)
		{
			flag = true;
		}
		double num14 = axis2.Dot(axis5);
		double num15 = System.Math.Abs(num14);
		if (num15 > num)
		{
			flag = true;
		}
		double num16 = axis2.Dot(axis6);
		double num17 = System.Math.Abs(num16);
		if (num17 > num)
		{
			flag = true;
		}
		double num18 = axis2.Dot(p3);
		double num19 = System.Math.Abs(num18);
		num10 = x2 * num13 + y2 * num15 + z2 * num17;
		num11 = y + num10;
		if (num19 > num11)
		{
			return false;
		}
		double num20 = axis3.Dot(axis4);
		double num21 = System.Math.Abs(num20);
		if (num21 > num)
		{
			flag = true;
		}
		double num22 = axis3.Dot(axis5);
		double num23 = System.Math.Abs(num22);
		if (num23 > num)
		{
			flag = true;
		}
		double num24 = axis3.Dot(axis6);
		double num25 = System.Math.Abs(num24);
		if (num25 > num)
		{
			flag = true;
		}
		double num26 = axis3.Dot(p3);
		double num27 = System.Math.Abs(num26);
		num10 = x2 * num21 + y2 * num23 + z2 * num25;
		num11 = z + num10;
		if (num27 > num11)
		{
			return false;
		}
		double num28 = System.Math.Abs(axis4.Dot(p3));
		num11 = x * num3 + y * num13 + z * num21 + x2;
		if (num28 > num11)
		{
			return false;
		}
		double num29 = System.Math.Abs(axis5.Dot(p3));
		num11 = x * num5 + y * num15 + z * num23 + y2;
		if (num29 > num11)
		{
			return false;
		}
		double num30 = System.Math.Abs(axis6.Dot(p3));
		num11 = x * num7 + y * num17 + z * num25 + z2;
		if (num30 > num11)
		{
			return false;
		}
		if (flag)
		{
			return true;
		}
		double num31 = System.Math.Abs(num26 * num12 - num18 * num20);
		double num32 = y * num21 + z * num13;
		num10 = y2 * num7 + z2 * num5;
		num11 = num32 + num10;
		if (num31 > num11)
		{
			return false;
		}
		double num33 = System.Math.Abs(num26 * num14 - num18 * num22);
		double num34 = y * num23 + z * num15;
		num10 = x2 * num7 + z2 * num3;
		num11 = num34 + num10;
		if (num33 > num11)
		{
			return false;
		}
		double num35 = System.Math.Abs(num26 * num16 - num18 * num24);
		double num36 = y * num25 + z * num17;
		num10 = x2 * num5 + y2 * num3;
		num11 = num36 + num10;
		if (num35 > num11)
		{
			return false;
		}
		double num37 = System.Math.Abs(num8 * num20 - num26 * num2);
		double num38 = x * num21 + z * num3;
		num10 = y2 * num17 + z2 * num15;
		num11 = num38 + num10;
		if (num37 > num11)
		{
			return false;
		}
		double num39 = System.Math.Abs(num8 * num22 - num26 * num4);
		double num40 = x * num23 + z * num5;
		num10 = x2 * num17 + z2 * num13;
		num11 = num40 + num10;
		if (num39 > num11)
		{
			return false;
		}
		double num41 = System.Math.Abs(num8 * num24 - num26 * num6);
		double num42 = x * num25 + z * num7;
		num10 = x2 * num15 + y2 * num13;
		num11 = num42 + num10;
		if (num41 > num11)
		{
			return false;
		}
		double num43 = System.Math.Abs(num18 * num2 - num8 * num12);
		double num44 = x * num13 + y * num3;
		num10 = y2 * num25 + z2 * num23;
		num11 = num44 + num10;
		if (num43 > num11)
		{
			return false;
		}
		double num45 = System.Math.Abs(num18 * num4 - num8 * num14);
		double num46 = x * num15 + y * num5;
		num10 = x2 * num25 + z2 * num21;
		num11 = num46 + num10;
		if (num45 > num11)
		{
			return false;
		}
		double num47 = System.Math.Abs(num18 * num6 - num8 * num16);
		double num48 = x * num17 + y * num7;
		num10 = x2 * num23 + y2 * num21;
		num11 = num48 + num10;
		if (num47 > num11)
		{
			return false;
		}
		return true;
	}

	public static bool TestBox3Capsule3(ref Box3 p1, ref Capsule3 p2)
	{
		return Distance.Segment3Box3(ref p2.Segment, ref p1) <= p2.Radius;
	}

	public static bool TestBox3Sphere3(ref Box3 p1, ref Sphere3 p2)
	{
		double num = 0.0;
		Vector3D p3 = p2.Center - p1.Center;
		double num2 = p3.Dot(p1.Axis0);
		double x = p1.Extents.x;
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
		num2 = p3.Dot(p1.Axis1);
		x = p1.Extents.y;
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
		num2 = p3.Dot(p1.Axis2);
		x = p1.Extents.z;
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
		return num <= p2.Radius * p2.Radius;
	}

	public static bool TestCapsule3Capsule3(ref Capsule3 p1, ref Capsule3 p2)
	{
		double num = p1.Radius + p2.Radius;
		return Distance.SqrSegment3Segment3(ref p1.Segment, ref p2.Segment) <= num * num;
	}

	public static bool TestCapsule3Capsule3(ref Capsule3 p1, ref Capsule3 p2, out ContactInfo p3)
	{
		double num = p1.Radius + p2.Radius;
		double num2 = Distance.SqrSegment3Segment3(ref p1.Segment, ref p2.Segment, out var p4, out var p5);
		if (num2 <= num * num)
		{
			if (num2 > 1E-05)
			{
				double num3 = System.Math.Sqrt(num2);
				p3.Normal = (p4 - p5) / num3;
				p3.Point = p5 + p3.Normal * p2.Radius;
				p3.Depth = p1.Radius + p2.Radius - num3;
			}
			else
			{
				double num4 = Distance.SqrPoint3Segment3(ref p1.Segment.Center, ref p2.Segment, out var p6);
				if (num4 > 1E-05)
				{
					double num5 = System.Math.Sqrt(num4);
					p3.Normal = (p1.Segment.Center - p6) / num5;
					p3.Point = p5 + p3.Normal * p2.Radius;
				}
				else
				{
					p3.Normal = new Vector3D(1.0, 0.0, 0.0);
					p3.Point = p5;
				}
				p3.Depth = p1.Radius + p2.Radius;
			}
			return true;
		}
		p3.Point = (p3.Normal = Vector3D.zero);
		p3.Depth = 0.0;
		return false;
	}

	private static bool DoClipping(double p1, double p2, ref Vector3D p3, ref Vector3D p4, ref AAB3 p5, bool p6, out int p7, out Vector3D p8, out Vector3D p9, out IntersectionTypes p10)
	{
		p5.CalcCenterExtents(out var p11, out var p12);
		Vector3D vector3D = new Vector3D(p3.x - p11.x, p3.y - p11.y, p3.z - p11.z);
		double num = p1;
		double num2 = p2;
		if (Clip(p4.x, 0.0 - vector3D.x - p12.x, ref p1, ref p2) && Clip(0.0 - p4.x, vector3D.x - p12.x, ref p1, ref p2) && Clip(p4.y, 0.0 - vector3D.y - p12.y, ref p1, ref p2) && Clip(0.0 - p4.y, vector3D.y - p12.y, ref p1, ref p2) && Clip(p4.z, 0.0 - vector3D.z - p12.z, ref p1, ref p2) && Clip(0.0 - p4.z, vector3D.z - p12.z, ref p1, ref p2) && (p6 || p1 != num || p2 != num2))
		{
			if (p2 > p1)
			{
				p10 = IntersectionTypes.Segment;
				p7 = 2;
				p8 = p3 + p1 * p4;
				p9 = p3 + p2 * p4;
			}
			else
			{
				p10 = IntersectionTypes.Point;
				p7 = 1;
				p8 = p3 + p1 * p4;
				p9 = Vector3Dex.Zero;
			}
		}
		else
		{
			p10 = IntersectionTypes.Empty;
			p7 = 0;
			p8 = Vector3Dex.Zero;
			p9 = Vector3Dex.Zero;
		}
		return p10 != IntersectionTypes.Empty;
	}

	public static bool TestLine3AAB3(ref Line3 p1, ref AAB3 p2)
	{
		p2.CalcCenterExtents(out var p3, out var p4);
		Vector3D p5 = p1.Center - p3;
		Vector3D vector3D = p1.Direction.Cross(p5);
		double num = System.Math.Abs(p1.Direction.y);
		double num2 = System.Math.Abs(p1.Direction.z);
		double num3 = System.Math.Abs(vector3D.x);
		double num4 = p4.y * num2 + p4.z * num;
		if (num3 > num4)
		{
			return false;
		}
		double num5 = System.Math.Abs(p1.Direction.x);
		double num6 = System.Math.Abs(vector3D.y);
		num4 = p4.x * num2 + p4.z * num5;
		if (num6 > num4)
		{
			return false;
		}
		double num7 = System.Math.Abs(vector3D.z);
		num4 = p4.x * num + p4.y * num5;
		if (num7 > num4)
		{
			return false;
		}
		return true;
	}

	public static bool FindLine3AAB3(ref Line3 p1, ref AAB3 p2, out Line3AAB3Intr p3)
	{
		return DoClipping(double.NegativeInfinity, double.PositiveInfinity, ref p1.Center, ref p1.Direction, ref p2, p6: true, out p3.Quantity, out p3.Point0, out p3.Point1, out p3.IntersectionType);
	}

	private static bool DoClipping(double p1, double p2, ref Vector3D p3, ref Vector3D p4, ref Box3 p5, bool p6, out int p7, out Vector3D p8, out Vector3D p9, out IntersectionTypes p10)
	{
		Vector3D p11 = p3 - p5.Center;
		Vector3D vector3D = new Vector3D(p11.Dot(p5.Axis0), p11.Dot(p5.Axis1), p11.Dot(p5.Axis2));
		Vector3D vector3D2 = new Vector3D(p4.Dot(p5.Axis0), p4.Dot(p5.Axis1), p4.Dot(p5.Axis2));
		double num = p1;
		double num2 = p2;
		if (Clip(vector3D2.x, 0.0 - vector3D.x - p5.Extents.x, ref p1, ref p2) && Clip(0.0 - vector3D2.x, vector3D.x - p5.Extents.x, ref p1, ref p2) && Clip(vector3D2.y, 0.0 - vector3D.y - p5.Extents.y, ref p1, ref p2) && Clip(0.0 - vector3D2.y, vector3D.y - p5.Extents.y, ref p1, ref p2) && Clip(vector3D2.z, 0.0 - vector3D.z - p5.Extents.z, ref p1, ref p2) && Clip(0.0 - vector3D2.z, vector3D.z - p5.Extents.z, ref p1, ref p2) && (p6 || p1 != num || p2 != num2))
		{
			if (p2 > p1)
			{
				p10 = IntersectionTypes.Segment;
				p7 = 2;
				p8 = p3 + p1 * p4;
				p9 = p3 + p2 * p4;
			}
			else
			{
				p10 = IntersectionTypes.Point;
				p7 = 1;
				p8 = p3 + p1 * p4;
				p9 = Vector3Dex.Zero;
			}
		}
		else
		{
			p10 = IntersectionTypes.Empty;
			p7 = 0;
			p8 = Vector3Dex.Zero;
			p9 = Vector3Dex.Zero;
		}
		return p10 != IntersectionTypes.Empty;
	}

	public static bool TestLine3Box3(ref Line3 p1, ref Box3 p2)
	{
		Vector3D p3 = p1.Center - p2.Center;
		Vector3D p4 = p1.Direction.Cross(p3);
		double num = System.Math.Abs(p1.Direction.Dot(p2.Axis1));
		double num2 = System.Math.Abs(p1.Direction.Dot(p2.Axis2));
		double num3 = System.Math.Abs(p4.Dot(p2.Axis0));
		double num4 = p2.Extents.y * num2 + p2.Extents.z * num;
		if (num3 > num4)
		{
			return false;
		}
		double num5 = System.Math.Abs(p1.Direction.Dot(p2.Axis0));
		double num6 = System.Math.Abs(p4.Dot(p2.Axis1));
		num4 = p2.Extents.x * num2 + p2.Extents.z * num5;
		if (num6 > num4)
		{
			return false;
		}
		double num7 = System.Math.Abs(p4.Dot(p2.Axis2));
		num4 = p2.Extents.x * num + p2.Extents.y * num5;
		if (num7 > num4)
		{
			return false;
		}
		return true;
	}

	public static bool FindLine3Box3(ref Line3 p1, ref Box3 p2, out Line3Box3Intr p3)
	{
		return DoClipping(double.NegativeInfinity, double.PositiveInfinity, ref p1.Center, ref p1.Direction, ref p2, p6: true, out p3.Quantity, out p3.Point0, out p3.Point1, out p3.IntersectionType);
	}

	public static bool TestLine3Circle3(ref Line3 p1, ref Circle3 p2)
	{
		Line3Circle3Intr p3;
		return FindLine3Circle3(ref p1, ref p2, out p3);
	}

	public static bool FindLine3Circle3(ref Line3 p1, ref Circle3 p2, out Line3Circle3Intr p3)
	{
		double num = p1.Direction.Dot(p2.Normal);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double p4 = (0.0 - p2.Normal.Dot(p1.Center - p2.Center)) / num;
			Vector3D vector3D = p1.Eval(p4);
			if ((vector3D - p2.Center).sqrMagnitude <= p2.Radius * p2.Radius)
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point = vector3D;
				return true;
			}
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.Point = Vector3D.zero;
		return false;
	}

	public static bool TestLine3Plane3(ref Line3 p1, ref Plane3 p2, out IntersectionTypes p3)
	{
		if (System.Math.Abs(p1.Direction.Dot(p2.Normal)) > _dotThreshold)
		{
			p3 = IntersectionTypes.Point;
			return true;
		}
		if (System.Math.Abs(p2.SignedDistanceTo(ref p1.Center)) <= _distanceThreshold)
		{
			p3 = IntersectionTypes.Line;
			return true;
		}
		p3 = IntersectionTypes.Empty;
		return false;
	}

	public static bool TestLine3Plane3(ref Line3 p1, ref Plane3 p2)
	{
		IntersectionTypes p3;
		return TestLine3Plane3(ref p1, ref p2, out p3);
	}

	public static bool FindLine3Plane3(ref Line3 p1, ref Plane3 p2, out Line3Plane3Intr p3)
	{
		double num = p1.Direction.Dot(p2.Normal);
		double num2 = p2.SignedDistanceTo(ref p1.Center);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			p3.LineParameter = (0.0 - num2) / num;
			p3.IntersectionType = IntersectionTypes.Point;
			p3.Point = p1.Eval(p3.LineParameter);
			return true;
		}
		if (System.Math.Abs(num2) <= _distanceThreshold)
		{
			p3.LineParameter = 0.0;
			p3.IntersectionType = IntersectionTypes.Line;
			p3.Point = Vector3D.zero;
			return true;
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.LineParameter = 0.0;
		p3.Point = Vector3D.zero;
		return false;
	}

	public static bool TestLine3Polygon3(ref Line3 p1, Polygon3 p2)
	{
		Line3Polygon3Intr p3;
		return FindLine3Polygon3(ref p1, p2, out p3);
	}

	public static bool FindLine3Polygon3(ref Line3 p1, Polygon3 p2, out Line3Polygon3Intr p3)
	{
		Plane3 plane = p2.Plane;
		double num = p1.Direction.Dot(plane.Normal);
		double num2 = plane.SignedDistanceTo(ref p1.Center);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double p4 = (0.0 - num2) / num;
			Vector3D vector3D = p1.Eval(p4);
			ProjectionPlanes projectionPlane = plane.Normal.GetProjectionPlane();
			Polygon2 polygon = Polygon2.CreateProjected(p2, projectionPlane);
			Vector2D p5 = vector3D.ToVector2(projectionPlane);
			if (polygon.ContainsSimple(p5))
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point = vector3D;
				return true;
			}
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.Point = Vector3D.zero;
		return false;
	}

	private static bool Point3InsideRectangle3(ref Vector3D p1, ref Rectangle3 p2)
	{
		Vector3D p3 = p1 - p2.Center;
		double num = p3.Dot(p2.Axis0);
		double num2 = p3.Dot(p2.Axis1);
		double x = p2.Extents.x;
		if (num < 0.0 - x)
		{
			return false;
		}
		if (num > x)
		{
			return false;
		}
		x = p2.Extents.y;
		if (num2 < 0.0 - x)
		{
			return false;
		}
		if (num2 > x)
		{
			return false;
		}
		return true;
	}

	public static bool TestLine3Rectangle3(ref Line3 p1, ref Rectangle3 p2)
	{
		Line3Rectangle3Intr p3;
		return FindLine3Rectangle3(ref p1, ref p2, out p3);
	}

	public static bool FindLine3Rectangle3(ref Line3 p1, ref Rectangle3 p2, out Line3Rectangle3Intr p3)
	{
		double num = p1.Direction.Dot(p2.Normal);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double p4 = (0.0 - p2.Normal.Dot(p1.Center - p2.Center)) / num;
			Vector3D p5 = p1.Eval(p4);
			if (Point3InsideRectangle3(ref p5, ref p2))
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point = p5;
				return true;
			}
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.Point = Vector3D.zero;
		return false;
	}

	public static bool TestLine3Sphere3(ref Line3 p1, ref Sphere3 p2)
	{
		Vector3D p3 = p1.Center - p2.Center;
		double num = p3.sqrMagnitude - p2.Radius * p2.Radius;
		double num2 = p1.Direction.Dot(p3);
		return num2 * num2 - num >= -1E-05;
	}

	public static bool FindLine3Sphere3(ref Line3 p1, ref Sphere3 p2, out Line3Sphere3Intr p3)
	{
		Vector3D vector3D = p1.Center - p2.Center;
		double num = vector3D.Dot(vector3D) - p2.Radius * p2.Radius;
		double num2 = p1.Direction.Dot(vector3D);
		double num3 = num2 * num2 - num;
		if (num3 < -1E-05)
		{
			p3 = default;
		}
		else if (num3 > 1E-05)
		{
			double num4 = System.Math.Sqrt(num3);
			p3.LineParameter0 = 0.0 - num2 - num4;
			p3.LineParameter1 = 0.0 - num2 + num4;
			p3.Point0 = p1.Center + p3.LineParameter0 * p1.Direction;
			p3.Point1 = p1.Center + p3.LineParameter1 * p1.Direction;
			p3.IntersectionType = IntersectionTypes.Segment;
			p3.Quantity = 2;
		}
		else
		{
			p3.LineParameter0 = 0.0 - num2;
			p3.LineParameter1 = 0.0;
			p3.Point0 = p1.Center + p3.LineParameter0 * p1.Direction;
			p3.Point1 = Vector3D.zero;
			p3.IntersectionType = IntersectionTypes.Point;
			p3.Quantity = 1;
		}
		return (float)p3.Quantity > 0f;
	}

	public static bool TestLine3Triangle3(ref Line3 p1, ref Triangle3 p2, out IntersectionTypes p3)
	{
		Vector3D vector3D = p1.Center - p2.V0;
		Vector3D p4 = p2.V1 - p2.V0;
		Vector3D p5 = p2.V2 - p2.V0;
		Vector3D p6 = p4.Cross(p5);
		double num = p1.Direction.Dot(p6);
		double num2;
		if (num > _dotThreshold)
		{
			num2 = 1.0;
		}
		else
		{
			if (!(num < 0.0 - _dotThreshold))
			{
				p3 = IntersectionTypes.Empty;
				return false;
			}
			num2 = -1.0;
			num = 0.0 - num;
		}
		double num3 = num2 * p1.Direction.Dot(vector3D.Cross(p5));
		if (num3 >= -1E-05)
		{
			double num4 = num2 * p1.Direction.Dot(p4.Cross(vector3D));
			if (num4 >= -1E-05 && num3 + num4 <= num + 1E-05)
			{
				p3 = IntersectionTypes.Point;
				return true;
			}
		}
		p3 = IntersectionTypes.Empty;
		return false;
	}

	public static bool TestLine3Triangle3(ref Line3 p1, ref Vector3D p2, ref Vector3D p3, ref Vector3D p4, out IntersectionTypes p5)
	{
		Triangle3 p6 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		return TestLine3Triangle3(ref p1, ref p6, out p5);
	}

	public static bool TestLine3Triangle3(ref Line3 p1, Vector3D p2, Vector3D p3, Vector3D p4, out IntersectionTypes p5)
	{
		Triangle3 p6 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		return TestLine3Triangle3(ref p1, ref p6, out p5);
	}

	public static bool TestLine3Triangle3(ref Line3 p1, ref Triangle3 p2)
	{
		IntersectionTypes p3;
		return TestLine3Triangle3(ref p1, ref p2, out p3);
	}

	public static bool TestLine3Triangle3(ref Line3 p1, ref Vector3D p2, ref Vector3D p3, ref Vector3D p4)
	{
		Triangle3 p5 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		IntersectionTypes p6;
		return TestLine3Triangle3(ref p1, ref p5, out p6);
	}

	public static bool TestLine3Triangle3(ref Line3 p1, Vector3D p2, Vector3D p3, Vector3D p4)
	{
		Triangle3 p5 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		IntersectionTypes p6;
		return TestLine3Triangle3(ref p1, ref p5, out p6);
	}

	public static bool FindLine3Triangle3(ref Line3 p1, ref Triangle3 p2, out Line3Triangle3Intr p3)
	{
		Vector3D vector3D = p1.Center - p2.V0;
		Vector3D p4 = p2.V1 - p2.V0;
		Vector3D p5 = p2.V2 - p2.V0;
		Vector3D p6 = p4.Cross(p5);
		double num = p1.Direction.Dot(p6);
		double num2;
		if (num > _dotThreshold)
		{
			num2 = 1.0;
		}
		else
		{
			if (!(num < 0.0 - _dotThreshold))
			{
				p3 = default;
				return false;
			}
			num2 = -1.0;
			num = 0.0 - num;
		}
		double num3 = num2 * p1.Direction.Dot(vector3D.Cross(p5));
		if (num3 >= -1E-05)
		{
			double num4 = num2 * p1.Direction.Dot(p4.Cross(vector3D));
			if (num4 >= -1E-05 && num3 + num4 <= num + 1E-05)
			{
				double num5 = (0.0 - num2) * vector3D.Dot(p6);
				double num6 = 1.0 / num;
				p3.IntersectionType = IntersectionTypes.Point;
				p3.LineParameter = num5 * num6;
				p3.Point = p1.Eval(p3.LineParameter);
				p3.TriBary1 = num3 * num6;
				p3.TriBary2 = num4 * num6;
				p3.TriBary0 = 1.0 - p3.TriBary1 - p3.TriBary2;
				return true;
			}
		}
		p3 = default;
		return false;
	}

	public static bool FindLine3Triangle3(ref Line3 p1, ref Vector3D p2, ref Vector3D p3, ref Vector3D p4, out Line3Triangle3Intr p5)
	{
		Triangle3 p6 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		return FindLine3Triangle3(ref p1, ref p6, out p5);
	}

	public static bool FindLine3Triangle3(ref Line3 p1, Vector3D p2, Vector3D p3, Vector3D p4, out Line3Triangle3Intr p5)
	{
		Triangle3 p6 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		return FindLine3Triangle3(ref p1, ref p6, out p5);
	}

	public static bool TestPlane3AAB3(ref Plane3 p1, ref AAB3 p2)
	{
		Vector3D p3 = default;
		Vector3D p4 = default;
		if (p1.Normal.x >= 0.0)
		{
			p3.x = p2.Min.x;
			p4.x = p2.Max.x;
		}
		else
		{
			p3.x = p2.Max.x;
			p4.x = p2.Min.x;
		}
		if (p1.Normal.y >= 0.0)
		{
			p3.y = p2.Min.y;
			p4.y = p2.Max.y;
		}
		else
		{
			p3.y = p2.Max.y;
			p4.y = p2.Min.y;
		}
		if (p1.Normal.z >= 0.0)
		{
			p3.z = p2.Min.z;
			p4.z = p2.Max.z;
		}
		else
		{
			p3.z = p2.Max.z;
			p4.z = p2.Min.z;
		}
		if (p1.SignedDistanceTo(ref p3) >= 0.0)
		{
			return false;
		}
		return p1.SignedDistanceTo(ref p4) > 0.0;
	}

	public static bool TestPlane3Box3(ref Plane3 p1, ref Box3 p2)
	{
		double value = p2.Extents.x * p1.Normal.Dot(p2.Axis0);
		double value2 = p2.Extents.y * p1.Normal.Dot(p2.Axis1);
		double value3 = p2.Extents.z * p1.Normal.Dot(p2.Axis2);
		double num = System.Math.Abs(value) + System.Math.Abs(value2) + System.Math.Abs(value3);
		return System.Math.Abs(p1.SignedDistanceTo(ref p2.Center)) <= num;
	}

	public static bool TestPlane3Plane3(ref Plane3 p1, ref Plane3 p2)
	{
		return System.Math.Abs(p1.Normal.Dot(p2.Normal)) < 0.99999;
	}

	public static bool FindPlane3Plane3(ref Plane3 p1, ref Plane3 p2, out Plane3Plane3Intr p3)
	{
		double num = p1.Normal.Dot(p2.Normal);
		if (System.Math.Abs(num) >= 0.99999)
		{
			double value = ((!(num >= 0.0)) ? (p1.Constant + p2.Constant) : (p1.Constant - p2.Constant));
			if (System.Math.Abs(value) < 1E-05)
			{
				p3.IntersectionType = IntersectionTypes.Plane;
				p3.Line = default;
				return true;
			}
			p3.IntersectionType = IntersectionTypes.Empty;
			p3.Line = default;
			return false;
		}
		double num2 = 1.0 / (1.0 - num * num);
		double num3 = (p1.Constant - num * p2.Constant) * num2;
		double num4 = (p2.Constant - num * p1.Constant) * num2;
		p3.IntersectionType = IntersectionTypes.Line;
		p3.Line.Center = num3 * p1.Normal + num4 * p2.Normal;
		p3.Line.Direction = p1.Normal.UnitCross(p2.Normal);
		return true;
	}

	public static bool TestPlane3Sphere3(ref Plane3 p1, ref Sphere3 p2)
	{
		return System.Math.Abs(p1.SignedDistanceTo(ref p2.Center)) <= p2.Radius + 1E-05;
	}

	public static bool FindPlane3Sphere3(ref Plane3 p1, ref Sphere3 p2, out Plane3Sphere3Intr p3)
	{
		double num = p1.SignedDistanceTo(ref p2.Center);
		double num2 = System.Math.Abs(num);
		if (num2 <= p2.Radius + 1E-05)
		{
			if (num2 >= p2.Radius - 1E-05)
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Circle = default;
			}
			else
			{
				Vector3D p4 = p2.Center - num * p1.Normal;
				double p5 = System.Math.Sqrt(System.Math.Abs(p2.Radius * p2.Radius - num2 * num2));
				p3.IntersectionType = IntersectionTypes.Other;
				p3.Circle = new Circle3(ref p4, ref p1.Normal, p5);
			}
			return true;
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.Circle = default;
		return false;
	}

	public static bool TestPlane3Triangle3(ref Plane3 p1, ref Triangle3 p2)
	{
		double num = 0.0;
		double num2 = p1.SignedDistanceTo(ref p2.V0);
		if (System.Math.Abs(num2) <= _distanceThreshold)
		{
			num2 = num;
		}
		double num3 = p1.SignedDistanceTo(ref p2.V1);
		if (System.Math.Abs(num3) <= _distanceThreshold)
		{
			num3 = num;
		}
		double num4 = p1.SignedDistanceTo(ref p2.V2);
		if (System.Math.Abs(num4) <= _distanceThreshold)
		{
			num4 = num;
		}
		if (!(num2 > num) || !(num3 > num) || !(num4 > num))
		{
			if (num2 < num && num3 < num)
			{
				return !(num4 < num);
			}
			return true;
		}
		return false;
	}

	public static bool FindPlane3Triangle3(ref Plane3 p1, ref Triangle3 p2, out Plane3Triangle3Intr p3)
	{
		double num = 0.0;
		double num2 = p1.SignedDistanceTo(ref p2.V0);
		if (System.Math.Abs(num2) <= _distanceThreshold)
		{
			num2 = num;
		}
		double num3 = p1.SignedDistanceTo(ref p2.V1);
		if (System.Math.Abs(num3) <= _distanceThreshold)
		{
			num3 = num;
		}
		double num4 = p1.SignedDistanceTo(ref p2.V2);
		if (System.Math.Abs(num4) <= _distanceThreshold)
		{
			num4 = num;
		}
		Vector3D v = p2.V0;
		Vector3D v2 = p2.V1;
		Vector3D v3 = p2.V2;
		p3.Point0 = (p3.Point1 = (p3.Point2 = Vector3D.zero));
		if (num2 > num)
		{
			if (num3 > num)
			{
				if (num4 > num)
				{
					p3.IntersectionType = IntersectionTypes.Empty;
					p3.Quantity = 0;
				}
				else if (num4 < num)
				{
					p3.Quantity = 2;
					p3.Point0 = v + num2 / (num2 - num4) * (v3 - v);
					p3.Point1 = v2 + num3 / (num3 - num4) * (v3 - v2);
					p3.IntersectionType = IntersectionTypes.Segment;
				}
				else
				{
					p3.Quantity = 1;
					p3.Point0 = v3;
					p3.IntersectionType = IntersectionTypes.Point;
				}
			}
			else if (num3 < num)
			{
				if (num4 > num)
				{
					p3.Quantity = 2;
					p3.Point0 = v + num2 / (num2 - num3) * (v2 - v);
					p3.Point1 = v2 + num3 / (num3 - num4) * (v3 - v2);
					p3.IntersectionType = IntersectionTypes.Segment;
				}
				else if (num4 < num)
				{
					p3.Quantity = 2;
					p3.Point0 = v + num2 / (num2 - num3) * (v2 - v);
					p3.Point1 = v + num2 / (num2 - num4) * (v3 - v);
					p3.IntersectionType = IntersectionTypes.Segment;
				}
				else
				{
					p3.Quantity = 2;
					p3.Point0 = v + num2 / (num2 - num3) * (v2 - v);
					p3.Point1 = v3;
					p3.IntersectionType = IntersectionTypes.Segment;
				}
			}
			else if (num4 > num)
			{
				p3.Quantity = 1;
				p3.Point0 = v2;
				p3.IntersectionType = IntersectionTypes.Point;
			}
			else if (num4 < num)
			{
				p3.Quantity = 2;
				p3.Point0 = v + num2 / (num2 - num4) * (v3 - v);
				p3.Point1 = v2;
				p3.IntersectionType = IntersectionTypes.Segment;
			}
			else
			{
				p3.Quantity = 2;
				p3.Point0 = v2;
				p3.Point1 = v3;
				p3.IntersectionType = IntersectionTypes.Segment;
			}
		}
		else if (num2 < num)
		{
			if (num3 > num)
			{
				if (num4 > num)
				{
					p3.Quantity = 2;
					p3.Point0 = v + num2 / (num2 - num3) * (v2 - v);
					p3.Point1 = v + num2 / (num2 - num4) * (v3 - v);
					p3.IntersectionType = IntersectionTypes.Segment;
				}
				else if (num4 < num)
				{
					p3.Quantity = 2;
					p3.Point0 = v + num2 / (num2 - num3) * (v2 - v);
					p3.Point1 = v2 + num3 / (num3 - num4) * (v3 - v2);
					p3.IntersectionType = IntersectionTypes.Segment;
				}
				else
				{
					p3.Quantity = 2;
					p3.Point0 = v + num2 / (num2 - num3) * (v2 - v);
					p3.Point1 = v3;
					p3.IntersectionType = IntersectionTypes.Segment;
				}
			}
			else if (num3 < num)
			{
				if (num4 > num)
				{
					p3.Quantity = 2;
					p3.Point0 = v + num2 / (num2 - num4) * (v3 - v);
					p3.Point1 = v2 + num3 / (num3 - num4) * (v3 - v2);
					p3.IntersectionType = IntersectionTypes.Segment;
				}
				else if (num4 < num)
				{
					p3.Quantity = 0;
					p3.IntersectionType = IntersectionTypes.Empty;
				}
				else
				{
					p3.Quantity = 1;
					p3.Point0 = v3;
					p3.IntersectionType = IntersectionTypes.Point;
				}
			}
			else if (num4 > num)
			{
				p3.Quantity = 2;
				p3.Point0 = v + num2 / (num2 - num4) * (v3 - v);
				p3.Point1 = v2;
				p3.IntersectionType = IntersectionTypes.Segment;
			}
			else if (num4 < num)
			{
				p3.Quantity = 1;
				p3.Point0 = v2;
				p3.IntersectionType = IntersectionTypes.Point;
			}
			else
			{
				p3.Quantity = 2;
				p3.Point0 = v2;
				p3.Point1 = v3;
				p3.IntersectionType = IntersectionTypes.Segment;
			}
		}
		else if (num3 > num)
		{
			if (num4 > num)
			{
				p3.Quantity = 1;
				p3.Point0 = v;
				p3.IntersectionType = IntersectionTypes.Point;
			}
			else if (num4 < num)
			{
				p3.Quantity = 2;
				p3.Point0 = v2 + num3 / (num3 - num4) * (v3 - v2);
				p3.Point1 = v;
				p3.IntersectionType = IntersectionTypes.Segment;
			}
			else
			{
				p3.Quantity = 2;
				p3.Point0 = v;
				p3.Point1 = v3;
				p3.IntersectionType = IntersectionTypes.Segment;
			}
		}
		else if (num3 < num)
		{
			if (num4 > num)
			{
				p3.Quantity = 2;
				p3.Point0 = v2 + num3 / (num3 - num4) * (v3 - v2);
				p3.Point1 = v;
				p3.IntersectionType = IntersectionTypes.Segment;
			}
			else if (num4 < num)
			{
				p3.Quantity = 1;
				p3.Point0 = v;
				p3.IntersectionType = IntersectionTypes.Point;
			}
			else
			{
				p3.Quantity = 2;
				p3.Point0 = v;
				p3.Point1 = v3;
				p3.IntersectionType = IntersectionTypes.Segment;
			}
		}
		else if (num4 > num)
		{
			p3.Quantity = 2;
			p3.Point0 = v;
			p3.Point1 = v2;
			p3.IntersectionType = IntersectionTypes.Segment;
		}
		else if (num4 < num)
		{
			p3.Quantity = 2;
			p3.Point0 = v;
			p3.Point1 = v2;
			p3.IntersectionType = IntersectionTypes.Segment;
		}
		else
		{
			p3.Quantity = 3;
			p3.Point0 = v;
			p3.Point1 = v2;
			p3.Point2 = v3;
			p3.IntersectionType = IntersectionTypes.Polygon;
		}
		return p3.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestRay3AAB3(ref Ray3 p1, ref AAB3 p2)
	{
		p2.CalcCenterExtents(out var p3, out var p4);
		Vector3D p5 = p1.Center - p3;
		double x = p1.Direction.x;
		double num = System.Math.Abs(x);
		double x2 = p5.x;
		if (System.Math.Abs(x2) > p4.x && x2 * x >= 0.0)
		{
			return false;
		}
		double y = p1.Direction.y;
		double num2 = System.Math.Abs(y);
		double y2 = p5.y;
		if (System.Math.Abs(y2) > p4.y && y2 * y >= 0.0)
		{
			return false;
		}
		double z = p1.Direction.z;
		double num3 = System.Math.Abs(z);
		double z2 = p5.z;
		if (System.Math.Abs(z2) > p4.z && z2 * z >= 0.0)
		{
			return false;
		}
		Vector3D vector3D = p1.Direction.Cross(p5);
		double num4 = System.Math.Abs(vector3D.x);
		double num5 = p4.y * num3 + p4.z * num2;
		if (num4 > num5)
		{
			return false;
		}
		double num6 = System.Math.Abs(vector3D.y);
		num5 = p4.x * num3 + p4.z * num;
		if (num6 > num5)
		{
			return false;
		}
		double num7 = System.Math.Abs(vector3D.z);
		num5 = p4.x * num2 + p4.y * num;
		if (num7 > num5)
		{
			return false;
		}
		return true;
	}

	public static bool FindRay3AAB3(ref Ray3 p1, ref AAB3 p2, out Ray3AAB3Intr p3)
	{
		return DoClipping(0.0, double.PositiveInfinity, ref p1.Center, ref p1.Direction, ref p2, p6: true, out p3.Quantity, out p3.Point0, out p3.Point1, out p3.IntersectionType);
	}

	public static bool TestRay3Box3(ref Ray3 p1, ref Box3 p2)
	{
		Vector3D vector3D = p1.Center - p2.Center;
		double num = p1.Direction.Dot(p2.Axis0);
		double num2 = System.Math.Abs(num);
		double num3 = vector3D.Dot(p2.Axis0);
		if (System.Math.Abs(num3) > p2.Extents.x && num3 * num >= 0.0)
		{
			return false;
		}
		double num4 = p1.Direction.Dot(p2.Axis1);
		double num5 = System.Math.Abs(num4);
		double num6 = vector3D.Dot(p2.Axis1);
		if (System.Math.Abs(num6) > p2.Extents.y && num6 * num4 >= 0.0)
		{
			return false;
		}
		double num7 = p1.Direction.Dot(p2.Axis2);
		double num8 = System.Math.Abs(num7);
		double num9 = vector3D.Dot(p2.Axis2);
		if (System.Math.Abs(num9) > p2.Extents.z && num9 * num7 >= 0.0)
		{
			return false;
		}
		Vector3D p3 = p1.Direction.Cross(vector3D);
		double num10 = System.Math.Abs(p3.Dot(p2.Axis0));
		double num11 = p2.Extents.y * num8 + p2.Extents.z * num5;
		if (num10 > num11)
		{
			return false;
		}
		double num12 = System.Math.Abs(p3.Dot(p2.Axis1));
		num11 = p2.Extents.x * num8 + p2.Extents.z * num2;
		if (num12 > num11)
		{
			return false;
		}
		double num13 = System.Math.Abs(p3.Dot(p2.Axis2));
		num11 = p2.Extents.x * num5 + p2.Extents.y * num2;
		if (num13 > num11)
		{
			return false;
		}
		return true;
	}

	public static bool FindRay3Box3(ref Ray3 p1, ref Box3 p2, out Ray3Box3Intr p3)
	{
		return DoClipping(0.0, double.PositiveInfinity, ref p1.Center, ref p1.Direction, ref p2, p6: true, out p3.Quantity, out p3.Point0, out p3.Point1, out p3.IntersectionType);
	}

	public static bool TestRay3Circle3(ref Ray3 p1, ref Circle3 p2)
	{
		Ray3Circle3Intr p3;
		return FindRay3Circle3(ref p1, ref p2, out p3);
	}

	public static bool FindRay3Circle3(ref Ray3 p1, ref Circle3 p2, out Ray3Circle3Intr p3)
	{
		double num = p1.Direction.Dot(p2.Normal);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = (0.0 - p2.Normal.Dot(p1.Center - p2.Center)) / num;
			if (num2 >= 0.0 - _intervalThreshold)
			{
				Vector3D vector3D = p1.Center + num2 * p1.Direction;
				if ((vector3D - p2.Center).sqrMagnitude <= p2.Radius * p2.Radius)
				{
					p3.IntersectionType = IntersectionTypes.Point;
					p3.Point = vector3D;
					return true;
				}
			}
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.Point = Vector3D.zero;
		return false;
	}

	public static bool TestRay3Plane3(ref Ray3 p1, ref Plane3 p2, out IntersectionTypes p3)
	{
		bool result = FindRay3Plane3(ref p1, ref p2, out var p4);
		p3 = p4.IntersectionType;
		return result;
	}

	public static bool TestRay3Plane3(ref Ray3 p1, ref Plane3 p2)
	{
		Ray3Plane3Intr p3;
		return FindRay3Plane3(ref p1, ref p2, out p3);
	}

	public static bool FindRay3Plane3(ref Ray3 p1, ref Plane3 p2, out Ray3Plane3Intr p3)
	{
		double num = p1.Direction.Dot(p2.Normal);
		double num2 = p2.SignedDistanceTo(ref p1.Center);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num3 = (0.0 - num2) / num;
			if (num3 >= 0.0 - _intervalThreshold)
			{
				p3.RayParameter = num3;
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point = p1.Center + num3 * p1.Direction;
				return true;
			}
			p3.IntersectionType = IntersectionTypes.Empty;
			p3.RayParameter = 0.0;
			p3.Point = Vector3D.zero;
			return false;
		}
		if (System.Math.Abs(num2) <= _distanceThreshold)
		{
			p3.RayParameter = 0.0;
			p3.IntersectionType = IntersectionTypes.Ray;
			p3.Point = Vector3D.zero;
			return true;
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.RayParameter = 0.0;
		p3.Point = Vector3D.zero;
		return false;
	}

	public static bool TestRay3Polygon3(ref Ray3 p1, Polygon3 p2)
	{
		Ray3Polygon3Intr p3;
		return FindRay3Polygon3(ref p1, p2, out p3);
	}

	public static bool FindRay3Polygon3(ref Ray3 p1, Polygon3 p2, out Ray3Polygon3Intr p3)
	{
		Plane3 plane = p2.Plane;
		double num = p1.Direction.Dot(plane.Normal);
		double num2 = plane.SignedDistanceTo(ref p1.Center);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num3 = (0.0 - num2) / num;
			if (!(num3 >= 0.0 - _intervalThreshold))
			{
				p3.IntersectionType = IntersectionTypes.Empty;
				p3.Point = Vector3D.zero;
				return false;
			}
			Vector3D vector3D = p1.Center + num3 * p1.Direction;
			ProjectionPlanes projectionPlane = plane.Normal.GetProjectionPlane();
			Polygon2 polygon = Polygon2.CreateProjected(p2, projectionPlane);
			Vector2D p4 = vector3D.ToVector2(projectionPlane);
			if (polygon.ContainsSimple(p4))
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point = vector3D;
				return true;
			}
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.Point = Vector3D.zero;
		return false;
	}

	public static bool TestRay3Rectangle3(ref Ray3 p1, ref Rectangle3 p2)
	{
		Ray3Rectangle3Intr p3;
		return FindRay3Rectangle3(ref p1, ref p2, out p3);
	}

	public static bool FindRay3Rectangle3(ref Ray3 p1, ref Rectangle3 p2, out Ray3Rectangle3Intr p3)
	{
		double num = p1.Direction.Dot(p2.Normal);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = (0.0 - p2.Normal.Dot(p1.Center - p2.Center)) / num;
			if (num2 >= 0.0 - _intervalThreshold)
			{
				Vector3D p4 = p1.Center + num2 * p1.Direction;
				if (Point3InsideRectangle3(ref p4, ref p2))
				{
					p3.IntersectionType = IntersectionTypes.Point;
					p3.Point = p4;
					return true;
				}
			}
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.Point = Vector3D.zero;
		return false;
	}

	public static bool TestRay3Sphere3(ref Ray3 p1, ref Sphere3 p2)
	{
		Vector3D vector3D = p1.Center - p2.Center;
		double num = vector3D.Dot(vector3D) - p2.Radius * p2.Radius;
		if (num <= 0.0)
		{
			return true;
		}
		double num2 = p1.Direction.Dot(vector3D);
		if (num2 >= 0.0)
		{
			return false;
		}
		return num2 * num2 >= num;
	}

	public static bool FindRay3Sphere3(ref Ray3 p1, ref Sphere3 p2, out Ray3Sphere3Intr p3)
	{
		Vector3D vector3D = p1.Center - p2.Center;
		double num = vector3D.Dot(vector3D) - p2.Radius * p2.Radius;
		double num2;
		double d;
		if (num <= 0.0)
		{
			num2 = p1.Direction.Dot(vector3D);
			d = num2 * num2 - num;
			double num3 = System.Math.Sqrt(d);
			p3.RayParameter0 = 0.0 - num2 + num3;
			p3.RayParameter1 = 0.0;
			p3.Point0 = p1.Center + p3.RayParameter0 * p1.Direction;
			p3.Point1 = Vector3D.zero;
			p3.Quantity = 1;
			p3.IntersectionType = IntersectionTypes.Point;
			return true;
		}
		num2 = p1.Direction.Dot(vector3D);
		if (num2 >= 0.0)
		{
			p3 = default;
			return false;
		}
		d = num2 * num2 - num;
		if (d < 0.0)
		{
			p3 = default;
		}
		else if (d >= 1E-05)
		{
			double num3 = System.Math.Sqrt(d);
			p3.RayParameter0 = 0.0 - num2 - num3;
			p3.RayParameter1 = 0.0 - num2 + num3;
			p3.Point0 = p1.Center + p3.RayParameter0 * p1.Direction;
			p3.Point1 = p1.Center + p3.RayParameter1 * p1.Direction;
			p3.Quantity = 2;
			p3.IntersectionType = IntersectionTypes.Segment;
		}
		else
		{
			p3.RayParameter0 = 0.0 - num2;
			p3.RayParameter1 = 0.0;
			p3.Point0 = p1.Center + p3.RayParameter0 * p1.Direction;
			p3.Point1 = Vector3D.zero;
			p3.Quantity = 1;
			p3.IntersectionType = IntersectionTypes.Point;
		}
		return p3.Quantity > 0;
	}

	public static bool TestRay3Triangle3(ref Ray3 p1, ref Triangle3 p2, out IntersectionTypes p3)
	{
		Vector3D vector3D = p1.Center - p2.V0;
		Vector3D p4 = p2.V1 - p2.V0;
		Vector3D p5 = p2.V2 - p2.V0;
		Vector3D p6 = p4.Cross(p5);
		double num = p1.Direction.Dot(p6);
		double num2;
		if (num > _dotThreshold)
		{
			num2 = 1.0;
		}
		else
		{
			if (!(num < 0.0 - _dotThreshold))
			{
				p3 = IntersectionTypes.Empty;
				return false;
			}
			num2 = -1.0;
			num = 0.0 - num;
		}
		double num3 = num2 * p1.Direction.Dot(vector3D.Cross(p5));
		if (num3 >= -1E-05)
		{
			double num4 = num2 * p1.Direction.Dot(p4.Cross(vector3D));
			if (num4 >= -1E-05 && num3 + num4 <= num + 1E-05 && (0.0 - num2) * vector3D.Dot(p6) >= 0.0 - _intervalThreshold)
			{
				p3 = IntersectionTypes.Point;
				return true;
			}
		}
		p3 = IntersectionTypes.Empty;
		return false;
	}

	public static bool TestRay3Triangle3(ref Ray3 p1, ref Vector3D p2, ref Vector3D p3, ref Vector3D p4, out IntersectionTypes p5)
	{
		Triangle3 p6 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		return TestRay3Triangle3(ref p1, ref p6, out p5);
	}

	public static bool TestRay3Triangle3(ref Ray3 p1, Vector3D p2, Vector3D p3, Vector3D p4, out IntersectionTypes p5)
	{
		Triangle3 p6 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		return TestRay3Triangle3(ref p1, ref p6, out p5);
	}

	public static bool TestRay3Triangle3(ref Ray3 p1, ref Triangle3 p2)
	{
		IntersectionTypes p3;
		return TestRay3Triangle3(ref p1, ref p2, out p3);
	}

	public static bool TestRay3Triangle3(ref Ray3 p1, ref Vector3D p2, ref Vector3D p3, ref Vector3D p4)
	{
		Triangle3 p5 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		IntersectionTypes p6;
		return TestRay3Triangle3(ref p1, ref p5, out p6);
	}

	public static bool TestRay3Triangle3(ref Ray3 p1, Vector3D p2, Vector3D p3, Vector3D p4)
	{
		Triangle3 p5 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		IntersectionTypes p6;
		return TestRay3Triangle3(ref p1, ref p5, out p6);
	}

	public static bool FindRay3Triangle3(ref Ray3 p1, ref Triangle3 p2, out Ray3Triangle3Intr p3)
	{
		Vector3D vector3D = p1.Center - p2.V0;
		Vector3D p4 = p2.V1 - p2.V0;
		Vector3D p5 = p2.V2 - p2.V0;
		Vector3D p6 = p4.Cross(p5);
		double num = p1.Direction.Dot(p6);
		double num2;
		if (num > _dotThreshold)
		{
			num2 = 1.0;
		}
		else
		{
			if (!(num < 0.0 - _dotThreshold))
			{
				p3 = default;
				return false;
			}
			num2 = -1.0;
			num = 0.0 - num;
		}
		double num3 = num2 * p1.Direction.Dot(vector3D.Cross(p5));
		if (num3 >= -1E-05)
		{
			double num4 = num2 * p1.Direction.Dot(p4.Cross(vector3D));
			if (num4 >= -1E-05 && num3 + num4 <= num + 1E-05)
			{
				double num5 = (0.0 - num2) * vector3D.Dot(p6);
				if (num5 >= 0.0 - _intervalThreshold)
				{
					double num6 = 1.0 / num;
					p3.IntersectionType = IntersectionTypes.Point;
					p3.RayParameter = num5 * num6;
					p3.Point = p1.Eval(p3.RayParameter);
					p3.TriBary1 = num3 * num6;
					p3.TriBary2 = num4 * num6;
					p3.TriBary0 = 1.0 - p3.TriBary1 - p3.TriBary2;
					return true;
				}
			}
		}
		p3 = default;
		return false;
	}

	public static bool FindRay3Triangle3(ref Ray3 p1, ref Vector3D p2, ref Vector3D p3, ref Vector3D p4, out Ray3Triangle3Intr p5)
	{
		Triangle3 p6 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		return FindRay3Triangle3(ref p1, ref p6, out p5);
	}

	public static bool FindRay3Triangle3(ref Ray3 p1, Vector3D p2, Vector3D p3, Vector3D p4, out Ray3Triangle3Intr p5)
	{
		Triangle3 p6 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		return FindRay3Triangle3(ref p1, ref p6, out p5);
	}

	public static bool TestSegment3AAB3(ref Segment3 p1, ref AAB3 p2)
	{
		p2.CalcCenterExtents(out var p3, out var p4);
		Vector3D p5 = p1.Center - p3;
		double num = System.Math.Abs(p1.Direction.x);
		double num2 = System.Math.Abs(p5.x);
		double num3 = p4.x + p1.Extent * num;
		if (num2 > num3)
		{
			return false;
		}
		double num4 = System.Math.Abs(p1.Direction.y);
		double num5 = System.Math.Abs(p5.y);
		num3 = p4.y + p1.Extent * num4;
		if (num5 > num3)
		{
			return false;
		}
		double num6 = System.Math.Abs(p1.Direction.z);
		double num7 = System.Math.Abs(p5.z);
		num3 = p4.z + p1.Extent * num6;
		if (num7 > num3)
		{
			return false;
		}
		Vector3D vector3D = p1.Direction.Cross(p5);
		double num8 = System.Math.Abs(vector3D.x);
		num3 = p4.y * num6 + p4.z * num4;
		if (num8 > num3)
		{
			return false;
		}
		double num9 = System.Math.Abs(vector3D.y);
		num3 = p4.x * num6 + p4.z * num;
		if (num9 > num3)
		{
			return false;
		}
		double num10 = System.Math.Abs(vector3D.z);
		num3 = p4.x * num4 + p4.y * num;
		if (num10 > num3)
		{
			return false;
		}
		return true;
	}

	public static bool FindSegment3AAB3(ref Segment3 p1, ref AAB3 p2, out Segment3AAB3Intr p3)
	{
		return DoClipping(0.0 - p1.Extent, p1.Extent, ref p1.Center, ref p1.Direction, ref p2, p6: true, out p3.Quantity, out p3.Point0, out p3.Point1, out p3.IntersectionType);
	}

	public static bool TestSegment3Box3(ref Segment3 p1, ref Box3 p2)
	{
		Vector3D vector3D = p1.Center - p2.Center;
		double num = System.Math.Abs(p1.Direction.Dot(p2.Axis0));
		double num2 = System.Math.Abs(vector3D.Dot(p2.Axis0));
		double num3 = p2.Extents.x + p1.Extent * num;
		if (num2 > num3)
		{
			return false;
		}
		double num4 = System.Math.Abs(p1.Direction.Dot(p2.Axis1));
		double num5 = System.Math.Abs(vector3D.Dot(p2.Axis1));
		num3 = p2.Extents.y + p1.Extent * num4;
		if (num5 > num3)
		{
			return false;
		}
		double num6 = System.Math.Abs(p1.Direction.Dot(p2.Axis2));
		double num7 = System.Math.Abs(vector3D.Dot(p2.Axis2));
		num3 = p2.Extents.z + p1.Extent * num6;
		if (num7 > num3)
		{
			return false;
		}
		Vector3D p3 = p1.Direction.Cross(vector3D);
		double num8 = System.Math.Abs(p3.Dot(p2.Axis0));
		num3 = p2.Extents.y * num6 + p2.Extents.z * num4;
		if (num8 > num3)
		{
			return false;
		}
		double num9 = System.Math.Abs(p3.Dot(p2.Axis1));
		num3 = p2.Extents.x * num6 + p2.Extents.z * num;
		if (num9 > num3)
		{
			return false;
		}
		double num10 = System.Math.Abs(p3.Dot(p2.Axis2));
		num3 = p2.Extents.x * num4 + p2.Extents.y * num;
		if (num10 > num3)
		{
			return false;
		}
		return true;
	}

	public static bool FindSegment3Box3(ref Segment3 p1, ref Box3 p2, out Segment3Box3Intr p3)
	{
		return DoClipping(0.0 - p1.Extent, p1.Extent, ref p1.Center, ref p1.Direction, ref p2, p6: true, out p3.Quantity, out p3.Point0, out p3.Point1, out p3.IntersectionType);
	}

	public static bool TestSegment3Circle3(ref Segment3 p1, ref Circle3 p2)
	{
		Segment3Circle3Intr p3;
		return FindSegment3Circle3(ref p1, ref p2, out p3);
	}

	public static bool FindSegment3Circle3(ref Segment3 p1, ref Circle3 p2, out Segment3Circle3Intr p3)
	{
		double num = p1.Direction.Dot(p2.Normal);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = (0.0 - p2.Normal.Dot(p1.Center - p2.Center)) / num;
			if (System.Math.Abs(num2) <= p1.Extent + _intervalThreshold)
			{
				Vector3D vector3D = p1.Center + num2 * p1.Direction;
				if ((vector3D - p2.Center).sqrMagnitude <= p2.Radius * p2.Radius)
				{
					p3.IntersectionType = IntersectionTypes.Point;
					p3.Point = vector3D;
					return true;
				}
			}
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.Point = Vector3D.zero;
		return false;
	}

	public static bool TestSegment3Plane3(ref Segment3 p1, ref Plane3 p2, out IntersectionTypes p3)
	{
		Vector3D p4 = p1.P0;
		double num = p2.SignedDistanceTo(ref p4);
		if (System.Math.Abs(num) <= _distanceThreshold)
		{
			num = 0.0;
		}
		Vector3D p5 = p1.P1;
		double num2 = p2.SignedDistanceTo(ref p5);
		if (System.Math.Abs(num2) <= _distanceThreshold)
		{
			num2 = 0.0;
		}
		double num3 = num * num2;
		if (num3 < 0.0)
		{
			p3 = IntersectionTypes.Point;
			return true;
		}
		if (num3 > 0.0)
		{
			p3 = IntersectionTypes.Empty;
			return false;
		}
		if (num != 0.0 || num2 != 0.0)
		{
			p3 = IntersectionTypes.Point;
			return true;
		}
		p3 = IntersectionTypes.Segment;
		return true;
	}

	public static bool TestSegment3Plane3(ref Segment3 p1, ref Plane3 p2)
	{
		IntersectionTypes p3;
		return TestSegment3Plane3(ref p1, ref p2, out p3);
	}

	public static bool FindSegment3Plane3(ref Segment3 p1, ref Plane3 p2, out Segment3Plane3Intr p3)
	{
		double num = p1.Direction.Dot(p2.Normal);
		double num2 = p2.SignedDistanceTo(ref p1.Center);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num3 = (0.0 - num2) / num;
			if (System.Math.Abs(num3) <= p1.Extent + _intervalThreshold)
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point = p1.Center + num3 * p1.Direction;
				p3.SegmentParameter = (num3 + p1.Extent) / (p1.Extent * 2.0);
				return true;
			}
			p3.IntersectionType = IntersectionTypes.Empty;
			p3.Point = Vector3D.zero;
			p3.SegmentParameter = 0.0;
			return false;
		}
		if (System.Math.Abs(num2) <= _distanceThreshold)
		{
			p3.IntersectionType = IntersectionTypes.Segment;
			p3.Point = Vector3D.zero;
			p3.SegmentParameter = 0.0;
			return true;
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.Point = Vector3D.zero;
		p3.SegmentParameter = 0.0;
		return false;
	}

	public static bool TestSegment3Polygon3(ref Segment3 p1, Polygon3 p2)
	{
		Segment3Polygon3Intr p3;
		return FindSegment3Polygon3(ref p1, p2, out p3);
	}

	public static bool FindSegment3Polygon3(ref Segment3 p1, Polygon3 p2, out Segment3Polygon3Intr p3)
	{
		Plane3 plane = p2.Plane;
		double num = p1.Direction.Dot(plane.Normal);
		double num2 = plane.SignedDistanceTo(ref p1.Center);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num3 = (0.0 - num2) / num;
			if (!(System.Math.Abs(num3) <= p1.Extent + _intervalThreshold))
			{
				p3.IntersectionType = IntersectionTypes.Empty;
				p3.Point = Vector3D.zero;
				return false;
			}
			Vector3D vector3D = p1.Center + num3 * p1.Direction;
			ProjectionPlanes projectionPlane = plane.Normal.GetProjectionPlane();
			Polygon2 polygon = Polygon2.CreateProjected(p2, projectionPlane);
			Vector2D p4 = vector3D.ToVector2(projectionPlane);
			if (polygon.ContainsSimple(p4))
			{
				p3.IntersectionType = IntersectionTypes.Point;
				p3.Point = vector3D;
				return true;
			}
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.Point = Vector3D.zero;
		return false;
	}

	public static bool TestSegment3Rectangle3(ref Segment3 p1, ref Rectangle3 p2)
	{
		Segment3Rectangle3Intr p3;
		return FindSegment3Rectangle3(ref p1, ref p2, out p3);
	}

	public static bool FindSegment3Rectangle3(ref Segment3 p1, ref Rectangle3 p2, out Segment3Rectangle3Intr p3)
	{
		double num = p1.Direction.Dot(p2.Normal);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = (0.0 - p2.Normal.Dot(p1.Center - p2.Center)) / num;
			if (System.Math.Abs(num2) <= p1.Extent + _intervalThreshold)
			{
				Vector3D p4 = p1.Center + num2 * p1.Direction;
				if (Point3InsideRectangle3(ref p4, ref p2))
				{
					p3.IntersectionType = IntersectionTypes.Point;
					p3.Point = p4;
					return true;
				}
			}
		}
		p3.IntersectionType = IntersectionTypes.Empty;
		p3.Point = Vector3D.zero;
		return false;
	}

	public static bool TestSegment3Sphere3(ref Segment3 p1, ref Sphere3 p2)
	{
		Vector3D vector3D = p1.Center - p2.Center;
		double num = vector3D.Dot(vector3D) - p2.Radius * p2.Radius;
		double num2 = p1.Direction.Dot(vector3D);
		if (num2 * num2 - num < 0.0)
		{
			return false;
		}
		double num3 = p1.Extent * p1.Extent + num;
		double num4 = 2.0 * num2 * p1.Extent;
		double num5 = num3 - num4;
		double num6 = num3 + num4;
		if (num5 * num6 <= 0.0)
		{
			return true;
		}
		if (num5 > 0.0)
		{
			return System.Math.Abs(num2) < p1.Extent;
		}
		return false;
	}

	public static bool FindSegment3Sphere3(ref Segment3 p1, ref Sphere3 p2, out Segment3Sphere3Intr p3)
	{
		Vector3D vector3D = p1.Center - p2.Center;
		double num = vector3D.Dot(vector3D) - p2.Radius * p2.Radius;
		double num2 = p1.Direction.Dot(vector3D);
		double num3 = num2 * num2 - num;
		if (num3 < 0.0)
		{
			p3 = default;
			return false;
		}
		double num4 = p1.Extent * p1.Extent + num;
		double num5 = 2.0 * num2 * p1.Extent;
		double num6 = num4 - num5;
		double num7 = num4 + num5;
		if (num6 * num7 <= 0.0)
		{
			double num8 = System.Math.Sqrt(num3);
			p3.SegmentParameter0 = ((num6 > 0.0) ? (0.0 - num2 - num8) : (0.0 - num2 + num8));
			p3.SegmentParameter1 = 0.0;
			p3.Point0 = p1.Center + p3.SegmentParameter0 * p1.Direction;
			p3.Point1 = Vector3D.zero;
			p3.SegmentParameter0 = (p3.SegmentParameter0 + p1.Extent) / (2.0 * p1.Extent);
			p3.Quantity = 1;
			p3.IntersectionType = IntersectionTypes.Point;
			return true;
		}
		if (num6 > 0.0 && System.Math.Abs(num2) < p1.Extent)
		{
			if (num3 >= 1E-05)
			{
				double num8 = System.Math.Sqrt(num3);
				p3.SegmentParameter0 = 0.0 - num2 - num8;
				p3.SegmentParameter1 = 0.0 - num2 + num8;
				p3.Point0 = p1.Center + p3.SegmentParameter0 * p1.Direction;
				p3.Point1 = p1.Center + p3.SegmentParameter1 * p1.Direction;
				p3.SegmentParameter0 = (p3.SegmentParameter0 + p1.Extent) / (2.0 * p1.Extent);
				p3.SegmentParameter1 = (p3.SegmentParameter1 + p1.Extent) / (2.0 * p1.Extent);
				p3.Quantity = 2;
				p3.IntersectionType = IntersectionTypes.Segment;
			}
			else
			{
				p3.SegmentParameter0 = 0.0 - num2;
				p3.SegmentParameter1 = 0.0;
				p3.Point0 = p1.Center + p3.SegmentParameter0 * p1.Direction;
				p3.Point1 = Vector3D.zero;
				p3.SegmentParameter0 = (p3.SegmentParameter0 + p1.Extent) / (2.0 * p1.Extent);
				p3.Quantity = 1;
				p3.IntersectionType = IntersectionTypes.Point;
			}
		}
		else
		{
			p3 = default;
		}
		return p3.Quantity > 0;
	}

	public static bool TestSegment3Triangle3(ref Segment3 p1, ref Triangle3 p2, out IntersectionTypes p3)
	{
		Vector3D vector3D = p1.Center - p2.V0;
		Vector3D p4 = p2.V1 - p2.V0;
		Vector3D p5 = p2.V2 - p2.V0;
		Vector3D p6 = p4.Cross(p5);
		double num = p1.Direction.Dot(p6);
		double num2;
		if (num > _dotThreshold)
		{
			num2 = 1.0;
		}
		else
		{
			if (!(num < 0.0 - _dotThreshold))
			{
				p3 = IntersectionTypes.Empty;
				return false;
			}
			num2 = -1.0;
			num = 0.0 - num;
		}
		double num3 = num2 * p1.Direction.Dot(vector3D.Cross(p5));
		if (num3 >= -1E-05)
		{
			double num4 = num2 * p1.Direction.Dot(p4.Cross(vector3D));
			if (num4 >= -1E-05 && num3 + num4 <= num + 1E-05)
			{
				double num5 = (0.0 - num2) * vector3D.Dot(p6);
				double num6 = p1.Extent * num;
				if (0.0 - num6 - 1E-05 <= num5 && num5 <= num6 + 1E-05)
				{
					p3 = IntersectionTypes.Point;
					return true;
				}
			}
		}
		p3 = IntersectionTypes.Empty;
		return false;
	}

	public static bool TestSegment3Triangle3(ref Segment3 p1, ref Vector3D p2, ref Vector3D p3, ref Vector3D p4, out IntersectionTypes p5)
	{
		Triangle3 p6 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		return TestSegment3Triangle3(ref p1, ref p6, out p5);
	}

	public static bool TestSegment3Triangle3(ref Segment3 p1, Vector3D p2, Vector3D p3, Vector3D p4, out IntersectionTypes p5)
	{
		Triangle3 p6 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		return TestSegment3Triangle3(ref p1, ref p6, out p5);
	}

	public static bool TestSegment3Triangle3(ref Segment3 p1, ref Triangle3 p2)
	{
		IntersectionTypes p3;
		return TestSegment3Triangle3(ref p1, ref p2, out p3);
	}

	public static bool TestSegment3Triangle3(ref Segment3 p1, ref Vector3D p2, ref Vector3D p3, ref Vector3D p4)
	{
		Triangle3 p5 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		IntersectionTypes p6;
		return TestSegment3Triangle3(ref p1, ref p5, out p6);
	}

	public static bool TestSegment3Triangle3(ref Segment3 p1, Vector3D p2, Vector3D p3, Vector3D p4)
	{
		Triangle3 p5 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		IntersectionTypes p6;
		return TestSegment3Triangle3(ref p1, ref p5, out p6);
	}

	public static bool FindSegment3Triangle3(ref Segment3 p1, ref Triangle3 p2, out Segment3Triangle3Intr p3)
	{
		Vector3D vector3D = p1.Center - p2.V0;
		Vector3D p4 = p2.V1 - p2.V0;
		Vector3D p5 = p2.V2 - p2.V0;
		Vector3D p6 = p4.Cross(p5);
		double num = p1.Direction.Dot(p6);
		double num2;
		if (num > _dotThreshold)
		{
			num2 = 1.0;
		}
		else
		{
			if (!(num < 0.0 - _dotThreshold))
			{
				p3 = default;
				return false;
			}
			num2 = -1.0;
			num = 0.0 - num;
		}
		double num3 = num2 * p1.Direction.Dot(vector3D.Cross(p5));
		if (num3 >= -1E-05)
		{
			double num4 = num2 * p1.Direction.Dot(p4.Cross(vector3D));
			if (num4 >= -1E-05 && num3 + num4 <= num + 1E-05)
			{
				double num5 = (0.0 - num2) * vector3D.Dot(p6);
				double num6 = p1.Extent * num;
				if (0.0 - num6 - 1E-05 <= num5 && num5 <= num6 + 1E-05)
				{
					double num7 = 1.0 / num;
					p3.IntersectionType = IntersectionTypes.Point;
					p3.SegmentParameter = num5 * num7;
					p3.Point = p1.Center + p3.SegmentParameter * p1.Direction;
					p3.SegmentParameter = (p3.SegmentParameter + p1.Extent) / (2.0 * p1.Extent);
					p3.TriBary1 = num3 * num7;
					p3.TriBary2 = num4 * num7;
					p3.TriBary0 = 1.0 - p3.TriBary1 - p3.TriBary2;
					return true;
				}
			}
		}
		p3 = default;
		return false;
	}

	public static bool FindSegment3Triangle3(ref Segment3 p1, ref Vector3D p2, ref Vector3D p3, ref Vector3D p4, out Segment3Triangle3Intr p5)
	{
		Triangle3 p6 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		return FindSegment3Triangle3(ref p1, ref p6, out p5);
	}

	public static bool FindSegment3Triangle3(ref Segment3 p1, Vector3D p2, Vector3D p3, Vector3D p4, out Segment3Triangle3Intr p5)
	{
		Triangle3 p6 = new Triangle3
		{
			V0 = p2,
			V1 = p3,
			V2 = p4
		};
		return FindSegment3Triangle3(ref p1, ref p6, out p5);
	}

	public static bool TestSphere3Capsule3(ref Sphere3 p1, ref Capsule3 p2)
	{
		double num = p1.Radius + p2.Radius;
		return Distance.SqrPoint3Segment3(ref p1.Center, ref p2.Segment) <= num * num;
	}

	public static bool TestSphere3Capsule3(ref Sphere3 p1, ref Capsule3 p2, out ContactInfo p3)
	{
		double num = p1.Radius + p2.Radius;
		double num2 = Distance.SqrPoint3Segment3(ref p1.Center, ref p2.Segment, out var p4);
		if (num2 <= num * num)
		{
			if (num2 > 1E-05)
			{
				double num3 = System.Math.Sqrt(num2);
				p3.Normal = (p1.Center - p4) / num3;
				p3.Point = p4 + p3.Normal * p2.Radius;
				p3.Depth = p1.Radius + p2.Radius - num3;
			}
			else
			{
				p3.Normal = new Vector3D(1.0, 0.0, 0.0);
				p3.Point = p1.Center;
				p3.Depth = p1.Radius + p2.Radius;
			}
			return true;
		}
		p3.Point = (p3.Normal = Vector3D.zero);
		p3.Depth = 0.0;
		return false;
	}

	public static bool TestCapsule3Sphere3(ref Capsule3 p1, ref Sphere3 p2, out ContactInfo p3)
	{
		double num = p2.Radius + p1.Radius;
		double num2 = Distance.SqrPoint3Segment3(ref p2.Center, ref p1.Segment, out var p4);
		if (num2 <= num * num)
		{
			if (num2 > 1E-05)
			{
				double num3 = System.Math.Sqrt(num2);
				p3.Normal = (p4 - p2.Center) / num3;
				p3.Point = p2.Center + p3.Normal * p2.Radius;
				p3.Depth = p2.Radius + p1.Radius - num3;
			}
			else
			{
				p3.Normal = new Vector3D(1.0, 0.0, 0.0);
				p3.Point = p2.Center;
				p3.Depth = p2.Radius + p1.Radius;
			}
			return true;
		}
		p3.Point = (p3.Normal = Vector3D.zero);
		p3.Depth = 0.0;
		return false;
	}

	public static bool TestSphere3Sphere3(ref Sphere3 p1, ref Sphere3 p2)
	{
		Vector3D vector3D = p1.Center - p2.Center;
		double num = p1.Radius + p2.Radius;
		return vector3D.sqrMagnitude <= num * num;
	}

	public static bool TestSphere3Sphere3(ref Sphere3 p1, ref Sphere3 p2, out ContactInfo p3)
	{
		Vector3D vector3D = p1.Center - p2.Center;
		double num = p1.Radius + p2.Radius;
		double sqrMagnitude = vector3D.sqrMagnitude;
		if (sqrMagnitude <= num * num)
		{
			if (sqrMagnitude > 1E-05)
			{
				double num2 = System.Math.Sqrt(sqrMagnitude);
				p3.Normal = vector3D / num2;
				p3.Point = p2.Center + p3.Normal * p2.Radius;
				p3.Depth = p1.Radius + p2.Radius - num2;
			}
			else
			{
				p3.Normal = new Vector3D(1.0, 0.0, 0.0);
				p3.Point = p2.Center;
				p3.Depth = p1.Radius + p2.Radius;
			}
			return true;
		}
		p3.Point = (p3.Normal = Vector3D.zero);
		p3.Depth = 0.0;
		return false;
	}

	public static bool FindSphere3Sphere3(ref Sphere3 p1, ref Sphere3 p2, out Sphere3Sphere3Intr p3)
	{
		Vector3D p4 = p2.Center - p1.Center;
		double sqrMagnitude = p4.sqrMagnitude;
		double radius = p1.Radius;
		double radius2 = p2.Radius;
		double num = radius - radius2;
		if (p4.sqrMagnitude < 1.0000000000000002E-10 && System.Math.Abs(num) < 1E-05)
		{
			p3.IntersectionType = Sphere3Sphere3IntrTypes.Same;
			p3.ContactPoint = Vector3Dex.Zero;
			p3.Circle = default;
			return true;
		}
		double num2 = radius + radius2;
		double num3 = num2 * num2;
		if (sqrMagnitude > num3)
		{
			p3 = default;
			return false;
		}
		if (sqrMagnitude == num3)
		{
			p4.Normalize();
			p3.ContactPoint = p1.Center + radius * p4;
			p3.Circle = default;
			p3.IntersectionType = Sphere3Sphere3IntrTypes.Point;
			return true;
		}
		double num4 = num * num;
		if (sqrMagnitude < num4)
		{
			p4.Normalize();
			p3.ContactPoint = 0.5 * (p1.Center + p2.Center);
			p3.Circle = default;
			p3.IntersectionType = ((num <= 0.0) ? Sphere3Sphere3IntrTypes.Sphere0 : Sphere3Sphere3IntrTypes.Sphere1);
			return true;
		}
		if (sqrMagnitude == num4)
		{
			p4.Normalize();
			if (num <= 0.0)
			{
				p3.IntersectionType = Sphere3Sphere3IntrTypes.Sphere0Point;
				p3.ContactPoint = p2.Center + radius2 * p4;
			}
			else
			{
				p3.IntersectionType = Sphere3Sphere3IntrTypes.Sphere1Point;
				p3.ContactPoint = p1.Center + radius * p4;
			}
			p3.Circle = default;
			return true;
		}
		double num5 = 0.5 * (1.0 + num * num2 / sqrMagnitude);
		Vector3D p5 = p1.Center + num5 * p4;
		double p6 = System.Math.Sqrt(System.Math.Abs(radius * radius - num5 * num5 * sqrMagnitude));
		p4.Normalize();
		p3.Circle = new Circle3(ref p5, ref p4, p6);
		p3.IntersectionType = Sphere3Sphere3IntrTypes.Circle;
		p3.ContactPoint = Vector3Dex.Zero;
		return true;
	}

	private static void ProjectOntoAxis(ref Triangle3 p1, ref Vector3D p2, out double p3, out double p4)
	{
		double num = p2.Dot(p1.V0);
		double num2 = p2.Dot(p1.V1);
		double num3 = p2.Dot(p1.V2);
		p3 = num;
		p4 = p3;
		if (num2 < p3)
		{
			p3 = num2;
		}
		else if (num2 > p4)
		{
			p4 = num2;
		}
		if (num3 < p3)
		{
			p3 = num3;
		}
		else if (num3 > p4)
		{
			p4 = num3;
		}
	}

	private static void TrianglePlaneRelations(ref Triangle3 p1, ref Plane3 p2, out double p3, out double p4, out double p5, out int p6, out int p7, out int p8, out int p9, out int p10, out int p11)
	{
		p9 = 0;
		p10 = 0;
		p11 = 0;
		p3 = p2.SignedDistanceTo(ref p1.V0);
		if (p3 > 1E-05)
		{
			p6 = 1;
			p9++;
		}
		else if (p3 < -1E-05)
		{
			p6 = -1;
			p10++;
		}
		else
		{
			p3 = 0.0;
			p6 = 0;
			p11++;
		}
		p4 = p2.SignedDistanceTo(ref p1.V1);
		if (p4 > 1E-05)
		{
			p7 = 1;
			p9++;
		}
		else if (p4 < -1E-05)
		{
			p7 = -1;
			p10++;
		}
		else
		{
			p4 = 0.0;
			p7 = 0;
			p11++;
		}
		p5 = p2.SignedDistanceTo(ref p1.V2);
		if (p5 > 1E-05)
		{
			p8 = 1;
			p9++;
		}
		else if (p5 < -1E-05)
		{
			p8 = -1;
			p10++;
		}
		else
		{
			p5 = 0.0;
			p8 = 0;
			p11++;
		}
	}

	private static bool TrianglePlaneRelationsQuick(ref Triangle3 p1, ref Plane3 p2)
	{
		double num = p2.SignedDistanceTo(ref p1.V0);
		int num2;
		if (num > 1E-05)
		{
			num2 = 1;
		}
		else
		{
			if (!(num < -1E-05))
			{
				return false;
			}
			num2 = -1;
		}
		num = p2.SignedDistanceTo(ref p1.V1);
		if (num > 1E-05)
		{
			if (num2 == -1)
			{
				return false;
			}
		}
		else
		{
			if (!(num < -1E-05))
			{
				return false;
			}
			if (num2 == 1)
			{
				return false;
			}
		}
		num = p2.SignedDistanceTo(ref p1.V2);
		if (num > 1E-05)
		{
			if (num2 == -1)
			{
				return false;
			}
		}
		else
		{
			if (!(num < -1E-05))
			{
				return false;
			}
			if (num2 == 1)
			{
				return false;
			}
		}
		return true;
	}

	private static bool IntersectsSegment(ref Plane3 p1, ref Triangle3 p2, ref Vector3D p3, ref Vector3D p4, bool p5, out Triangle3Triangle3Intr p6)
	{
		int num = 0;
		double num2 = System.Math.Abs(p1.Normal.x);
		double num3 = System.Math.Abs(p1.Normal.y);
		if (num3 > num2)
		{
			num = 1;
			num2 = num3;
		}
		num3 = System.Math.Abs(p1.Normal.z);
		if (num3 > num2)
		{
			num = 2;
		}
		Triangle2 p7 = default;
		Vector2D p8 = default;
		Vector2D p9 = default;
		switch (num)
		{
		case 0:
			p7.V0.x = p2.V0.y;
			p7.V0.y = p2.V0.z;
			p7.V1.x = p2.V1.y;
			p7.V1.y = p2.V1.z;
			p7.V2.x = p2.V2.y;
			p7.V2.y = p2.V2.z;
			p8.x = p3.y;
			p8.y = p3.z;
			p9.x = p4.y;
			p9.y = p4.z;
			break;
		case 1:
			p7.V0.x = p2.V0.x;
			p7.V0.y = p2.V0.z;
			p7.V1.x = p2.V1.x;
			p7.V1.y = p2.V1.z;
			p7.V2.x = p2.V2.x;
			p7.V2.y = p2.V2.z;
			p8.x = p3.x;
			p8.y = p3.z;
			p9.x = p4.x;
			p9.y = p4.z;
			break;
		default:
			p7.V0.x = p2.V0.x;
			p7.V0.y = p2.V0.y;
			p7.V1.x = p2.V1.x;
			p7.V1.y = p2.V1.y;
			p7.V2.x = p2.V2.x;
			p7.V2.y = p2.V2.y;
			p8.x = p3.x;
			p8.y = p3.y;
			p9.x = p4.x;
			p9.y = p4.y;
			break;
		}
		Segment2 p10 = new Segment2(ref p8, ref p9);
		if (!FindSegment2Triangle2(ref p10, ref p7, out var p11))
		{
			p6 = default;
			return false;
		}
		Vector2D point;
		Vector2D vector2D;
		if (p11.IntersectionType == IntersectionTypes.Segment)
		{
			p6.IntersectionType = IntersectionTypes.Segment;
			p6.Touching = p5;
			p6.Quantity = 2;
			point = p11.Point0;
			vector2D = p11.Point1;
		}
		else
		{
			p6.IntersectionType = IntersectionTypes.Point;
			p6.Touching = true;
			p6.Quantity = 1;
			point = p11.Point0;
			vector2D = Vector2D.zero;
		}
		switch (num)
		{
		case 0:
		{
			double num6 = 1.0 / p1.Normal.x;
			p6.Point0 = new Vector3D(num6 * (p1.Constant - p1.Normal.y * point.x - p1.Normal.z * point.y), point.x, point.y);
			p6.Point1 = ((p6.Quantity == 2) ? new Vector3D(num6 * (p1.Constant - p1.Normal.y * vector2D.x - p1.Normal.z * vector2D.y), vector2D.x, vector2D.y) : Vector3D.zero);
			break;
		}
		case 1:
		{
			double num5 = 1.0 / p1.Normal.y;
			p6.Point0 = new Vector3D(point.x, num5 * (p1.Constant - p1.Normal.x * point.x - p1.Normal.z * point.y), point.y);
			p6.Point1 = ((p6.Quantity == 2) ? new Vector3D(vector2D.x, num5 * (p1.Constant - p1.Normal.x * vector2D.x - p1.Normal.z * vector2D.y), vector2D.y) : Vector3D.zero);
			break;
		}
		default:
		{
			double num4 = 1.0 / p1.Normal.z;
			p6.Point0 = new Vector3D(point.x, point.y, num4 * (p1.Constant - p1.Normal.x * point.x - p1.Normal.y * point.y));
			p6.Point1 = ((p6.Quantity == 2) ? new Vector3D(vector2D.x, vector2D.y, num4 * (p1.Constant - p1.Normal.x * vector2D.x - p1.Normal.y * vector2D.y)) : Vector3D.zero);
			break;
		}
		}
		p6.CoplanarIntersectionType = IntersectionTypes.Empty;
		p6.Point2 = Vector3D.zero;
		p6.Point3 = Vector3D.zero;
		p6.Point4 = Vector3D.zero;
		p6.Point5 = Vector3D.zero;
		return true;
	}

	private static int QueryToLine(ref Vector2D p1, ref Vector2D p2, ref Vector2D p3)
	{
		double num = p1.x - p2.x;
		double num2 = p1.y - p2.y;
		double num3 = p3.x - p2.x;
		double num4 = p3.y - p2.y;
		double num5 = num * num4 - num3 * num2;
		if (!(num5 > 1E-05))
		{
			if (!(num5 < -1E-05))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	private static int QueryToTriangle(ref Vector2D p1, ref Vector2D p2, ref Vector2D p3, ref Vector2D p4)
	{
		int num = QueryToLine(ref p1, ref p3, ref p4);
		if (num > 0)
		{
			return 1;
		}
		int num2 = QueryToLine(ref p1, ref p2, ref p4);
		if (num2 < 0)
		{
			return 1;
		}
		int num3 = QueryToLine(ref p1, ref p2, ref p3);
		if (num3 > 0)
		{
			return 1;
		}
		if (num == 0 || num2 == 0 || num3 == 0)
		{
			return 0;
		}
		return -1;
	}

	private static bool ContainsPoint(ref Triangle3 p1, ref Plane3 p2, ref Vector3D p3, out Triangle3Triangle3Intr p4)
	{
		Vector3Dex.CreateOrthonormalBasis(out var p5, out var p6, ref p2.Normal);
		Vector3D p7 = p3 - p1.V0;
		Vector3D p8 = p1.V1 - p1.V0;
		Vector3D p9 = p1.V2 - p1.V0;
		Vector2D p10 = new Vector2D(p5.Dot(p7), p6.Dot(p7));
		Vector2D p11 = Vector2D.zero;
		Vector2D p12 = new Vector2D(p5.Dot(p8), p6.Dot(p8));
		Vector2D p13 = new Vector2D(p5.Dot(p9), p6.Dot(p9));
		if (QueryToTriangle(ref p10, ref p11, ref p12, ref p13) <= 0)
		{
			p4.IntersectionType = IntersectionTypes.Point;
			p4.CoplanarIntersectionType = IntersectionTypes.Empty;
			p4.Touching = true;
			p4.Quantity = 1;
			p4.Point0 = p3;
			p4.Point1 = Vector3D.zero;
			p4.Point2 = Vector3D.zero;
			p4.Point3 = Vector3D.zero;
			p4.Point4 = Vector3D.zero;
			p4.Point5 = Vector3D.zero;
			return true;
		}
		p4 = default;
		return false;
	}

	private static bool GetCoplanarIntersection(ref Plane3 p1, ref Triangle3 p2, ref Triangle3 p3, out Triangle3Triangle3Intr p4)
	{
		int num = 0;
		double num2 = System.Math.Abs(p1.Normal.x);
		double num3 = System.Math.Abs(p1.Normal.y);
		if (num3 > num2)
		{
			num = 1;
			num2 = num3;
		}
		num3 = System.Math.Abs(p1.Normal.z);
		if (num3 > num2)
		{
			num = 2;
		}
		Triangle2 p5 = default;
		Triangle2 p6 = default;
		switch (num)
		{
		case 0:
			p5.V0.x = p2.V0.y;
			p5.V0.y = p2.V0.z;
			p6.V0.x = p3.V0.y;
			p6.V0.y = p3.V0.z;
			p5.V1.x = p2.V1.y;
			p5.V1.y = p2.V1.z;
			p6.V1.x = p3.V1.y;
			p6.V1.y = p3.V1.z;
			p5.V2.x = p2.V2.y;
			p5.V2.y = p2.V2.z;
			p6.V2.x = p3.V2.y;
			p6.V2.y = p3.V2.z;
			break;
		case 1:
			p5.V0.x = p2.V0.x;
			p5.V0.y = p2.V0.z;
			p6.V0.x = p3.V0.x;
			p6.V0.y = p3.V0.z;
			p5.V1.x = p2.V1.x;
			p5.V1.y = p2.V1.z;
			p6.V1.x = p3.V1.x;
			p6.V1.y = p3.V1.z;
			p5.V2.x = p2.V2.x;
			p5.V2.y = p2.V2.z;
			p6.V2.x = p3.V2.x;
			p6.V2.y = p3.V2.z;
			break;
		default:
			p5.V0.x = p2.V0.x;
			p5.V0.y = p2.V0.y;
			p6.V0.x = p3.V0.x;
			p6.V0.y = p3.V0.y;
			p5.V1.x = p2.V1.x;
			p5.V1.y = p2.V1.y;
			p6.V1.x = p3.V1.x;
			p6.V1.y = p3.V1.y;
			p5.V2.x = p2.V2.x;
			p5.V2.y = p2.V2.y;
			p6.V2.x = p3.V2.x;
			p6.V2.y = p3.V2.y;
			break;
		}
		Vector2D p7 = p5.V1 - p5.V0;
		Vector2D p8 = p5.V2 - p5.V0;
		if (p7.DotPerp(p8) < 0.0)
		{
			Vector2D v = p5.V1;
			p5.V1 = p5.V2;
			p5.V2 = v;
		}
		Vector2D p9 = p6.V1 - p6.V0;
		p8 = p6.V2 - p6.V0;
		if (p9.DotPerp(p8) < 0.0)
		{
			Vector2D v = p6.V1;
			p6.V1 = p6.V2;
			p6.V2 = v;
		}
		bool flag = FindTriangle2Triangle2(ref p5, ref p6, out var p10);
		p4 = default;
		if (!flag)
		{
			return false;
		}
		int num4 = (p4.Quantity = p10.Quantity);
		switch (num)
		{
		case 0:
		{
			double num6 = 1.0 / p1.Normal.x;
			for (int j = 0; j < num4; j++)
			{
				p4[j] = new Vector3D(num6 * (p1.Constant - p1.Normal.y * p10[j].x - p1.Normal.z * p10[j].y), p10[j].x, p10[j].y);
			}
			break;
		}
		case 1:
		{
			double num7 = 1.0 / p1.Normal.y;
			for (int k = 0; k < num4; k++)
			{
				p4[k] = new Vector3D(p10[k].x, num7 * (p1.Constant - p1.Normal.x * p10[k].x - p1.Normal.z * p10[k].y), p10[k].y);
			}
			break;
		}
		default:
		{
			double num5 = 1.0 / p1.Normal.z;
			for (int i = 0; i < num4; i++)
			{
				p4[i] = new Vector3D(p10[i].x, p10[i].y, num5 * (p1.Constant - p1.Normal.x * p10[i].x - p1.Normal.y * p10[i].y));
			}
			break;
		}
		}
		p4.IntersectionType = IntersectionTypes.Plane;
		p4.CoplanarIntersectionType = p10.IntersectionType;
		return true;
	}

	public static bool TestTriangle3Triangle3(ref Triangle3 p1, ref Triangle3 p2, out IntersectionTypes p3)
	{
		Vector3D vector3D = p1.V1 - p1.V0;
		Vector3D vector3D2 = p1.V2 - p1.V1;
		Vector3D vector3D3 = p1.V0 - p1.V2;
		Vector3D p4 = vector3D.UnitCross(vector3D2);
		double num = p4.Dot(p1.V0);
		ProjectOntoAxis(ref p2, ref p4, out var p5, out var p6);
		if (num < p5 || num > p6)
		{
			p3 = IntersectionTypes.Empty;
			return false;
		}
		Vector3D vector3D4 = p2.V1 - p2.V0;
		Vector3D p7 = p2.V2 - p2.V1;
		Vector3D p8 = p2.V0 - p2.V2;
		Vector3D p9 = vector3D4.UnitCross(p7);
		p3 = IntersectionTypes.Empty;
		Vector3D vector3D5 = p4.UnitCross(p9);
		double p10;
		double p11;
		if (vector3D5.Dot(vector3D5) >= 1E-05)
		{
			double num2 = p9.Dot(p2.V0);
			ProjectOntoAxis(ref p1, ref p9, out p10, out p11);
			if (num2 < p10 || num2 > p11)
			{
				return false;
			}
			Vector3D p12 = vector3D.UnitCross(vector3D4);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = vector3D.UnitCross(p7);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = vector3D.UnitCross(p8);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = vector3D2.UnitCross(vector3D4);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = vector3D2.UnitCross(p7);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = vector3D2.UnitCross(p8);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = vector3D3.UnitCross(vector3D4);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = vector3D3.UnitCross(p7);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = vector3D3.UnitCross(p8);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p3 = IntersectionTypes.Other;
		}
		else
		{
			Vector3D p12 = p4.UnitCross(vector3D);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = p4.UnitCross(vector3D2);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = p4.UnitCross(vector3D3);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = p9.UnitCross(vector3D4);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = p9.UnitCross(p7);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p12 = p9.UnitCross(p8);
			ProjectOntoAxis(ref p1, ref p12, out p10, out p11);
			ProjectOntoAxis(ref p2, ref p12, out p5, out p6);
			if (p11 < p5 || p6 < p10)
			{
				return false;
			}
			p3 = IntersectionTypes.Plane;
		}
		return true;
	}

	public static bool TestTriangle3Triangle3(ref Triangle3 p1, ref Triangle3 p2)
	{
		IntersectionTypes p3;
		return TestTriangle3Triangle3(ref p1, ref p2, out p3);
	}

	public static bool FindTriangle3Triangle3(ref Triangle3 p1, ref Triangle3 p2, out Triangle3Triangle3Intr p3, bool p4 = false)
	{
		Plane3 p5 = new Plane3(ref p1.V0, ref p1.V1, ref p1.V2);
		TrianglePlaneRelations(ref p2, ref p5, out var p6, out var p7, out var p8, out var p9, out var p10, out var p11, out var p12, out var p13, out var p14);
		if (p12 == 3 || p13 == 3)
		{
			p3 = default;
			return false;
		}
		if (p14 == 3)
		{
			if (p4)
			{
				return GetCoplanarIntersection(ref p5, ref p1, ref p2, out p3);
			}
			p3 = default;
			return false;
		}
		if (p12 == 0 || p13 == 0)
		{
			if (p14 == 2)
			{
				if (p9 != 0)
				{
					return IntersectsSegment(ref p5, ref p1, ref p2.V2, ref p2.V1, p5: true, out p3);
				}
				if (p10 != 0)
				{
					return IntersectsSegment(ref p5, ref p1, ref p2.V0, ref p2.V2, p5: true, out p3);
				}
				if (p11 != 0)
				{
					return IntersectsSegment(ref p5, ref p1, ref p2.V1, ref p2.V0, p5: true, out p3);
				}
			}
			else
			{
				if (p9 == 0)
				{
					return ContainsPoint(ref p1, ref p5, ref p2.V0, out p3);
				}
				if (p10 == 0)
				{
					return ContainsPoint(ref p1, ref p5, ref p2.V1, out p3);
				}
				if (p11 == 0)
				{
					return ContainsPoint(ref p1, ref p5, ref p2.V2, out p3);
				}
			}
		}
		Plane3 p15 = new Plane3(ref p2.V0, ref p2.V1, ref p2.V2);
		if (TrianglePlaneRelationsQuick(ref p1, ref p15))
		{
			p3 = default;
			return false;
		}
		if (p14 == 0)
		{
			int num = ((p12 == 1) ? 1 : (-1));
			if (p9 == num)
			{
				double num2 = p6 / (p6 - p8);
				Vector3D p16 = p2.V0 + num2 * (p2.V2 - p2.V0);
				num2 = p6 / (p6 - p7);
				Vector3D p17 = p2.V0 + num2 * (p2.V1 - p2.V0);
				return IntersectsSegment(ref p5, ref p1, ref p16, ref p17, p5: false, out p3);
			}
			if (p10 == num)
			{
				double num2 = p7 / (p7 - p6);
				Vector3D p16 = p2.V1 + num2 * (p2.V0 - p2.V1);
				num2 = p7 / (p7 - p8);
				Vector3D p17 = p2.V1 + num2 * (p2.V2 - p2.V1);
				return IntersectsSegment(ref p5, ref p1, ref p16, ref p17, p5: false, out p3);
			}
			if (p11 == num)
			{
				double num2 = p8 / (p8 - p7);
				Vector3D p16 = p2.V2 + num2 * (p2.V1 - p2.V2);
				num2 = p8 / (p8 - p6);
				Vector3D p17 = p2.V2 + num2 * (p2.V0 - p2.V2);
				return IntersectsSegment(ref p5, ref p1, ref p16, ref p17, p5: false, out p3);
			}
		}
		else
		{
			if (p9 == 0)
			{
				double num2 = p8 / (p8 - p7);
				Vector3D p16 = p2.V2 + num2 * (p2.V1 - p2.V2);
				return IntersectsSegment(ref p5, ref p1, ref p2.V0, ref p16, p5: false, out p3);
			}
			if (p10 == 0)
			{
				double num2 = p6 / (p6 - p8);
				Vector3D p16 = p2.V0 + num2 * (p2.V2 - p2.V0);
				return IntersectsSegment(ref p5, ref p1, ref p2.V1, ref p16, p5: false, out p3);
			}
			if (p11 == 0)
			{
				double num2 = p7 / (p7 - p6);
				Vector3D p16 = p2.V1 + num2 * (p2.V0 - p2.V1);
				return IntersectsSegment(ref p5, ref p1, ref p2.V2, ref p16, p5: false, out p3);
			}
		}
		p3 = default;
		return false;
	}

	static Intersection()
	{
		_intervalThreshold = (_dotThreshold = (_distanceThreshold = 1E-05));
	}

	public static int FindSegment1Segment1(double p1, double p2, double p3, double p4, out double p5, out double p6)
	{
		p5 = (p6 = 0.0);
		double distanceThreshold = _distanceThreshold;
		if (p2 < p3 - distanceThreshold || p1 > p4 + distanceThreshold)
		{
			return 0;
		}
		if (p2 > p3 + distanceThreshold)
		{
			if (p1 < p4 - distanceThreshold)
			{
				if (p1 < p3)
				{
					p5 = p3;
				}
				else
				{
					p5 = p1;
				}
				if (p2 > p4)
				{
					p6 = p4;
				}
				else
				{
					p6 = p2;
				}
				if (p6 - p5 <= distanceThreshold)
				{
					return 1;
				}
				return 2;
			}
			p5 = p1;
			return 1;
		}
		p5 = p2;
		return 1;
	}
}
