using System;

namespace Dest.Math;

public struct Line2
{
	public Vector2D Center;

	public Vector2D Direction;

	public Line2(ref Vector2D _1, ref Vector2D _1)
	{
		Center = _1;
		Direction = _1;
	}

	public Line2(Vector2D _1, Vector2D _1)
	{
		Center = _1;
		Direction = _1;
	}

	public static Line2 CreateFromTwoPoints(ref Vector2D _1, ref Vector2D _1)
	{
		Line2 result = default;
		result.Center = _1;
		result.Direction = (_1 - _1).normalized;
		return result;
	}

	public static Line2 CreateFromTwoPoints(Vector2D _1, Vector2D _1)
	{
		Line2 result = default;
		result.Center = _1;
		result.Direction = (_1 - _1).normalized;
		return result;
	}

	public static Line2 CreatePerpToLineTrhoughPoint(Line2 _1, Vector2D _1)
	{
		Line2 result = default;
		result.Center = _1;
		result.Direction = _1.Direction.Perp();
		return result;
	}

	public static Line2 CreateBetweenAndEquidistantToPoints(Vector2D _1, Vector2D _1)
	{
		return new Line2
		{
			Center = 
			{
				x = (_1.x + _1.x) * 0.5,
				y = (_1.y + _1.y) * 0.5
			},
			Direction = 
			{
				x = _1.y - _1.y,
				y = _1.x - _1.x
			}
		};
	}

	public static Line2 CreateParallelToGivenLineAtGivenDistance(Line2 _1, double _1)
	{
		Line2 result = default;
		result.Direction = _1.Direction;
		result.Center = _1.Center + _1 * new Vector2D(_1.Direction.y, 0.0 - _1.Direction.x);
		return result;
	}

	public Vector2D Eval(double _1)
	{
		return Center + Direction * _1;
	}

	public double SignedDistanceTo(Vector2D _1)
	{
		return (_1 - Center).DotPerp(Direction);
	}

	public double DistanceTo(Vector2D _1)
	{
		return Distance.Point2Line2(ref _1, ref this);
	}

	public int QuerySide(Vector2D _1, double _1 = 1E-05)
	{
		double num = (_1 - Center).DotPerp(Direction);
		if (num < 0.0 - _1)
		{
			return -1;
		}
		if (num > _1)
		{
			return 1;
		}
		return 0;
	}

	public bool QuerySideNegative(Vector2D _1, double _1 = 1E-05)
	{
		return (_1 - Center).DotPerp(Direction) <= _1;
	}

	public bool QuerySidePositive(Vector2D _1, double _1 = 1E-05)
	{
		return (_1 - Center).DotPerp(Direction) >= 0.0 - _1;
	}

	public int QuerySide(ref Box2 _1, double _1 = 1E-05)
	{
		double value = _1.Extents.x * _1.Axis0.DotPerp(Direction);
		double value2 = _1.Extents.y * _1.Axis1.DotPerp(Direction);
		double num = System.Math.Abs(value) + System.Math.Abs(value2);
		double num2 = (_1.Center - Center).DotPerp(Direction);
		if (!(num2 < 0.0 - num + _1))
		{
			if (!(num2 > num - _1))
			{
				return 0;
			}
			return 1;
		}
		return -1;
	}

	public bool QuerySideNegative(ref Box2 _1, double _1 = 1E-05)
	{
		double value = _1.Extents.x * _1.Axis0.DotPerp(Direction);
		double value2 = _1.Extents.y * _1.Axis1.DotPerp(Direction);
		double num = System.Math.Abs(value) + System.Math.Abs(value2);
		return (_1.Center - Center).DotPerp(Direction) <= 0.0 - num + _1;
	}

	public bool QuerySidePositive(ref Box2 _1, double _1 = 1E-05)
	{
		double value = _1.Extents.x * _1.Axis0.DotPerp(Direction);
		double value2 = _1.Extents.y * _1.Axis1.DotPerp(Direction);
		double num = System.Math.Abs(value) + System.Math.Abs(value2);
		return (_1.Center - Center).DotPerp(Direction) >= num - _1;
	}

	public int QuerySide(ref AAB2 _1, double _1 = 1E-05)
	{
		Vector2D vector2D = new Vector2D(Direction.y, 0.0 - Direction.x);
		Vector2D vector2D2 = default;
		Vector2D vector2D3 = default;
		if (vector2D.x >= 0.0)
		{
			vector2D2.x = _1.Min.x;
			vector2D3.x = _1.Max.x;
		}
		else
		{
			vector2D2.x = _1.Max.x;
			vector2D3.x = _1.Min.x;
		}
		if (vector2D.y >= 0.0)
		{
			vector2D2.y = _1.Min.y;
			vector2D3.y = _1.Max.y;
		}
		else
		{
			vector2D2.y = _1.Max.y;
			vector2D3.y = _1.Min.y;
		}
		if (vector2D.Dot(vector2D2 - Center) > 0.0 - _1)
		{
			return 1;
		}
		if (vector2D.Dot(vector2D3 - Center) < _1)
		{
			return -1;
		}
		return 0;
	}

	public bool QuerySideNegative(ref AAB2 _1, double _1 = 1E-05)
	{
		Vector2D vector2D = new Vector2D(Direction.y, 0.0 - Direction.x);
		Vector2D vector2D2 = default;
		if (vector2D.x >= 0.0)
		{
			vector2D2.x = _1.Max.x;
		}
		else
		{
			vector2D2.x = _1.Min.x;
		}
		if (vector2D.y >= 0.0)
		{
			vector2D2.y = _1.Max.y;
		}
		else
		{
			vector2D2.y = _1.Min.y;
		}
		return vector2D.Dot(vector2D2 - Center) <= _1;
	}

	public bool QuerySidePositive(ref AAB2 _1, double _1 = 1E-05)
	{
		Vector2D vector2D = new Vector2D(Direction.y, 0.0 - Direction.x);
		Vector2D vector2D2 = default;
		if (vector2D.x >= 0.0)
		{
			vector2D2.x = _1.Min.x;
		}
		else
		{
			vector2D2.x = _1.Max.x;
		}
		if (vector2D.y >= 0.0)
		{
			vector2D2.y = _1.Min.y;
		}
		else
		{
			vector2D2.y = _1.Max.y;
		}
		return vector2D.Dot(vector2D2 - Center) >= 0.0 - _1;
	}

	public int QuerySide(ref Circle2 _1, double _1 = 1E-05)
	{
		double num = (_1.Center - Center).DotPerp(Direction);
		if (!(num > _1.Radius - _1))
		{
			if (!(num < 0.0 - _1.Radius + _1))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public bool QuerySideNegative(ref Circle2 _1, double _1 = 1E-05)
	{
		return (_1.Center - Center).DotPerp(Direction) <= 0.0 - _1.Radius + _1;
	}

	public bool QuerySidePositive(ref Circle2 _1, double _1 = 1E-05)
	{
		return (_1.Center - Center).DotPerp(Direction) >= _1.Radius - _1;
	}

	public Vector2D Project(Vector2D _1)
	{
		Distance.SqrPoint2Line2(ref _1, ref this, out var _2);
		return _2;
	}

	public double AngleBetweenTwoLines(Line2 _1, bool _1 = false)
	{
		double num = System.Math.Acos(Direction.Dot(_1.Direction));
		if (_1 && num > System.Math.PI / 2.0)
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
