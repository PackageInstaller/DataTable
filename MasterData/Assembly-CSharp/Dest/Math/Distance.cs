using System;

namespace Dest.Math;

public static class Distance
{
	public static double Line2Line2(ref Line2 _1, ref Line2 _1)
	{
		return System.Math.Sqrt(SqrLine2Line2(ref _1, ref _1));
	}

	public static double Line2Line2(ref Line2 _1, ref Line2 _1, out Vector2D _1, out Vector2D _1)
	{
		return System.Math.Sqrt(SqrLine2Line2(ref _1, ref _1, out _1, out _1));
	}

	public static double SqrLine2Line2(ref Line2 _1, ref Line2 _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector2D.Dot(_1.Direction);
		double sqrMagnitude = vector2D.sqrMagnitude;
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

	public static double SqrLine2Line2(ref Line2 _1, ref Line2 _1, out Vector2D _1, out Vector2D _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector2D.Dot(_1.Direction);
		double sqrMagnitude = vector2D.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num6;
		double num7;
		double num8;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - vector2D.Dot(_1.Direction);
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
		_1 = _1.Center + num6 * _1.Direction;
		_1 = _1.Center + num7 * _1.Direction;
		return num8;
	}

	public static double Line2Ray2(ref Line2 _1, ref Ray2 _1)
	{
		return System.Math.Sqrt(SqrLine2Ray2(ref _1, ref _1));
	}

	public static double Line2Ray2(ref Line2 _1, ref Ray2 _1, out Vector2D _1, out Vector2D _1)
	{
		return System.Math.Sqrt(SqrLine2Ray2(ref _1, ref _1, out _1, out _1));
	}

	public static double SqrLine2Ray2(ref Line2 _1, ref Ray2 _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector2D.Dot(_1.Direction);
		double sqrMagnitude = vector2D.sqrMagnitude;
		double num4;
		if (System.Math.Abs(1.0 - num * num) >= 1E-05)
		{
			double num3 = 0.0 - vector2D.Dot(_1.Direction);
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

	public static double SqrLine2Ray2(ref Line2 _1, ref Ray2 _1, out Vector2D _1, out Vector2D _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector2D.Dot(_1.Direction);
		double sqrMagnitude = vector2D.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num7;
		double num5;
		double num8;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - vector2D.Dot(_1.Direction);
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
		_1 = _1.Center + num7 * _1.Direction;
		_1 = _1.Center + num5 * _1.Direction;
		return num8;
	}

	public static double Line2Segment2(ref Line2 _1, ref Segment2 _1)
	{
		return System.Math.Sqrt(SqrLine2Segment2(ref _1, ref _1));
	}

	public static double Line2Segment2(ref Line2 _1, ref Segment2 _1, out Vector2D _1, out Vector2D _1)
	{
		return System.Math.Sqrt(SqrLine2Segment2(ref _1, ref _1, out _1, out _1));
	}

	public static double SqrLine2Segment2(ref Line2 _1, ref Segment2 _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector2D.Dot(_1.Direction);
		double sqrMagnitude = vector2D.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num7;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - vector2D.Dot(_1.Direction);
			double num5 = num * num2 - num4;
			double num6 = _1.Extent * num3;
			if (num5 >= 0.0 - num6)
			{
				if (num5 <= num6)
				{
					num7 = 0.0;
				}
				else
				{
					num5 = _1.Extent;
					double num8 = 0.0 - (num * num5 + num2);
					num7 = (0.0 - num8) * num8 + num5 * (num5 + 2.0 * num4) + sqrMagnitude;
				}
			}
			else
			{
				num5 = 0.0 - _1.Extent;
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

	public static double SqrLine2Segment2(ref Line2 _1, ref Segment2 _1, out Vector2D _1, out Vector2D _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector2D.Dot(_1.Direction);
		double sqrMagnitude = vector2D.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num8;
		double num5;
		double num9;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - vector2D.Dot(_1.Direction);
			num5 = num * num2 - num4;
			double num6 = _1.Extent * num3;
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
					num5 = _1.Extent;
					num8 = 0.0 - (num * num5 + num2);
					num9 = (0.0 - num8) * num8 + num5 * (num5 + 2.0 * num4) + sqrMagnitude;
				}
			}
			else
			{
				num5 = 0.0 - _1.Extent;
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
		_1 = _1.Center + num8 * _1.Direction;
		_1 = _1.Center + num5 * _1.Direction;
		if (num9 < 0.0)
		{
			num9 = 0.0;
		}
		return num9;
	}

	public static double Point2AAB2(ref Vector2D _1, ref AAB2 _1)
	{
		double num = 0.0;
		double x = _1.x;
		if (x < _1.Min.x)
		{
			double num2 = _1.Min.x - x;
			num += num2 * num2;
		}
		else if (x > _1.Max.x)
		{
			double num2 = x - _1.Max.x;
			num += num2 * num2;
		}
		x = _1.y;
		if (x < _1.Min.y)
		{
			double num2 = _1.Min.y - x;
			num += num2 * num2;
		}
		else if (x > _1.Max.y)
		{
			double num2 = x - _1.Max.y;
			num += num2 * num2;
		}
		return System.Math.Sqrt(num);
	}

	public static double Point2AAB2(ref Vector2D _1, ref AAB2 _1, out Vector2D _1)
	{
		double num = 0.0;
		_1 = _1;
		double x = _1.x;
		if (x < _1.Min.x)
		{
			double num2 = _1.Min.x - x;
			num += num2 * num2;
			_1.x += num2;
		}
		else if (x > _1.Max.x)
		{
			double num2 = x - _1.Max.x;
			num += num2 * num2;
			_1.x -= num2;
		}
		x = _1.y;
		if (x < _1.Min.y)
		{
			double num2 = _1.Min.y - x;
			num += num2 * num2;
			_1.y += num2;
		}
		else if (x > _1.Max.y)
		{
			double num2 = x - _1.Max.y;
			num += num2 * num2;
			_1.y -= num2;
		}
		return System.Math.Sqrt(num);
	}

	public static double SqrPoint2AAB2(ref Vector2D _1, ref AAB2 _1)
	{
		double num = 0.0;
		double x = _1.x;
		if (x < _1.Min.x)
		{
			double num2 = _1.Min.x - x;
			num += num2 * num2;
		}
		else if (x > _1.Max.x)
		{
			double num2 = x - _1.Max.x;
			num += num2 * num2;
		}
		x = _1.y;
		if (x < _1.Min.y)
		{
			double num2 = _1.Min.y - x;
			num += num2 * num2;
		}
		else if (x > _1.Max.y)
		{
			double num2 = x - _1.Max.y;
			num += num2 * num2;
		}
		return num;
	}

	public static double SqrPoint2AAB2(ref Vector2D _1, ref AAB2 _1, out Vector2D _1)
	{
		double num = 0.0;
		_1 = _1;
		double x = _1.x;
		if (x < _1.Min.x)
		{
			double num2 = _1.Min.x - x;
			num += num2 * num2;
			_1.x += num2;
		}
		else if (x > _1.Max.x)
		{
			double num2 = x - _1.Max.x;
			num += num2 * num2;
			_1.x -= num2;
		}
		x = _1.y;
		if (x < _1.Min.y)
		{
			double num2 = _1.Min.y - x;
			num += num2 * num2;
			_1.y += num2;
		}
		else if (x > _1.Max.y)
		{
			double num2 = x - _1.Max.y;
			num += num2 * num2;
			_1.y -= num2;
		}
		return num;
	}

	public static double Point2Box2(ref Vector2D _1, ref Box2 _1)
	{
		return System.Math.Sqrt(SqrPoint2Box2(ref _1, ref _1));
	}

	public static double Point2Box2(ref Vector2D _1, ref Box2 _1, out Vector2D _1)
	{
		return System.Math.Sqrt(SqrPoint2Box2(ref _1, ref _1, out _1));
	}

	public static double SqrPoint2Box2(ref Vector2D _1, ref Box2 _1)
	{
		Vector2D vector2D = _1 - _1.Center;
		double num = 0.0;
		double num2 = vector2D.Dot(_1.Axis0);
		double x = _1.Extents.x;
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
		double num4 = vector2D.Dot(_1.Axis1);
		x = _1.Extents.y;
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

	public static double SqrPoint2Box2(ref Vector2D _1, ref Box2 _1, out Vector2D _1)
	{
		Vector2D vector2D = _1 - _1.Center;
		double num = 0.0;
		double num2 = vector2D.Dot(_1.Axis0);
		double x = _1.Extents.x;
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
		double num4 = vector2D.Dot(_1.Axis1);
		x = _1.Extents.y;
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
		_1 = _1.Center + num2 * _1.Axis0 + num4 * _1.Axis1;
		return num;
	}

	public static double Point2Circle2(ref Vector2D _1, ref Circle2 _1)
	{
		double num = (_1 - _1.Center).magnitude - _1.Radius;
		if (!(num > 0.0))
		{
			return 0.0;
		}
		return num;
	}

	public static double Point2Circle2(ref Vector2D _1, ref Circle2 _1, out Vector2D _1)
	{
		Vector2D vector2D = _1 - _1.Center;
		double sqrMagnitude = vector2D.sqrMagnitude;
		if (sqrMagnitude > _1.Radius * _1.Radius)
		{
			double num = System.Math.Sqrt(sqrMagnitude);
			_1 = _1.Center + vector2D * (_1.Radius / num);
			return num - _1.Radius;
		}
		_1 = _1;
		return 0.0;
	}

	public static double SqrPoint2Circle2(ref Vector2D _1, ref Circle2 _1)
	{
		double num = (_1 - _1.Center).magnitude - _1.Radius;
		if (!(num > 0.0))
		{
			return 0.0;
		}
		return num * num;
	}

	public static double SqrPoint2Circle2(ref Vector2D _1, ref Circle2 _1, out Vector2D _1)
	{
		Vector2D vector2D = _1 - _1.Center;
		double sqrMagnitude = vector2D.sqrMagnitude;
		if (sqrMagnitude > _1.Radius * _1.Radius)
		{
			double num = System.Math.Sqrt(sqrMagnitude);
			_1 = _1.Center + vector2D * (_1.Radius / num);
			double num2 = num - _1.Radius;
			return num2 * num2;
		}
		_1 = _1;
		return 0.0;
	}

	public static double Point2Line2(ref Vector2D _1, ref Line2 _1)
	{
		return System.Math.Sqrt(SqrPoint2Line2(ref _1, ref _1));
	}

	public static double Point2Line2(ref Vector2D _1, ref Line2 _1, out Vector2D _1)
	{
		return System.Math.Sqrt(SqrPoint2Line2(ref _1, ref _1, out _1));
	}

	public static double SqrPoint2Line2(ref Vector2D _1, ref Line2 _1)
	{
		Vector2D vector2D = _1 - _1.Center;
		double num = _1.Direction.Dot(vector2D);
		return (_1.Center + num * _1.Direction - _1).sqrMagnitude;
	}

	public static double SqrPoint2Line2(ref Vector2D _1, ref Line2 _1, out Vector2D _1)
	{
		Vector2D vector2D = _1 - _1.Center;
		double num = _1.Direction.Dot(vector2D);
		_1 = _1.Center + num * _1.Direction;
		return (_1 - _1).sqrMagnitude;
	}

	public static double Point2Ray2(ref Vector2D _1, ref Ray2 _1)
	{
		return System.Math.Sqrt(SqrPoint2Ray2(ref _1, ref _1));
	}

	public static double Point2Ray2(ref Vector2D _1, ref Ray2 _1, out Vector2D _1)
	{
		return System.Math.Sqrt(SqrPoint2Ray2(ref _1, ref _1, out _1));
	}

	public static double SqrPoint2Ray2(ref Vector2D _1, ref Ray2 _1)
	{
		Vector2D vector2D = _1 - _1.Center;
		double num = _1.Direction.Dot(vector2D);
		Vector2D vector2D2 = ((!(num > 0.0)) ? _1.Center : (_1.Center + num * _1.Direction));
		return (vector2D2 - _1).sqrMagnitude;
	}

	public static double SqrPoint2Ray2(ref Vector2D _1, ref Ray2 _1, out Vector2D _1)
	{
		Vector2D vector2D = _1 - _1.Center;
		double num = _1.Direction.Dot(vector2D);
		if (num > 0.0)
		{
			_1 = _1.Center + num * _1.Direction;
		}
		else
		{
			_1 = _1.Center;
		}
		return (_1 - _1).sqrMagnitude;
	}

	public static double Point2Segment2(ref Vector2D _1, ref Segment2 _1)
	{
		return System.Math.Sqrt(SqrPoint2Segment2(ref _1, ref _1));
	}

	public static double Point2Segment2(ref Vector2D _1, ref Segment2 _1, out Vector2D _1)
	{
		return System.Math.Sqrt(SqrPoint2Segment2(ref _1, ref _1, out _1));
	}

	public static double SqrPoint2Segment2(ref Vector2D _1, ref Segment2 _1)
	{
		Vector2D vector2D = _1 - _1.Center;
		double num = _1.Direction.Dot(vector2D);
		Vector2D vector2D2;
		if (0.0 - _1.Extent < num)
		{
			vector2D2 = ((!(num < _1.Extent)) ? _1.P1 : (_1.Center + num * _1.Direction));
		}
		else
		{
			vector2D2 = _1.P0;
		}
		return (vector2D2 - _1).sqrMagnitude;
	}

	public static double SqrPoint2Segment2(ref Vector2D _1, ref Segment2 _1, out Vector2D _1)
	{
		Vector2D vector2D = _1 - _1.Center;
		double num = _1.Direction.Dot(vector2D);
		if (0.0 - _1.Extent < num)
		{
			if (num < _1.Extent)
			{
				_1 = _1.Center + num * _1.Direction;
			}
			else
			{
				_1 = _1.P1;
			}
		}
		else
		{
			_1 = _1.P0;
		}
		return (_1 - _1).sqrMagnitude;
	}

	public static double Point2Triangle2(ref Vector2D _1, ref Triangle2 _1)
	{
		if (_1.Contains(_1))
		{
			return 0.0;
		}
		Segment2 _2 = new Segment2(ref _1.V0, ref _1.V1);
		double num = Point2Segment2(ref _1, ref _2);
		Segment2 _3 = new Segment2(ref _1.V1, ref _1.V2);
		double num2 = Point2Segment2(ref _1, ref _3);
		Segment2 _4 = new Segment2(ref _1.V2, ref _1.V0);
		double num3 = Point2Segment2(ref _1, ref _4);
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

	public static double Point2Triangle2(ref Vector2D _1, ref Triangle2 _1, out Vector2D _1)
	{
		if (_1.Contains(_1))
		{
			_1 = _1;
			return 0.0;
		}
		Segment2 _2 = new Segment2(ref _1.V0, ref _1.V1);
		double num = Point2Segment2(ref _1, ref _2, out var _3);
		Segment2 _4 = new Segment2(ref _1.V1, ref _1.V2);
		double num2 = Point2Segment2(ref _1, ref _4, out var _5);
		Segment2 _6 = new Segment2(ref _1.V2, ref _1.V0);
		double num3 = Point2Segment2(ref _1, ref _6, out var _7);
		if (num < num2)
		{
			if (num < num3)
			{
				_1 = _3;
				return num;
			}
			if (num2 < num3)
			{
				_1 = _5;
				return num2;
			}
			_1 = _7;
			return num3;
		}
		if (num2 < num3)
		{
			_1 = _5;
			return num2;
		}
		if (num < num3)
		{
			_1 = _3;
			return num;
		}
		_1 = _7;
		return num3;
	}

	public static double SqrPoint2Triangle2(ref Vector2D _1, ref Triangle2 _1)
	{
		if (_1.Contains(_1))
		{
			return 0.0;
		}
		Segment2 _2 = new Segment2(ref _1.V0, ref _1.V1);
		double num = SqrPoint2Segment2(ref _1, ref _2);
		Segment2 _3 = new Segment2(ref _1.V1, ref _1.V2);
		double num2 = SqrPoint2Segment2(ref _1, ref _3);
		Segment2 _4 = new Segment2(ref _1.V2, ref _1.V0);
		double num3 = SqrPoint2Segment2(ref _1, ref _4);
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

	public static double SqrPoint2Triangle2(ref Vector2D _1, ref Triangle2 _1, out Vector2D _1)
	{
		if (_1.Contains(_1))
		{
			_1 = _1;
			return 0.0;
		}
		Segment2 _2 = new Segment2(ref _1.V0, ref _1.V1);
		double num = SqrPoint2Segment2(ref _1, ref _2, out var _3);
		Segment2 _4 = new Segment2(ref _1.V1, ref _1.V2);
		double num2 = SqrPoint2Segment2(ref _1, ref _4, out var _5);
		Segment2 _6 = new Segment2(ref _1.V2, ref _1.V0);
		double num3 = SqrPoint2Segment2(ref _1, ref _6, out var _7);
		if (num < num2)
		{
			if (num < num3)
			{
				_1 = _3;
				return num;
			}
			if (num2 < num3)
			{
				_1 = _5;
				return num2;
			}
			_1 = _7;
			return num3;
		}
		if (num2 < num3)
		{
			_1 = _5;
			return num2;
		}
		if (num < num3)
		{
			_1 = _3;
			return num;
		}
		_1 = _7;
		return num3;
	}

	public static double Ray2Ray2(ref Ray2 _1, ref Ray2 _1)
	{
		Vector2D _2;
		Vector2D _3;
		return System.Math.Sqrt(SqrRay2Ray2(ref _1, ref _1, out _2, out _3));
	}

	public static double Ray2Ray2(ref Ray2 _1, ref Ray2 _1, out Vector2D _1, out Vector2D _1)
	{
		return System.Math.Sqrt(SqrRay2Ray2(ref _1, ref _1, out _1, out _1));
	}

	public static double SqrRay2Ray2(ref Ray2 _1, ref Ray2 _1)
	{
		Vector2D _2;
		Vector2D _3;
		return SqrRay2Ray2(ref _1, ref _1, out _2, out _3);
	}

	public static double SqrRay2Ray2(ref Ray2 _1, ref Ray2 _1, out Vector2D _1, out Vector2D _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector2D.Dot(_1.Direction);
		double sqrMagnitude = vector2D.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num5;
		double num6;
		double num8;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - vector2D.Dot(_1.Direction);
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
			double num4 = 0.0 - vector2D.Dot(_1.Direction);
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
		_1 = _1.Center + num5 * _1.Direction;
		_1 = _1.Center + num6 * _1.Direction;
		if (num8 < 0.0)
		{
			num8 = 0.0;
		}
		return num8;
	}

	public static double Ray2Segment2(ref Ray2 _1, ref Segment2 _1)
	{
		Vector2D _2;
		Vector2D _3;
		return System.Math.Sqrt(SqrRay2Segment2(ref _1, ref _1, out _2, out _3));
	}

	public static double Ray2Segment2(ref Ray2 _1, ref Segment2 _1, out Vector2D _1, out Vector2D _1)
	{
		return System.Math.Sqrt(SqrRay2Segment2(ref _1, ref _1, out _1, out _1));
	}

	public static double SqrRay2Segment2(ref Ray2 _1, ref Segment2 _1)
	{
		Vector2D _2;
		Vector2D _3;
		return SqrRay2Segment2(ref _1, ref _1, out _2, out _3);
	}

	public static double SqrRay2Segment2(ref Ray2 _1, ref Segment2 _1, out Vector2D _1, out Vector2D _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector2D.Dot(_1.Direction);
		double num3 = 0.0 - vector2D.Dot(_1.Direction);
		double sqrMagnitude = vector2D.sqrMagnitude;
		double num4 = System.Math.Abs(1.0 - num * num);
		double num5;
		double num6;
		double num9;
		if (num4 >= 1E-05)
		{
			num5 = num * num3 - num2;
			num6 = num * num2 - num3;
			double num7 = _1.Extent * num4;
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
						num6 = _1.Extent;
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
					num6 = 0.0 - _1.Extent;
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
				num5 = 0.0 - ((0.0 - num) * _1.Extent + num2);
				if (num5 > 0.0)
				{
					num6 = 0.0 - _1.Extent;
					num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else
				{
					num5 = 0.0;
					num6 = 0.0 - num3;
					if (num6 < 0.0 - _1.Extent)
					{
						num6 = 0.0 - _1.Extent;
					}
					else if (num6 > _1.Extent)
					{
						num6 = _1.Extent;
					}
					num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
			}
			else if (num6 <= num7)
			{
				num5 = 0.0;
				num6 = 0.0 - num3;
				if (num6 < 0.0 - _1.Extent)
				{
					num6 = 0.0 - _1.Extent;
				}
				else if (num6 > _1.Extent)
				{
					num6 = _1.Extent;
				}
				num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
			}
			else
			{
				num5 = 0.0 - (num * _1.Extent + num2);
				if (num5 > 0.0)
				{
					num6 = _1.Extent;
					num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else
				{
					num5 = 0.0;
					num6 = 0.0 - num3;
					if (num6 < 0.0 - _1.Extent)
					{
						num6 = 0.0 - _1.Extent;
					}
					else if (num6 > _1.Extent)
					{
						num6 = _1.Extent;
					}
					num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
			}
		}
		else
		{
			num6 = ((!(num > 0.0)) ? _1.Extent : (0.0 - _1.Extent));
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
		_1 = _1.Center + num5 * _1.Direction;
		_1 = _1.Center + num6 * _1.Direction;
		if (num9 < 0.0)
		{
			num9 = 0.0;
		}
		return num9;
	}

	public static double Segment2Segment2(ref Segment2 _1, ref Segment2 _1)
	{
		Vector2D _2;
		Vector2D _3;
		return System.Math.Sqrt(SqrSegment2Segment2(ref _1, ref _1, out _2, out _3));
	}

	public static double Segment2Segment2(ref Segment2 _1, ref Segment2 _1, out Vector2D _1, out Vector2D _1)
	{
		return System.Math.Sqrt(SqrSegment2Segment2(ref _1, ref _1, out _1, out _1));
	}

	public static double SqrSegment2Segment2(ref Segment2 _1, ref Segment2 _1)
	{
		Vector2D _2;
		Vector2D _3;
		return SqrSegment2Segment2(ref _1, ref _1, out _2, out _3);
	}

	public static double SqrSegment2Segment2(ref Segment2 _1, ref Segment2 _1, out Vector2D _1, out Vector2D _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector2D.Dot(_1.Direction);
		double num3 = 0.0 - vector2D.Dot(_1.Direction);
		double sqrMagnitude = vector2D.sqrMagnitude;
		double num4 = System.Math.Abs(1.0 - num * num);
		double num5;
		double num6;
		double num10;
		if (num4 >= 1E-05)
		{
			num5 = num * num3 - num2;
			num6 = num * num2 - num3;
			double num7 = _1.Extent * num4;
			double num8 = _1.Extent * num4;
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
							num6 = _1.Extent;
							double num11 = 0.0 - (num * num6 + num2);
							if (num11 < 0.0 - _1.Extent)
							{
								num5 = 0.0 - _1.Extent;
								num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
							}
							else if (num11 <= _1.Extent)
							{
								num5 = num11;
								num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
							}
							else
							{
								num5 = _1.Extent;
								num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
							}
						}
					}
					else
					{
						num6 = 0.0 - _1.Extent;
						double num11 = 0.0 - (num * num6 + num2);
						if (num11 < 0.0 - _1.Extent)
						{
							num5 = 0.0 - _1.Extent;
							num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else if (num11 <= _1.Extent)
						{
							num5 = num11;
							num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else
						{
							num5 = _1.Extent;
							num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
					}
				}
				else if (num6 >= 0.0 - num8)
				{
					if (num6 <= num8)
					{
						num5 = _1.Extent;
						double num12 = 0.0 - (num * num5 + num3);
						if (num12 < 0.0 - _1.Extent)
						{
							num6 = 0.0 - _1.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else if (num12 <= _1.Extent)
						{
							num6 = num12;
							num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else
						{
							num6 = _1.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
					}
					else
					{
						num6 = _1.Extent;
						double num11 = 0.0 - (num * num6 + num2);
						if (num11 < 0.0 - _1.Extent)
						{
							num5 = 0.0 - _1.Extent;
							num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else if (num11 <= _1.Extent)
						{
							num5 = num11;
							num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else
						{
							num5 = _1.Extent;
							double num12 = 0.0 - (num * num5 + num3);
							if (num12 < 0.0 - _1.Extent)
							{
								num6 = 0.0 - _1.Extent;
								num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
							}
							else if (num12 <= _1.Extent)
							{
								num6 = num12;
								num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
							}
							else
							{
								num6 = _1.Extent;
								num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
							}
						}
					}
				}
				else
				{
					num6 = 0.0 - _1.Extent;
					double num11 = 0.0 - (num * num6 + num2);
					if (num11 < 0.0 - _1.Extent)
					{
						num5 = 0.0 - _1.Extent;
						num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else if (num11 <= _1.Extent)
					{
						num5 = num11;
						num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else
					{
						num5 = _1.Extent;
						double num12 = 0.0 - (num * num5 + num3);
						if (num12 > _1.Extent)
						{
							num6 = _1.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else if (num12 >= 0.0 - _1.Extent)
						{
							num6 = num12;
							num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else
						{
							num6 = 0.0 - _1.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
					}
				}
			}
			else if (num6 >= 0.0 - num8)
			{
				if (num6 <= num8)
				{
					num5 = 0.0 - _1.Extent;
					double num12 = 0.0 - (num * num5 + num3);
					if (num12 < 0.0 - _1.Extent)
					{
						num6 = 0.0 - _1.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else if (num12 <= _1.Extent)
					{
						num6 = num12;
						num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else
					{
						num6 = _1.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
				}
				else
				{
					num6 = _1.Extent;
					double num11 = 0.0 - (num * num6 + num2);
					if (num11 > _1.Extent)
					{
						num5 = _1.Extent;
						num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else if (num11 >= 0.0 - _1.Extent)
					{
						num5 = num11;
						num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else
					{
						num5 = 0.0 - _1.Extent;
						double num12 = 0.0 - (num * num5 + num3);
						if (num12 < 0.0 - _1.Extent)
						{
							num6 = 0.0 - _1.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else if (num12 <= _1.Extent)
						{
							num6 = num12;
							num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else
						{
							num6 = _1.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
					}
				}
			}
			else
			{
				num6 = 0.0 - _1.Extent;
				double num11 = 0.0 - (num * num6 + num2);
				if (num11 > _1.Extent)
				{
					num5 = _1.Extent;
					num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else if (num11 >= 0.0 - _1.Extent)
				{
					num5 = num11;
					num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else
				{
					num5 = 0.0 - _1.Extent;
					double num12 = 0.0 - (num * num5 + num3);
					if (num12 < 0.0 - _1.Extent)
					{
						num6 = 0.0 - _1.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else if (num12 <= _1.Extent)
					{
						num6 = num12;
						num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else
					{
						num6 = _1.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
				}
			}
		}
		else
		{
			double num13 = _1.Extent + _1.Extent;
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
			num6 = (0.0 - num14) * num16 * _1.Extent / num13;
			num5 = num16 + num14 * num6;
			num10 = num16 * (num16 + 2.0 * num15) + sqrMagnitude;
		}
		_1 = _1.Center + num5 * _1.Direction;
		_1 = _1.Center + num6 * _1.Direction;
		if (num10 < 0.0)
		{
			num10 = 0.0;
		}
		return num10;
	}

	private static void Face(ref Box3 _1, ref double _1, int _1, int _1, int _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, ref double _1)
	{
		Vector3D vector3D = new Vector3D
		{
			[_1] = _1[_1] + _1.Extents[_1],
			[_1] = _1[_1] + _1.Extents[_1]
		};
		double num3;
		double num2;
		if (_1[_1] * vector3D[_1] >= _1[_1] * _1[_1])
		{
			if (_1[_1] * vector3D[_1] >= _1[_1] * _1[_1])
			{
				_1[_1] = _1.Extents[_1];
				double num = 1.0 / _1[_1];
				_1[_1] -= _1[_1] * _1[_1] * num;
				_1[_1] -= _1[_1] * _1[_1] * num;
				_1 = (0.0 - _1[_1]) * num;
				return;
			}
			num2 = _1[_1] * _1[_1] + _1[_1] * _1[_1];
			num3 = num2 * vector3D[_1] - _1[_1] * (_1[_1] * _1[_1] + _1[_1] * vector3D[_1]);
			if (num3 <= 2.0 * num2 * _1.Extents[_1])
			{
				double num4 = num3 / num2;
				num2 += _1[_1] * _1[_1];
				num3 = vector3D[_1] - num4;
				double num5 = _1[_1] * _1[_1] + _1[_1] * num3 + _1[_1] * vector3D[_1];
				double num6 = (0.0 - num5) / num2;
				_1 += _1[_1] * _1[_1] + num3 * num3 + vector3D[_1] * vector3D[_1] + num5 * num6;
				_1 = num6;
				_1[_1] = _1.Extents[_1];
				_1[_1] = num4 - _1.Extents[_1];
				_1[_1] = 0.0 - _1.Extents[_1];
			}
			else
			{
				num2 += _1[_1] * _1[_1];
				double num5 = _1[_1] * _1[_1] + _1[_1] * _1[_1] + _1[_1] * vector3D[_1];
				double num6 = (0.0 - num5) / num2;
				_1 += _1[_1] * _1[_1] + _1[_1] * _1[_1] + vector3D[_1] * vector3D[_1] + num5 * num6;
				_1 = num6;
				_1[_1] = _1.Extents[_1];
				_1[_1] = _1.Extents[_1];
				_1[_1] = 0.0 - _1.Extents[_1];
			}
			return;
		}
		if (_1[_1] * vector3D[_1] >= _1[_1] * _1[_1])
		{
			num2 = _1[_1] * _1[_1] + _1[_1] * _1[_1];
			num3 = num2 * vector3D[_1] - _1[_1] * (_1[_1] * _1[_1] + _1[_1] * vector3D[_1]);
			if (num3 <= 2.0 * num2 * _1.Extents[_1])
			{
				double num4 = num3 / num2;
				num2 += _1[_1] * _1[_1];
				num3 = vector3D[_1] - num4;
				double num5 = _1[_1] * _1[_1] + _1[_1] * vector3D[_1] + _1[_1] * num3;
				double num6 = (0.0 - num5) / num2;
				_1 += _1[_1] * _1[_1] + vector3D[_1] * vector3D[_1] + num3 * num3 + num5 * num6;
				_1 = num6;
				_1[_1] = _1.Extents[_1];
				_1[_1] = 0.0 - _1.Extents[_1];
				_1[_1] = num4 - _1.Extents[_1];
			}
			else
			{
				num2 += _1[_1] * _1[_1];
				double num5 = _1[_1] * _1[_1] + _1[_1] * vector3D[_1] + _1[_1] * _1[_1];
				double num6 = (0.0 - num5) / num2;
				_1 += _1[_1] * _1[_1] + vector3D[_1] * vector3D[_1] + _1[_1] * _1[_1] + num5 * num6;
				_1 = num6;
				_1[_1] = _1.Extents[_1];
				_1[_1] = 0.0 - _1.Extents[_1];
				_1[_1] = _1.Extents[_1];
			}
			return;
		}
		num2 = _1[_1] * _1[_1] + _1[_1] * _1[_1];
		num3 = num2 * vector3D[_1] - _1[_1] * (_1[_1] * _1[_1] + _1[_1] * vector3D[_1]);
		if (num3 >= 0.0)
		{
			if (num3 <= 2.0 * num2 * _1.Extents[_1])
			{
				double num4 = num3 / num2;
				num2 += _1[_1] * _1[_1];
				num3 = vector3D[_1] - num4;
				double num5 = _1[_1] * _1[_1] + _1[_1] * num3 + _1[_1] * vector3D[_1];
				double num6 = (0.0 - num5) / num2;
				_1 += _1[_1] * _1[_1] + num3 * num3 + vector3D[_1] * vector3D[_1] + num5 * num6;
				_1 = num6;
				_1[_1] = _1.Extents[_1];
				_1[_1] = num4 - _1.Extents[_1];
				_1[_1] = 0.0 - _1.Extents[_1];
			}
			else
			{
				num2 += _1[_1] * _1[_1];
				double num5 = _1[_1] * _1[_1] + _1[_1] * _1[_1] + _1[_1] * vector3D[_1];
				double num6 = (0.0 - num5) / num2;
				_1 += _1[_1] * _1[_1] + _1[_1] * _1[_1] + vector3D[_1] * vector3D[_1] + num5 * num6;
				_1 = num6;
				_1[_1] = _1.Extents[_1];
				_1[_1] = _1.Extents[_1];
				_1[_1] = 0.0 - _1.Extents[_1];
			}
			return;
		}
		num2 = _1[_1] * _1[_1] + _1[_1] * _1[_1];
		num3 = num2 * vector3D[_1] - _1[_1] * (_1[_1] * _1[_1] + _1[_1] * vector3D[_1]);
		if (num3 >= 0.0)
		{
			if (num3 <= 2.0 * num2 * _1.Extents[_1])
			{
				double num4 = num3 / num2;
				num2 += _1[_1] * _1[_1];
				num3 = vector3D[_1] - num4;
				double num5 = _1[_1] * _1[_1] + _1[_1] * vector3D[_1] + _1[_1] * num3;
				double num6 = (0.0 - num5) / num2;
				_1 += _1[_1] * _1[_1] + vector3D[_1] * vector3D[_1] + num3 * num3 + num5 * num6;
				_1 = num6;
				_1[_1] = _1.Extents[_1];
				_1[_1] = 0.0 - _1.Extents[_1];
				_1[_1] = num4 - _1.Extents[_1];
			}
			else
			{
				num2 += _1[_1] * _1[_1];
				double num5 = _1[_1] * _1[_1] + _1[_1] * vector3D[_1] + _1[_1] * _1[_1];
				double num6 = (0.0 - num5) / num2;
				_1 += _1[_1] * _1[_1] + vector3D[_1] * vector3D[_1] + _1[_1] * _1[_1] + num5 * num6;
				_1 = num6;
				_1[_1] = _1.Extents[_1];
				_1[_1] = 0.0 - _1.Extents[_1];
				_1[_1] = _1.Extents[_1];
			}
		}
		else
		{
			num2 += _1[_1] * _1[_1];
			double num5 = _1[_1] * _1[_1] + _1[_1] * vector3D[_1] + _1[_1] * vector3D[_1];
			double num6 = (0.0 - num5) / num2;
			_1 += _1[_1] * _1[_1] + vector3D[_1] * vector3D[_1] + vector3D[_1] * vector3D[_1] + num5 * num6;
			_1 = num6;
			_1[_1] = _1.Extents[_1];
			_1[_1] = 0.0 - _1.Extents[_1];
			_1[_1] = 0.0 - _1.Extents[_1];
		}
	}

	private static void CaseNoZeros(ref Box3 _1, ref double _1, ref Vector3D _1, ref Vector3D _1, ref double _1)
	{
		Vector3D _2 = new Vector3D(_1.x - _1.Extents[0], _1.y - _1.Extents[1], _1.z - _1.Extents[2]);
		double num = _1.x * _2.y;
		if (_1.y * _2.x >= num)
		{
			double num2 = _1.z * _2.x;
			double num3 = _1.x * _2.z;
			if (num2 >= num3)
			{
				Face(ref _1, ref _1, 0, 1, 2, ref _1, ref _1, ref _2, ref _1);
			}
			else
			{
				Face(ref _1, ref _1, 2, 0, 1, ref _1, ref _1, ref _2, ref _1);
			}
		}
		else
		{
			double num4 = _1.z * _2.y;
			double num5 = _1.y * _2.z;
			if (num4 >= num5)
			{
				Face(ref _1, ref _1, 1, 2, 0, ref _1, ref _1, ref _2, ref _1);
			}
			else
			{
				Face(ref _1, ref _1, 2, 0, 1, ref _1, ref _1, ref _2, ref _1);
			}
		}
	}

	private static void Case0(ref Box3 _1, ref double _1, int _1, int _1, int _1, ref Vector3D _1, ref Vector3D _1, ref double _1)
	{
		double num = _1[_1] - _1.Extents[_1];
		double num2 = _1[_1] - _1.Extents[_1];
		double num3 = _1[_1] * num;
		double num4 = _1[_1] * num2;
		if (num3 >= num4)
		{
			_1[_1] = _1.Extents[_1];
			double num5 = _1[_1] + _1.Extents[_1];
			double num6 = num3 - _1[_1] * num5;
			if (num6 >= 0.0)
			{
				double num7 = 1.0 / (_1[_1] * _1[_1] + _1[_1] * _1[_1]);
				_1 += num6 * num6 * num7;
				_1[_1] = 0.0 - _1.Extents[_1];
				_1 = (0.0 - (_1[_1] * num + _1[_1] * num5)) * num7;
			}
			else
			{
				double num8 = 1.0 / _1[_1];
				_1[_1] -= num3 * num8;
				_1 = (0.0 - num) * num8;
			}
		}
		else
		{
			_1[_1] = _1.Extents[_1];
			double num9 = _1[_1] + _1.Extents[_1];
			double num6 = num4 - _1[_1] * num9;
			if (num6 >= 0.0)
			{
				double num7 = 1.0 / (_1[_1] * _1[_1] + _1[_1] * _1[_1]);
				_1 += num6 * num6 * num7;
				_1[_1] = 0.0 - _1.Extents[_1];
				_1 = (0.0 - (_1[_1] * num9 + _1[_1] * num2)) * num7;
			}
			else
			{
				double num8 = 1.0 / _1[_1];
				_1[_1] -= num4 * num8;
				_1 = (0.0 - num2) * num8;
			}
		}
		if (_1[_1] < 0.0 - _1.Extents[_1])
		{
			double num6 = _1[_1] + _1.Extents[_1];
			_1 += num6 * num6;
			_1[_1] = 0.0 - _1.Extents[_1];
		}
		else if (_1[_1] > _1.Extents[_1])
		{
			double num6 = _1[_1] - _1.Extents[_1];
			_1 += num6 * num6;
			_1[_1] = _1.Extents[_1];
		}
	}

	private static void Case00(ref Box3 _1, ref double _1, int _1, int _1, int _1, ref Vector3D _1, ref Vector3D _1, ref double _1)
	{
		_1 = (_1.Extents[_1] - _1[_1]) / _1[_1];
		_1[_1] = _1.Extents[_1];
		if (_1[_1] < 0.0 - _1.Extents[_1])
		{
			double num = _1[_1] + _1.Extents[_1];
			_1 += num * num;
			_1[_1] = 0.0 - _1.Extents[_1];
		}
		else if (_1[_1] > _1.Extents[_1])
		{
			double num = _1[_1] - _1.Extents[_1];
			_1 += num * num;
			_1[_1] = _1.Extents[_1];
		}
		if (_1[_1] < 0.0 - _1.Extents[_1])
		{
			double num = _1[_1] + _1.Extents[_1];
			_1 += num * num;
			_1[_1] = 0.0 - _1.Extents[_1];
		}
		else if (_1[_1] > _1.Extents[_1])
		{
			double num = _1[_1] - _1.Extents[_1];
			_1 += num * num;
			_1[_1] = _1.Extents[_1];
		}
	}

	private static void Case000(ref Box3 _1, ref double _1, ref Vector3D _1, ref double _1)
	{
		if (_1.x < 0.0 - _1.Extents[0])
		{
			double num = _1.x + _1.Extents[0];
			_1 += num * num;
			_1.x = 0.0 - _1.Extents[0];
		}
		else if (_1.x > _1.Extents[0])
		{
			double num = _1.x - _1.Extents[0];
			_1 += num * num;
			_1.x = _1.Extents[0];
		}
		if (_1.y < 0.0 - _1.Extents[1])
		{
			double num = _1.y + _1.Extents[1];
			_1 += num * num;
			_1.y = 0.0 - _1.Extents[1];
		}
		else if (_1.y > _1.Extents[1])
		{
			double num = _1.y - _1.Extents[1];
			_1 += num * num;
			_1.y = _1.Extents[1];
		}
		if (_1.z < 0.0 - _1.Extents[2])
		{
			double num = _1.z + _1.Extents[2];
			_1 += num * num;
			_1.z = 0.0 - _1.Extents[2];
		}
		else if (_1.z > _1.Extents[2])
		{
			double num = _1.z - _1.Extents[2];
			_1 += num * num;
			_1.z = _1.Extents[2];
		}
	}

	public static double Line3Box3(ref Line3 _1, ref Box3 _1, out Line3Box3Dist _1)
	{
		return System.Math.Sqrt(SqrLine3Box3(ref _1, ref _1, out _1));
	}

	public static double Line3Box3(ref Line3 _1, ref Box3 _1)
	{
		Line3Box3Dist _2;
		return System.Math.Sqrt(SqrLine3Box3(ref _1, ref _1, out _2));
	}

	public static double SqrLine3Box3(ref Line3 _1, ref Box3 _1, out Line3Box3Dist _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		Vector3D _2 = new Vector3D(vector3D.Dot(_1.Axis0), vector3D.Dot(_1.Axis1), vector3D.Dot(_1.Axis2));
		Vector3D _3 = new Vector3D(_1.Direction.Dot(_1.Axis0), _1.Direction.Dot(_1.Axis1), _1.Direction.Dot(_1.Axis2));
		bool flag;
		if (_3.x < 0.0)
		{
			_2.x = 0.0 - _2.x;
			_3.x = 0.0 - _3.x;
			flag = true;
		}
		else
		{
			flag = false;
		}
		bool flag2;
		if (_3.y < 0.0)
		{
			_2.y = 0.0 - _2.y;
			_3.y = 0.0 - _3.y;
			flag2 = true;
		}
		else
		{
			flag2 = false;
		}
		bool flag3;
		if (_3.z < 0.0)
		{
			_2.z = 0.0 - _2.z;
			_3.z = 0.0 - _3.z;
			flag3 = true;
		}
		else
		{
			flag3 = false;
		}
		double _4 = 0.0;
		double _5 = 0.0;
		if (_3.x > 0.0)
		{
			if (_3.y > 0.0)
			{
				if (_3.z > 0.0)
				{
					CaseNoZeros(ref _1, ref _5, ref _2, ref _3, ref _4);
				}
				else
				{
					Case0(ref _1, ref _5, 0, 1, 2, ref _2, ref _3, ref _4);
				}
			}
			else if (_3.z > 0.0)
			{
				Case0(ref _1, ref _5, 0, 2, 1, ref _2, ref _3, ref _4);
			}
			else
			{
				Case00(ref _1, ref _5, 0, 1, 2, ref _2, ref _3, ref _4);
			}
		}
		else if (_3.y > 0.0)
		{
			if (_3.z > 0.0)
			{
				Case0(ref _1, ref _5, 1, 2, 0, ref _2, ref _3, ref _4);
			}
			else
			{
				Case00(ref _1, ref _5, 1, 0, 2, ref _2, ref _3, ref _4);
			}
		}
		else if (_3.z > 0.0)
		{
			Case00(ref _1, ref _5, 2, 0, 1, ref _2, ref _3, ref _4);
		}
		else
		{
			Case000(ref _1, ref _5, ref _2, ref _4);
		}
		Vector3D closestPoint = _1.Center + _5 * _1.Direction;
		Vector3D center = _1.Center;
		if (flag)
		{
			_2.x = 0.0 - _2.x;
		}
		center += _2.x * _1.Axis0;
		if (flag2)
		{
			_2.y = 0.0 - _2.y;
		}
		center += _2.y * _1.Axis1;
		if (flag3)
		{
			_2.z = 0.0 - _2.z;
		}
		center += _2.z * _1.Axis2;
		_1.ClosestPoint0 = closestPoint;
		_1.ClosestPoint1 = center;
		_1.LineParameter = _5;
		return _4;
	}

	public static double SqrLine3Box3(ref Line3 _1, ref Box3 _1)
	{
		Line3Box3Dist _2;
		return SqrLine3Box3(ref _1, ref _1, out _2);
	}

	public static double Line3Line3(ref Line3 _1, ref Line3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return System.Math.Sqrt(SqrLine3Line3(ref _1, ref _1, out _2, out _3));
	}

	public static double Line3Line3(ref Line3 _1, ref Line3 _1, out Vector3D _1, out Vector3D _1)
	{
		return System.Math.Sqrt(SqrLine3Line3(ref _1, ref _1, out _1, out _1));
	}

	public static double SqrLine3Line3(ref Line3 _1, ref Line3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return SqrLine3Line3(ref _1, ref _1, out _2, out _3);
	}

	public static double SqrLine3Line3(ref Line3 _1, ref Line3 _1, out Vector3D _1, out Vector3D _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector3D.Dot(_1.Direction);
		double sqrMagnitude = vector3D.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num6;
		double num7;
		double num8;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - vector3D.Dot(_1.Direction);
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
		_1 = _1.Center + num6 * _1.Direction;
		_1 = _1.Center + num7 * _1.Direction;
		if (num8 < 0.0)
		{
			num8 = 0.0;
		}
		return num8;
	}

	public static double Line3Ray3(ref Line3 _1, ref Ray3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return System.Math.Sqrt(SqrLine3Ray3(ref _1, ref _1, out _2, out _3));
	}

	public static double Line3Ray3(ref Line3 _1, ref Ray3 _1, out Vector3D _1, out Vector3D _1)
	{
		return System.Math.Sqrt(SqrLine3Ray3(ref _1, ref _1, out _1, out _1));
	}

	public static double SqrLine3Ray3(ref Line3 _1, ref Ray3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return SqrLine3Ray3(ref _1, ref _1, out _2, out _3);
	}

	public static double SqrLine3Ray3(ref Line3 _1, ref Ray3 _1, out Vector3D _1, out Vector3D _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector3D.Dot(_1.Direction);
		double sqrMagnitude = vector3D.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num7;
		double num5;
		double num8;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - vector3D.Dot(_1.Direction);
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
		_1 = _1.Center + num7 * _1.Direction;
		_1 = _1.Center + num5 * _1.Direction;
		if (num8 < 0.0)
		{
			num8 = 0.0;
		}
		return num8;
	}

	public static double Line3Segment3(ref Line3 _1, ref Segment3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return System.Math.Sqrt(SqrLine3Segment3(ref _1, ref _1, out _2, out _3));
	}

	public static double Line3Segment3(ref Line3 _1, ref Segment3 _1, out Vector3D _1, out Vector3D _1)
	{
		return System.Math.Sqrt(SqrLine3Segment3(ref _1, ref _1, out _1, out _1));
	}

	public static double SqrLine3Segment3(ref Line3 _1, ref Segment3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return SqrLine3Segment3(ref _1, ref _1, out _2, out _3);
	}

	public static double SqrLine3Segment3(ref Line3 _1, ref Segment3 _1, out Vector3D _1, out Vector3D _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector3D.Dot(_1.Direction);
		double sqrMagnitude = vector3D.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num8;
		double num5;
		double num9;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - vector3D.Dot(_1.Direction);
			num5 = num * num2 - num4;
			double num6 = _1.Extent * num3;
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
					num5 = _1.Extent;
					num8 = 0.0 - (num * num5 + num2);
					num9 = (0.0 - num8) * num8 + num5 * (num5 + 2.0 * num4) + sqrMagnitude;
				}
			}
			else
			{
				num5 = 0.0 - _1.Extent;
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
		_1 = _1.Center + num8 * _1.Direction;
		_1 = _1.Center + num5 * _1.Direction;
		if (num9 < 0.0)
		{
			num9 = 0.0;
		}
		return num9;
	}

	public static double Point3AAB3(ref Vector3D _1, ref AAB3 _1)
	{
		double num = 0.0;
		double x = _1.x;
		if (x < _1.Min.x)
		{
			double num2 = _1.Min.x - x;
			num += num2 * num2;
		}
		else if (x > _1.Max.x)
		{
			double num2 = x - _1.Max.x;
			num += num2 * num2;
		}
		x = _1.y;
		if (x < _1.Min.y)
		{
			double num2 = _1.Min.y - x;
			num += num2 * num2;
		}
		else if (x > _1.Max.y)
		{
			double num2 = x - _1.Max.y;
			num += num2 * num2;
		}
		x = _1.z;
		if (x < _1.Min.z)
		{
			double num2 = _1.Min.z - x;
			num += num2 * num2;
		}
		else if (x > _1.Max.z)
		{
			double num2 = x - _1.Max.z;
			num += num2 * num2;
		}
		return System.Math.Sqrt(num);
	}

	public static double Point3AAB3(ref Vector3D _1, ref AAB3 _1, out Vector3D _1)
	{
		double num = 0.0;
		_1 = _1;
		double x = _1.x;
		if (x < _1.Min.x)
		{
			double num2 = _1.Min.x - x;
			num += num2 * num2;
			_1.x += num2;
		}
		else if (x > _1.Max.x)
		{
			double num2 = x - _1.Max.x;
			num += num2 * num2;
			_1.x -= num2;
		}
		x = _1.y;
		if (x < _1.Min.y)
		{
			double num2 = _1.Min.y - x;
			num += num2 * num2;
			_1.y += num2;
		}
		else if (x > _1.Max.y)
		{
			double num2 = x - _1.Max.y;
			num += num2 * num2;
			_1.y -= num2;
		}
		x = _1.z;
		if (x < _1.Min.z)
		{
			double num2 = _1.Min.z - x;
			num += num2 * num2;
			_1.z += num2;
		}
		else if (x > _1.Max.z)
		{
			double num2 = x - _1.Max.z;
			num += num2 * num2;
			_1.z -= num2;
		}
		return System.Math.Sqrt(num);
	}

	public static double SqrPoint3AAB3(ref Vector3D _1, ref AAB3 _1)
	{
		double num = 0.0;
		double x = _1.x;
		if (x < _1.Min.x)
		{
			double num2 = _1.Min.x - x;
			num += num2 * num2;
		}
		else if (x > _1.Max.x)
		{
			double num2 = x - _1.Max.x;
			num += num2 * num2;
		}
		x = _1.y;
		if (x < _1.Min.y)
		{
			double num2 = _1.Min.y - x;
			num += num2 * num2;
		}
		else if (x > _1.Max.y)
		{
			double num2 = x - _1.Max.y;
			num += num2 * num2;
		}
		x = _1.z;
		if (x < _1.Min.z)
		{
			double num2 = _1.Min.z - x;
			num += num2 * num2;
		}
		else if (x > _1.Max.z)
		{
			double num2 = x - _1.Max.z;
			num += num2 * num2;
		}
		return num;
	}

	public static double SqrPoint3AAB3(ref Vector3D _1, ref AAB3 _1, out Vector3D _1)
	{
		double num = 0.0;
		_1 = _1;
		double x = _1.x;
		if (x < _1.Min.x)
		{
			double num2 = _1.Min.x - x;
			num += num2 * num2;
			_1.x += num2;
		}
		else if (x > _1.Max.x)
		{
			double num2 = x - _1.Max.x;
			num += num2 * num2;
			_1.x -= num2;
		}
		x = _1.y;
		if (x < _1.Min.y)
		{
			double num2 = _1.Min.y - x;
			num += num2 * num2;
			_1.y += num2;
		}
		else if (x > _1.Max.y)
		{
			double num2 = x - _1.Max.y;
			num += num2 * num2;
			_1.y -= num2;
		}
		x = _1.z;
		if (x < _1.Min.z)
		{
			double num2 = _1.Min.z - x;
			num += num2 * num2;
			_1.z += num2;
		}
		else if (x > _1.Max.z)
		{
			double num2 = x - _1.Max.z;
			num += num2 * num2;
			_1.z -= num2;
		}
		return num;
	}

	public static double Point3Box3(ref Vector3D _1, ref Box3 _1)
	{
		return System.Math.Sqrt(SqrPoint3Box3(ref _1, ref _1));
	}

	public static double Point3Box3(ref Vector3D _1, ref Box3 _1, out Vector3D _1)
	{
		return System.Math.Sqrt(SqrPoint3Box3(ref _1, ref _1, out _1));
	}

	public static double SqrPoint3Box3(ref Vector3D _1, ref Box3 _1)
	{
		Vector3D vector3D = _1 - _1.Center;
		double num = 0.0;
		double num2 = vector3D.Dot(_1.Axis0);
		double x = _1.Extents.x;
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
		double num4 = vector3D.Dot(_1.Axis1);
		x = _1.Extents.y;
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
		double num5 = vector3D.Dot(_1.Axis2);
		x = _1.Extents.z;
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

	public static double SqrPoint3Box3(ref Vector3D _1, ref Box3 _1, out Vector3D _1)
	{
		Vector3D vector3D = _1 - _1.Center;
		double num = 0.0;
		double num2 = vector3D.Dot(_1.Axis0);
		double x = _1.Extents.x;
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
		double num4 = vector3D.Dot(_1.Axis1);
		x = _1.Extents.y;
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
		double num5 = vector3D.Dot(_1.Axis2);
		x = _1.Extents.z;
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
		_1 = _1.Center + num2 * _1.Axis0 + num4 * _1.Axis1 + num5 * _1.Axis2;
		return num;
	}

	public static double Point3Circle3(ref Vector3D _1, ref Circle3 _1, bool _1 = true)
	{
		Vector3D _2;
		return System.Math.Sqrt(SqrPoint3Circle3(ref _1, ref _1, out _2, _1));
	}

	public static double Point3Circle3(ref Vector3D _1, ref Circle3 _1, out Vector3D _1, bool _1 = true)
	{
		return System.Math.Sqrt(SqrPoint3Circle3(ref _1, ref _1, out _1, _1));
	}

	public static double SqrPoint3Circle3(ref Vector3D _1, ref Circle3 _1, bool _1 = true)
	{
		Vector3D _2;
		return SqrPoint3Circle3(ref _1, ref _1, out _2, _1);
	}

	public static double SqrPoint3Circle3(ref Vector3D _1, ref Circle3 _1, out Vector3D _1, bool _1 = true)
	{
		if (_1)
		{
			Vector3D vector3D = _1 - _1.Center;
			double num = vector3D.Dot(_1.Normal);
			Vector3D vector3D2 = vector3D - num * _1.Normal;
			double sqrMagnitude = vector3D2.sqrMagnitude;
			if (sqrMagnitude > _1.Radius)
			{
				_1 = _1.Center + _1.Radius / System.Math.Sqrt(sqrMagnitude) * vector3D2;
				return (_1 - _1).sqrMagnitude;
			}
			_1 = _1.Center + vector3D2;
			return num * num;
		}
		Vector3D vector3D3 = _1 - _1.Center;
		double num2 = vector3D3.Dot(_1.Normal);
		Vector3D vector3D4 = vector3D3 - num2 * _1.Normal;
		double sqrMagnitude2 = vector3D4.sqrMagnitude;
		if (sqrMagnitude2 >= 1E-05)
		{
			_1 = _1.Center + _1.Radius / System.Math.Sqrt(sqrMagnitude2) * vector3D4;
			return (_1 - _1).sqrMagnitude;
		}
		_1 = _1.Eval(0.0);
		return _1.Radius * _1.Radius + num2 * num2;
	}

	public static double Point3Line3(ref Vector3D _1, ref Line3 _1)
	{
		return System.Math.Sqrt(SqrPoint3Line3(ref _1, ref _1));
	}

	public static double Point3Line3(ref Vector3D _1, ref Line3 _1, out Vector3D _1)
	{
		return System.Math.Sqrt(SqrPoint3Line3(ref _1, ref _1, out _1));
	}

	public static double SqrPoint3Line3(ref Vector3D _1, ref Line3 _1)
	{
		Vector3D vector3D = _1 - _1.Center;
		double num = _1.Direction.Dot(vector3D);
		return (_1.Center + num * _1.Direction - _1).sqrMagnitude;
	}

	public static double SqrPoint3Line3(ref Vector3D _1, ref Line3 _1, out Vector3D _1)
	{
		Vector3D vector3D = _1 - _1.Center;
		double num = _1.Direction.Dot(vector3D);
		_1 = _1.Center + num * _1.Direction;
		return (_1 - _1).sqrMagnitude;
	}

	public static double Point3Plane3(ref Vector3D _1, ref Plane3 _1)
	{
		return System.Math.Abs(_1.Normal.Dot(_1) - _1.Constant);
	}

	public static double Point3Plane3(ref Vector3D _1, ref Plane3 _1, out Vector3D _1)
	{
		double num = _1.Normal.Dot(_1) - _1.Constant;
		_1 -= num * _1.Normal;
		return System.Math.Abs(num);
	}

	public static double SqrPoint3Plane3(ref Vector3D _1, ref Plane3 _1)
	{
		double num = _1.Normal.Dot(_1) - _1.Constant;
		return num * num;
	}

	public static double SqrPoint3Plane3(ref Vector3D _1, ref Plane3 _1, out Vector3D _1)
	{
		double num = _1.Normal.Dot(_1) - _1.Constant;
		_1 -= num * _1.Normal;
		return num * num;
	}

	public static double Point3Ray3(ref Vector3D _1, ref Ray3 _1)
	{
		return System.Math.Sqrt(SqrPoint3Ray3(ref _1, ref _1));
	}

	public static double Point3Ray3(ref Vector3D _1, ref Ray3 _1, out Vector3D _1)
	{
		return System.Math.Sqrt(SqrPoint3Ray3(ref _1, ref _1, out _1));
	}

	public static double SqrPoint3Ray3(ref Vector3D _1, ref Ray3 _1)
	{
		Vector3D vector3D = _1 - _1.Center;
		double num = _1.Direction.Dot(vector3D);
		Vector3D vector3D2 = ((!(num > 0.0)) ? _1.Center : (_1.Center + num * _1.Direction));
		return (vector3D2 - _1).sqrMagnitude;
	}

	public static double SqrPoint3Ray3(ref Vector3D _1, ref Ray3 _1, out Vector3D _1)
	{
		Vector3D vector3D = _1 - _1.Center;
		double num = _1.Direction.Dot(vector3D);
		if (num > 0.0)
		{
			_1 = _1.Center + num * _1.Direction;
		}
		else
		{
			_1 = _1.Center;
		}
		return (_1 - _1).sqrMagnitude;
	}

	public static double Point3Rectangle3(ref Vector3D _1, ref Rectangle3 _1)
	{
		return System.Math.Sqrt(SqrPoint3Rectangle3(ref _1, ref _1));
	}

	public static double Point3Rectangle3(ref Vector3D _1, ref Rectangle3 _1, out Vector3D _1)
	{
		return System.Math.Sqrt(SqrPoint3Rectangle3(ref _1, ref _1, out _1));
	}

	public static double SqrPoint3Rectangle3(ref Vector3D _1, ref Rectangle3 _1)
	{
		Vector3D vector3D = _1.Center - _1;
		double num = vector3D.Dot(_1.Axis0);
		double num2 = vector3D.Dot(_1.Axis1);
		double num3 = 0.0 - num;
		double num4 = 0.0 - num2;
		double sqrMagnitude = vector3D.sqrMagnitude;
		double x = _1.Extents.x;
		if (num3 < 0.0 - x)
		{
			num3 = 0.0 - x;
		}
		else if (num3 > x)
		{
			num3 = x;
		}
		sqrMagnitude += num3 * (num3 + 2.0 * num);
		x = _1.Extents.y;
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

	public static double SqrPoint3Rectangle3(ref Vector3D _1, ref Rectangle3 _1, out Vector3D _1)
	{
		Vector3D vector3D = _1.Center - _1;
		double num = vector3D.Dot(_1.Axis0);
		double num2 = vector3D.Dot(_1.Axis1);
		double num3 = 0.0 - num;
		double num4 = 0.0 - num2;
		double sqrMagnitude = vector3D.sqrMagnitude;
		double x = _1.Extents.x;
		if (num3 < 0.0 - x)
		{
			num3 = 0.0 - x;
		}
		else if (num3 > x)
		{
			num3 = x;
		}
		sqrMagnitude += num3 * (num3 + 2.0 * num);
		x = _1.Extents.y;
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
		_1 = _1.Center + num3 * _1.Axis0 + num4 * _1.Axis1;
		return sqrMagnitude;
	}

	public static double Point3Segment3(ref Vector3D _1, ref Segment3 _1)
	{
		return System.Math.Sqrt(SqrPoint3Segment3(ref _1, ref _1));
	}

	public static double Point3Segment3(ref Vector3D _1, ref Segment3 _1, out Vector3D _1)
	{
		return System.Math.Sqrt(SqrPoint3Segment3(ref _1, ref _1, out _1));
	}

	public static double SqrPoint3Segment3(ref Vector3D _1, ref Segment3 _1)
	{
		Vector3D vector3D = _1 - _1.Center;
		double num = _1.Direction.Dot(vector3D);
		Vector3D vector3D2;
		if (0.0 - _1.Extent < num)
		{
			vector3D2 = ((!(num < _1.Extent)) ? _1.P1 : (_1.Center + num * _1.Direction));
		}
		else
		{
			vector3D2 = _1.P0;
		}
		return (vector3D2 - _1).sqrMagnitude;
	}

	public static double SqrPoint3Segment3(ref Vector3D _1, ref Segment3 _1, out Vector3D _1)
	{
		Vector3D vector3D = _1 - _1.Center;
		double num = _1.Direction.Dot(vector3D);
		if (0.0 - _1.Extent < num)
		{
			if (num < _1.Extent)
			{
				_1 = _1.Center + num * _1.Direction;
			}
			else
			{
				_1 = _1.P1;
			}
		}
		else
		{
			_1 = _1.P0;
		}
		return (_1 - _1).sqrMagnitude;
	}

	public static double Point3Sphere3(ref Vector3D _1, ref Sphere3 _1)
	{
		double num = (_1 - _1.Center).magnitude - _1.Radius;
		if (!(num > 0.0))
		{
			return 0.0;
		}
		return num;
	}

	public static double Point3Sphere3(ref Vector3D _1, ref Sphere3 _1, out Vector3D _1)
	{
		Vector3D vector3D = _1 - _1.Center;
		double sqrMagnitude = vector3D.sqrMagnitude;
		if (sqrMagnitude > _1.Radius * _1.Radius)
		{
			double num = System.Math.Sqrt(sqrMagnitude);
			_1 = _1.Center + vector3D * (_1.Radius / num);
			return num - _1.Radius;
		}
		_1 = _1;
		return 0.0;
	}

	public static double SqrPoint3Sphere3(ref Vector3D _1, ref Sphere3 _1)
	{
		double num = (_1 - _1.Center).magnitude - _1.Radius;
		if (!(num > 0.0))
		{
			return 0.0;
		}
		return num * num;
	}

	public static double SqrPoint3Sphere3(ref Vector3D _1, ref Sphere3 _1, out Vector3D _1)
	{
		Vector3D vector3D = _1 - _1.Center;
		double sqrMagnitude = vector3D.sqrMagnitude;
		if (sqrMagnitude > _1.Radius * _1.Radius)
		{
			double num = System.Math.Sqrt(sqrMagnitude);
			_1 = _1.Center + vector3D * (_1.Radius / num);
			double num2 = num - _1.Radius;
			return num2 * num2;
		}
		_1 = _1;
		return 0.0;
	}

	public static double Ray3Ray3(ref Ray3 _1, ref Ray3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return System.Math.Sqrt(SqrRay3Ray3(ref _1, ref _1, out _2, out _3));
	}

	public static double Ray3Ray3(ref Ray3 _1, ref Ray3 _1, out Vector3D _1, out Vector3D _1)
	{
		return System.Math.Sqrt(SqrRay3Ray3(ref _1, ref _1, out _1, out _1));
	}

	public static double SqrRay3Ray3(ref Ray3 _1, ref Ray3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return SqrRay3Ray3(ref _1, ref _1, out _2, out _3);
	}

	public static double SqrRay3Ray3(ref Ray3 _1, ref Ray3 _1, out Vector3D _1, out Vector3D _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector3D.Dot(_1.Direction);
		double sqrMagnitude = vector3D.sqrMagnitude;
		double num3 = System.Math.Abs(1.0 - num * num);
		double num5;
		double num6;
		double num8;
		if (num3 >= 1E-05)
		{
			double num4 = 0.0 - vector3D.Dot(_1.Direction);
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
			double num4 = 0.0 - vector3D.Dot(_1.Direction);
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
		_1 = _1.Center + num5 * _1.Direction;
		_1 = _1.Center + num6 * _1.Direction;
		if (num8 < 0.0)
		{
			num8 = 0.0;
		}
		return num8;
	}

	public static double Ray3Segment3(ref Ray3 _1, ref Segment3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return System.Math.Sqrt(SqrRay3Segment3(ref _1, ref _1, out _2, out _3));
	}

	public static double Ray3Segment3(ref Ray3 _1, ref Segment3 _1, out Vector3D _1, out Vector3D _1)
	{
		return System.Math.Sqrt(SqrRay3Segment3(ref _1, ref _1, out _1, out _1));
	}

	public static double SqrRay3Segment3(ref Ray3 _1, ref Segment3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return SqrRay3Segment3(ref _1, ref _1, out _2, out _3);
	}

	public static double SqrRay3Segment3(ref Ray3 _1, ref Segment3 _1, out Vector3D _1, out Vector3D _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector3D.Dot(_1.Direction);
		double num3 = 0.0 - vector3D.Dot(_1.Direction);
		double sqrMagnitude = vector3D.sqrMagnitude;
		double num4 = System.Math.Abs(1.0 - num * num);
		double num5;
		double num6;
		double num9;
		if (num4 >= 1E-05)
		{
			num5 = num * num3 - num2;
			num6 = num * num2 - num3;
			double num7 = _1.Extent * num4;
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
						num6 = _1.Extent;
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
					num6 = 0.0 - _1.Extent;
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
				num5 = 0.0 - ((0.0 - num) * _1.Extent + num2);
				if (num5 > 0.0)
				{
					num6 = 0.0 - _1.Extent;
					num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else
				{
					num5 = 0.0;
					num6 = 0.0 - num3;
					if (num6 < 0.0 - _1.Extent)
					{
						num6 = 0.0 - _1.Extent;
					}
					else if (num6 > _1.Extent)
					{
						num6 = _1.Extent;
					}
					num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
			}
			else if (num6 <= num7)
			{
				num5 = 0.0;
				num6 = 0.0 - num3;
				if (num6 < 0.0 - _1.Extent)
				{
					num6 = 0.0 - _1.Extent;
				}
				else if (num6 > _1.Extent)
				{
					num6 = _1.Extent;
				}
				num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
			}
			else
			{
				num5 = 0.0 - (num * _1.Extent + num2);
				if (num5 > 0.0)
				{
					num6 = _1.Extent;
					num9 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else
				{
					num5 = 0.0;
					num6 = 0.0 - num3;
					if (num6 < 0.0 - _1.Extent)
					{
						num6 = 0.0 - _1.Extent;
					}
					else if (num6 > _1.Extent)
					{
						num6 = _1.Extent;
					}
					num9 = num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
			}
		}
		else
		{
			num6 = ((!(num > 0.0)) ? _1.Extent : (0.0 - _1.Extent));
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
		_1 = _1.Center + num5 * _1.Direction;
		_1 = _1.Center + num6 * _1.Direction;
		if (num9 < 0.0)
		{
			num9 = 0.0;
		}
		return num9;
	}

	public static double Segment3Box3(ref Segment3 _1, ref Box3 _1, out Vector3D _1, out Vector3D _1)
	{
		return System.Math.Sqrt(SqrSegment3Box3(ref _1, ref _1, out _1, out _1));
	}

	public static double Segment3Box3(ref Segment3 _1, ref Box3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return System.Math.Sqrt(SqrSegment3Box3(ref _1, ref _1, out _2, out _3));
	}

	public static double SqrSegment3Box3(ref Segment3 _1, ref Box3 _1, out Vector3D _1, out Vector3D _1)
	{
		Line3 _2 = new Line3(_1.Center, _1.Direction);
		double result = SqrLine3Box3(ref _2, ref _1, out var _3);
		double lineParameter = _3.LineParameter;
		if (lineParameter >= 0.0 - _1.Extent)
		{
			if (lineParameter <= _1.Extent)
			{
				_1 = _3.ClosestPoint0;
				_1 = _3.ClosestPoint1;
			}
			else
			{
				_1 = _1.P1;
				result = SqrPoint3Box3(ref _1.P1, ref _1, out _1);
			}
		}
		else
		{
			_1 = _1.P0;
			result = SqrPoint3Box3(ref _1.P0, ref _1, out _1);
		}
		return result;
	}

	public static double SqrSegment3Box3(ref Segment3 _1, ref Box3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return SqrSegment3Box3(ref _1, ref _1, out _2, out _3);
	}

	public static double Segment3Segment3(ref Segment3 _1, ref Segment3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return System.Math.Sqrt(SqrSegment3Segment3(ref _1, ref _1, out _2, out _3));
	}

	public static double Segment3Segment3(ref Segment3 _1, ref Segment3 _1, out Vector3D _1, out Vector3D _1)
	{
		return System.Math.Sqrt(SqrSegment3Segment3(ref _1, ref _1, out _1, out _1));
	}

	public static double SqrSegment3Segment3(ref Segment3 _1, ref Segment3 _1)
	{
		Vector3D _2;
		Vector3D _3;
		return SqrSegment3Segment3(ref _1, ref _1, out _2, out _3);
	}

	public static double SqrSegment3Segment3(ref Segment3 _1, ref Segment3 _1, out Vector3D _1, out Vector3D _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = 0.0 - _1.Direction.Dot(_1.Direction);
		double num2 = vector3D.Dot(_1.Direction);
		double num3 = 0.0 - vector3D.Dot(_1.Direction);
		double sqrMagnitude = vector3D.sqrMagnitude;
		double num4 = System.Math.Abs(1.0 - num * num);
		double num5;
		double num6;
		double num10;
		if (num4 >= 1E-05)
		{
			num5 = num * num3 - num2;
			num6 = num * num2 - num3;
			double num7 = _1.Extent * num4;
			double num8 = _1.Extent * num4;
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
							num6 = _1.Extent;
							double num11 = 0.0 - (num * num6 + num2);
							if (num11 < 0.0 - _1.Extent)
							{
								num5 = 0.0 - _1.Extent;
								num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
							}
							else if (num11 <= _1.Extent)
							{
								num5 = num11;
								num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
							}
							else
							{
								num5 = _1.Extent;
								num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
							}
						}
					}
					else
					{
						num6 = 0.0 - _1.Extent;
						double num11 = 0.0 - (num * num6 + num2);
						if (num11 < 0.0 - _1.Extent)
						{
							num5 = 0.0 - _1.Extent;
							num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else if (num11 <= _1.Extent)
						{
							num5 = num11;
							num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else
						{
							num5 = _1.Extent;
							num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
					}
				}
				else if (num6 >= 0.0 - num8)
				{
					if (num6 <= num8)
					{
						num5 = _1.Extent;
						double num12 = 0.0 - (num * num5 + num3);
						if (num12 < 0.0 - _1.Extent)
						{
							num6 = 0.0 - _1.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else if (num12 <= _1.Extent)
						{
							num6 = num12;
							num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else
						{
							num6 = _1.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
					}
					else
					{
						num6 = _1.Extent;
						double num11 = 0.0 - (num * num6 + num2);
						if (num11 < 0.0 - _1.Extent)
						{
							num5 = 0.0 - _1.Extent;
							num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else if (num11 <= _1.Extent)
						{
							num5 = num11;
							num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
						}
						else
						{
							num5 = _1.Extent;
							double num12 = 0.0 - (num * num5 + num3);
							if (num12 < 0.0 - _1.Extent)
							{
								num6 = 0.0 - _1.Extent;
								num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
							}
							else if (num12 <= _1.Extent)
							{
								num6 = num12;
								num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
							}
							else
							{
								num6 = _1.Extent;
								num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
							}
						}
					}
				}
				else
				{
					num6 = 0.0 - _1.Extent;
					double num11 = 0.0 - (num * num6 + num2);
					if (num11 < 0.0 - _1.Extent)
					{
						num5 = 0.0 - _1.Extent;
						num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else if (num11 <= _1.Extent)
					{
						num5 = num11;
						num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else
					{
						num5 = _1.Extent;
						double num12 = 0.0 - (num * num5 + num3);
						if (num12 > _1.Extent)
						{
							num6 = _1.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else if (num12 >= 0.0 - _1.Extent)
						{
							num6 = num12;
							num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else
						{
							num6 = 0.0 - _1.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
					}
				}
			}
			else if (num6 >= 0.0 - num8)
			{
				if (num6 <= num8)
				{
					num5 = 0.0 - _1.Extent;
					double num12 = 0.0 - (num * num5 + num3);
					if (num12 < 0.0 - _1.Extent)
					{
						num6 = 0.0 - _1.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else if (num12 <= _1.Extent)
					{
						num6 = num12;
						num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else
					{
						num6 = _1.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
				}
				else
				{
					num6 = _1.Extent;
					double num11 = 0.0 - (num * num6 + num2);
					if (num11 > _1.Extent)
					{
						num5 = _1.Extent;
						num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else if (num11 >= 0.0 - _1.Extent)
					{
						num5 = num11;
						num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
					}
					else
					{
						num5 = 0.0 - _1.Extent;
						double num12 = 0.0 - (num * num5 + num3);
						if (num12 < 0.0 - _1.Extent)
						{
							num6 = 0.0 - _1.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else if (num12 <= _1.Extent)
						{
							num6 = num12;
							num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
						else
						{
							num6 = _1.Extent;
							num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
						}
					}
				}
			}
			else
			{
				num6 = 0.0 - _1.Extent;
				double num11 = 0.0 - (num * num6 + num2);
				if (num11 > _1.Extent)
				{
					num5 = _1.Extent;
					num10 = num5 * (num5 - 2.0 * num11) + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else if (num11 >= 0.0 - _1.Extent)
				{
					num5 = num11;
					num10 = (0.0 - num5) * num5 + num6 * (num6 + 2.0 * num3) + sqrMagnitude;
				}
				else
				{
					num5 = 0.0 - _1.Extent;
					double num12 = 0.0 - (num * num5 + num3);
					if (num12 < 0.0 - _1.Extent)
					{
						num6 = 0.0 - _1.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else if (num12 <= _1.Extent)
					{
						num6 = num12;
						num10 = (0.0 - num6) * num6 + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
					else
					{
						num6 = _1.Extent;
						num10 = num6 * (num6 - 2.0 * num12) + num5 * (num5 + 2.0 * num2) + sqrMagnitude;
					}
				}
			}
		}
		else
		{
			double num13 = _1.Extent + _1.Extent;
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
			num6 = (0.0 - num14) * num16 * _1.Extent / num13;
			num5 = num16 + num14 * num6;
			num10 = num16 * (num16 + 2.0 * num15) + sqrMagnitude;
		}
		_1 = _1.Center + num5 * _1.Direction;
		_1 = _1.Center + num6 * _1.Direction;
		if (num10 < 0.0)
		{
			num10 = 0.0;
		}
		return num10;
	}
}
