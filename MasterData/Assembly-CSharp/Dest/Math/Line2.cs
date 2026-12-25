using System;

namespace Dest.Math;

public struct Line2
{
	public Vector2D Center;

	public Vector2D Direction;

	public Line2(ref Vector2D p1, ref Vector2D p2)
	{
		Center = p1;
		Direction = p2;
	}

	public Line2(Vector2D p1, Vector2D p2)
	{
		Center = p1;
		Direction = p2;
	}

	public static Line2 CreateFromTwoPoints(ref Vector2D p1, ref Vector2D p2)
	{
		Line2 result = default;
		result.Center = p1;
		result.Direction = (p2 - p1).normalized;
		return result;
	}

	public static Line2 CreateFromTwoPoints(Vector2D p1, Vector2D p2)
	{
		Line2 result = default;
		result.Center = p1;
		result.Direction = (p2 - p1).normalized;
		return result;
	}

	public static Line2 CreatePerpToLineTrhoughPoint(Line2 p1, Vector2D p2)
	{
		Line2 result = default;
		result.Center = p2;
		result.Direction = p1.Direction.Perp();
		return result;
	}

	public static Line2 CreateBetweenAndEquidistantToPoints(Vector2D p1, Vector2D p2)
	{
		return new Line2
		{
			Center = 
			{
				x = (p1.x + p2.x) * 0.5,
				y = (p1.y + p2.y) * 0.5
			},
			Direction = 
			{
				x = p2.y - p1.y,
				y = p1.x - p2.x
			}
		};
	}

	public static Line2 CreateParallelToGivenLineAtGivenDistance(Line2 p1, double p2)
	{
		Line2 result = default;
		result.Direction = p1.Direction;
		result.Center = p1.Center + p2 * new Vector2D(p1.Direction.y, 0.0 - p1.Direction.x);
		return result;
	}

	public Vector2D Eval(double p1)
	{
		return Center + Direction * p1;
	}

	public double SignedDistanceTo(Vector2D p1)
	{
		return (p1 - Center).DotPerp(Direction);
	}

	public double DistanceTo(Vector2D p1)
	{
		return Distance.Point2Line2(ref p1, ref this);
	}

	public int QuerySide(Vector2D p1, double p2 = 1E-05)
	{
		double num = (p1 - Center).DotPerp(Direction);
		if (num < 0.0 - p2)
		{
			return -1;
		}
		if (num > p2)
		{
			return 1;
		}
		return 0;
	}

	public bool QuerySideNegative(Vector2D p1, double p2 = 1E-05)
	{
		return (p1 - Center).DotPerp(Direction) <= p2;
	}

	public bool QuerySidePositive(Vector2D p1, double p2 = 1E-05)
	{
		return (p1 - Center).DotPerp(Direction) >= 0.0 - p2;
	}

	public int QuerySide(ref Box2 p1, double p2 = 1E-05)
	{
		double value = p1.Extents.x * p1.Axis0.DotPerp(Direction);
		double value2 = p1.Extents.y * p1.Axis1.DotPerp(Direction);
		double num = System.Math.Abs(value) + System.Math.Abs(value2);
		double num2 = (p1.Center - Center).DotPerp(Direction);
		if (!(num2 < 0.0 - num + p2))
		{
			if (!(num2 > num - p2))
			{
				return 0;
			}
			return 1;
		}
		return -1;
	}

	public bool QuerySideNegative(ref Box2 p1, double p2 = 1E-05)
	{
		double value = p1.Extents.x * p1.Axis0.DotPerp(Direction);
		double value2 = p1.Extents.y * p1.Axis1.DotPerp(Direction);
		double num = System.Math.Abs(value) + System.Math.Abs(value2);
		return (p1.Center - Center).DotPerp(Direction) <= 0.0 - num + p2;
	}

	public bool QuerySidePositive(ref Box2 p1, double p2 = 1E-05)
	{
		double value = p1.Extents.x * p1.Axis0.DotPerp(Direction);
		double value2 = p1.Extents.y * p1.Axis1.DotPerp(Direction);
		double num = System.Math.Abs(value) + System.Math.Abs(value2);
		return (p1.Center - Center).DotPerp(Direction) >= num - p2;
	}

	public int QuerySide(ref AAB2 p1, double p2 = 1E-05)
	{
		Vector2D p3 = new Vector2D(Direction.y, 0.0 - Direction.x);
		Vector2D vector2D = default;
		Vector2D vector2D2 = default;
		if (p3.x >= 0.0)
		{
			vector2D.x = p1.Min.x;
			vector2D2.x = p1.Max.x;
		}
		else
		{
			vector2D.x = p1.Max.x;
			vector2D2.x = p1.Min.x;
		}
		if (p3.y >= 0.0)
		{
			vector2D.y = p1.Min.y;
			vector2D2.y = p1.Max.y;
		}
		else
		{
			vector2D.y = p1.Max.y;
			vector2D2.y = p1.Min.y;
		}
		if (p3.Dot(vector2D - Center) > 0.0 - p2)
		{
			return 1;
		}
		if (p3.Dot(vector2D2 - Center) < p2)
		{
			return -1;
		}
		return 0;
	}

	public bool QuerySideNegative(ref AAB2 p1, double p2 = 1E-05)
	{
		Vector2D p3 = new Vector2D(Direction.y, 0.0 - Direction.x);
		Vector2D vector2D = default;
		if (p3.x >= 0.0)
		{
			vector2D.x = p1.Max.x;
		}
		else
		{
			vector2D.x = p1.Min.x;
		}
		if (p3.y >= 0.0)
		{
			vector2D.y = p1.Max.y;
		}
		else
		{
			vector2D.y = p1.Min.y;
		}
		return p3.Dot(vector2D - Center) <= p2;
	}

	public bool QuerySidePositive(ref AAB2 p1, double p2 = 1E-05)
	{
		Vector2D p3 = new Vector2D(Direction.y, 0.0 - Direction.x);
		Vector2D vector2D = default;
		if (p3.x >= 0.0)
		{
			vector2D.x = p1.Min.x;
		}
		else
		{
			vector2D.x = p1.Max.x;
		}
		if (p3.y >= 0.0)
		{
			vector2D.y = p1.Min.y;
		}
		else
		{
			vector2D.y = p1.Max.y;
		}
		return p3.Dot(vector2D - Center) >= 0.0 - p2;
	}

	public int QuerySide(ref Circle2 p1, double p2 = 1E-05)
	{
		double num = (p1.Center - Center).DotPerp(Direction);
		if (!(num > p1.Radius - p2))
		{
			if (!(num < 0.0 - p1.Radius + p2))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public bool QuerySideNegative(ref Circle2 p1, double p2 = 1E-05)
	{
		return (p1.Center - Center).DotPerp(Direction) <= 0.0 - p1.Radius + p2;
	}

	public bool QuerySidePositive(ref Circle2 p1, double p2 = 1E-05)
	{
		return (p1.Center - Center).DotPerp(Direction) >= p1.Radius - p2;
	}

	public Vector2D Project(Vector2D p1)
	{
		Distance.SqrPoint2Line2(ref p1, ref this, out var p2);
		return p2;
	}

	public double AngleBetweenTwoLines(Line2 p1, bool p2 = false)
	{
		double num = System.Math.Acos(Direction.Dot(p1.Direction));
		if (p2 && num > System.Math.PI / 2.0)
		{
			return System.Math.PI - num;
		}
		return num;
	}

	public override string ToString()
	{
		return $"[Origin: {Center.ToStringEx()} Direction: {Direction.ToStringEx()}]";
	}
}
