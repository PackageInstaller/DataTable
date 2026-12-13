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

	public static bool TestAAB2AAB2(ref AAB2 _1, ref AAB2 _1)
	{
		if (_1.Max.x < _1.Min.x || _1.Min.x > _1.Max.x)
		{
			return false;
		}
		if (_1.Max.y < _1.Min.y || _1.Min.y > _1.Max.y)
		{
			return false;
		}
		return true;
	}

	public static bool FindAAB2AAB2(ref AAB2 _1, ref AAB2 _1, out AAB2 _1)
	{
		_1 = default;
		if (_1.Max.x < _1.Min.x || _1.Min.x > _1.Max.x)
		{
			return false;
		}
		if (_1.Max.y < _1.Min.y || _1.Min.y > _1.Max.y)
		{
			return false;
		}
		_1.Max.x = ((_1.Max.x <= _1.Max.x) ? _1.Max.x : _1.Max.x);
		_1.Min.x = ((_1.Min.x <= _1.Min.x) ? _1.Min.x : _1.Min.x);
		_1.Max.y = ((_1.Max.y <= _1.Max.y) ? _1.Max.y : _1.Max.y);
		_1.Min.y = ((_1.Min.y <= _1.Min.y) ? _1.Min.y : _1.Min.y);
		return true;
	}

	public static bool TestAAB2AAB2OverlapX(ref AAB2 _1, ref AAB2 _1)
	{
		if (_1.Max.x >= _1.Min.x)
		{
			return _1.Min.x <= _1.Max.x;
		}
		return false;
	}

	public static bool TestAAB2AAB2OverlapY(ref AAB2 _1, ref AAB2 _1)
	{
		if (_1.Max.y >= _1.Min.y)
		{
			return _1.Min.y <= _1.Max.y;
		}
		return false;
	}

	public static bool TestAAB2Circle2(ref AAB2 _1, ref Circle2 _1)
	{
		double num = 0.0;
		double x = _1.Center.x;
		if (x < _1.Min.x)
		{
			double num2 = x - _1.Min.x;
			num += num2 * num2;
		}
		else if (x > _1.Max.x)
		{
			double num2 = x - _1.Max.x;
			num += num2 * num2;
		}
		x = _1.Center.y;
		if (x < _1.Min.y)
		{
			double num2 = x - _1.Min.y;
			num += num2 * num2;
		}
		else if (x > _1.Max.y)
		{
			double num2 = x - _1.Max.y;
			num += num2 * num2;
		}
		return num <= _1.Radius * _1.Radius;
	}

	public static bool TestBox2Box2(ref Box2 _1, ref Box2 _1)
	{
		Vector2D axis = _1.Axis0;
		Vector2D axis2 = _1.Axis1;
		Vector2D axis3 = _1.Axis0;
		Vector2D axis4 = _1.Axis1;
		double x = _1.Extents.x;
		double y = _1.Extents.y;
		double x2 = _1.Extents.x;
		double y2 = _1.Extents.y;
		Vector2D vector2D = _1.Center - _1.Center;
		double num = System.Math.Abs(axis.Dot(axis3));
		double num2 = System.Math.Abs(axis.Dot(axis4));
		double num3 = System.Math.Abs(axis.Dot(vector2D));
		double num4 = x + x2 * num + y2 * num2;
		if (num3 > num4)
		{
			return false;
		}
		double num5 = System.Math.Abs(axis2.Dot(axis3));
		double num6 = System.Math.Abs(axis2.Dot(axis4));
		double num7 = System.Math.Abs(axis2.Dot(vector2D));
		num4 = y + x2 * num5 + y2 * num6;
		if (num7 > num4)
		{
			return false;
		}
		double num8 = System.Math.Abs(axis3.Dot(vector2D));
		num4 = x2 + x * num + y * num5;
		if (num8 > num4)
		{
			return false;
		}
		double num9 = System.Math.Abs(axis4.Dot(vector2D));
		num4 = y2 + x * num2 + y * num6;
		if (num9 > num4)
		{
			return false;
		}
		return true;
	}

	public static bool TestBox2Circle2(ref Box2 _1, ref Circle2 _1)
	{
		double num = 0.0;
		Vector2D vector2D = _1.Center - _1.Center;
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
		num2 = vector2D.Dot(_1.Axis1);
		x = _1.Extents.y;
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
		return num <= _1.Radius * _1.Radius;
	}

	public static bool TestCircle2Circle2(ref Circle2 _1, ref Circle2 _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = _1.Radius + _1.Radius;
		return vector2D.sqrMagnitude <= num * num;
	}

	public static bool FindCircle2Circle2(ref Circle2 _1, ref Circle2 _1, out Circle2Circle2Intr _1)
	{
		_1.Point0 = (_1.Point1 = Vector2D.zero);
		Vector2D vector2D = _1.Center - _1.Center;
		double sqrMagnitude = vector2D.sqrMagnitude;
		double radius = _1.Radius;
		double radius2 = _1.Radius;
		double num = radius - radius2;
		if (sqrMagnitude < 1.0000000000000002E-10 && System.Math.Abs(num) < 1E-05)
		{
			_1.IntersectionType = IntersectionTypes.Other;
			_1.Quantity = 0;
			return true;
		}
		double num2 = num * num;
		if (sqrMagnitude < num2)
		{
			_1.IntersectionType = IntersectionTypes.Empty;
			_1.Quantity = 0;
			return false;
		}
		double num3 = radius + radius2;
		double num4 = num3 * num3;
		if (sqrMagnitude > num4)
		{
			_1.IntersectionType = IntersectionTypes.Empty;
			_1.Quantity = 0;
			return false;
		}
		if (sqrMagnitude < num4)
		{
			if (num2 < sqrMagnitude)
			{
				double num5 = 1.0 / sqrMagnitude;
				double num6 = 0.5 * ((radius * radius - radius2 * radius2) * num5 + 1.0);
				Vector2D vector2D2 = _1.Center + num6 * vector2D;
				double num7 = radius * radius * num5 - num6 * num6;
				if (num7 < 0.0)
				{
					num7 = 0.0;
				}
				double num8 = System.Math.Sqrt(num7);
				Vector2D vector2D3 = new Vector2D(vector2D.y, 0.0 - vector2D.x);
				_1.Quantity = 2;
				_1.Point0 = vector2D2 - num8 * vector2D3;
				_1.Point1 = vector2D2 + num8 * vector2D3;
			}
			else
			{
				_1.Quantity = 1;
				_1.Point0 = _1.Center + radius / num * vector2D;
			}
		}
		else
		{
			_1.Quantity = 1;
			_1.Point0 = _1.Center + radius / num3 * vector2D;
		}
		_1.IntersectionType = IntersectionTypes.Point;
		return true;
	}

	private static int WhichSide(Polygon2 _1, Vector2D _1, ref Vector2D _1)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < _1.VertexCount; i++)
		{
			double num4 = _1.Dot(_1[i] - _1);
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

	public static bool TestConvexPolygon2ConvexPolygon2(Polygon2 _1, Polygon2 _1)
	{
		int i = 0;
		int num = _1.VertexCount - 1;
		for (; i < _1.VertexCount; i++)
		{
			Vector2D _2 = (_1[i] - _1[num]).Perp();
			if (WhichSide(_1, _1[i], ref _2) > 0)
			{
				return false;
			}
			num = i;
		}
		int j = 0;
		int num2 = _1.VertexCount - 1;
		for (; j < _1.VertexCount; j++)
		{
			Vector2D _2 = (_1[j] - _1[num2]).Perp();
			if (WhichSide(_1, _1[j], ref _2) > 0)
			{
				return false;
			}
			num2 = j;
		}
		return true;
	}

	private static bool DoClipping(double _1, double _1, ref Vector2D _1, ref Vector2D _1, ref AAB2 _1, bool _1, out int _1, out Vector2D _1, out Vector2D _1, out IntersectionTypes _1)
	{
		_1.CalcCenterExtents(out var _2, out var _3);
		Vector2D vector2D = new Vector2D(_1.x - _2.x, _1.y - _2.y);
		double num = _1;
		double num2 = _1;
		if (Clip(_1.x, 0.0 - vector2D.x - _3.x, ref _1, ref _1) && Clip(0.0 - _1.x, vector2D.x - _3.x, ref _1, ref _1) && Clip(_1.y, 0.0 - vector2D.y - _3.y, ref _1, ref _1) && Clip(0.0 - _1.y, vector2D.y - _3.y, ref _1, ref _1) && (_1 || _1 != num || _1 != num2))
		{
			if (_1 > _1)
			{
				_1 = IntersectionTypes.Segment;
				_1 = 2;
				_1 += _1 * _1;
				_1 += _1 * _1;
			}
			else
			{
				_1 = IntersectionTypes.Point;
				_1 = 1;
				_1 += _1 * _1;
				_1 = Vector2Dex.Zero;
			}
		}
		else
		{
			_1 = IntersectionTypes.Empty;
			_1 = 0;
			_1 = Vector2Dex.Zero;
			_1 = Vector2Dex.Zero;
		}
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestLine2AAB2(ref Line2 _1, ref AAB2 _1)
	{
		Vector2D vector2D = _1.Direction.Perp();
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
		if (vector2D.Dot(vector2D2 - _1.Center) >= 0.0)
		{
			return false;
		}
		return vector2D.Dot(vector2D3 - _1.Center) > 0.0;
	}

	public static bool FindLine2AAB2(ref Line2 _1, ref AAB2 _1, out Line2AAB2Intr _1)
	{
		return DoClipping(double.NegativeInfinity, double.PositiveInfinity, ref _1.Center, ref _1.Direction, ref _1, _1: true, out _1.Quantity, out _1.Point0, out _1.Point1, out _1.IntersectionType);
	}

	private static bool Clip(double _1, double _1, ref double _1, ref double _1)
	{
		if (_1 > 0.0)
		{
			if (_1 > _1 * _1)
			{
				return false;
			}
			if (_1 > _1 * _1)
			{
				_1 /= _1;
			}
			return true;
		}
		if (_1 < 0.0)
		{
			if (_1 > _1 * _1)
			{
				return false;
			}
			if (_1 > _1 * _1)
			{
				_1 /= _1;
			}
			return true;
		}
		return _1 <= 0.0;
	}

	private static bool DoClipping(double _1, double _1, ref Vector2D _1, ref Vector2D _1, ref Box2 _1, bool _1, out int _1, out Vector2D _1, out Vector2D _1, out IntersectionTypes _1)
	{
		Vector2D vector2D = new Vector2D(_1.x - _1.Center.x, _1.y - _1.Center.y);
		Vector2D vector2D2 = new Vector2D(vector2D.Dot(_1.Axis0), vector2D.Dot(_1.Axis1));
		Vector2D vector2D3 = new Vector2D(_1.Dot(_1.Axis0), _1.Dot(_1.Axis1));
		double num = _1;
		double num2 = _1;
		if (Clip(vector2D3.x, 0.0 - vector2D2.x - _1.Extents.x, ref _1, ref _1) && Clip(0.0 - vector2D3.x, vector2D2.x - _1.Extents.x, ref _1, ref _1) && Clip(vector2D3.y, 0.0 - vector2D2.y - _1.Extents.y, ref _1, ref _1) && Clip(0.0 - vector2D3.y, vector2D2.y - _1.Extents.y, ref _1, ref _1) && (_1 || _1 != num || _1 != num2))
		{
			if (_1 > _1)
			{
				_1 = IntersectionTypes.Segment;
				_1 = 2;
				_1 += _1 * _1;
				_1 += _1 * _1;
			}
			else
			{
				_1 = IntersectionTypes.Point;
				_1 = 1;
				_1 += _1 * _1;
				_1 = Vector2Dex.Zero;
			}
		}
		else
		{
			_1 = IntersectionTypes.Empty;
			_1 = 0;
			_1 = Vector2Dex.Zero;
			_1 = Vector2Dex.Zero;
		}
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestLine2Box2(ref Line2 _1, ref Box2 _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		Vector2D vector2D2 = _1.Direction.Perp();
		double num = System.Math.Abs(vector2D2.Dot(vector2D));
		double num2 = System.Math.Abs(vector2D2.Dot(_1.Axis0));
		double num3 = System.Math.Abs(vector2D2.Dot(_1.Axis1));
		double num4 = _1.Extents.x * num2 + _1.Extents.y * num3;
		return num <= num4;
	}

	public static bool FindLine2Box2(ref Line2 _1, ref Box2 _1, out Line2Box2Intr _1)
	{
		return DoClipping(double.NegativeInfinity, double.PositiveInfinity, ref _1.Center, ref _1.Direction, ref _1, _1: true, out _1.Quantity, out _1.Point0, out _1.Point1, out _1.IntersectionType);
	}

	private static bool Find(ref Vector2D _1, ref Vector2D _1, ref Vector2D _1, double _1, out int _1, out double _1, out double _1)
	{
		Vector2D vector2D = _1 - _1;
		double num = vector2D.sqrMagnitude - _1 * _1;
		double num2 = _1.Dot(vector2D);
		double num3 = num2 * num2 - num;
		if (num3 > 1E-05)
		{
			_1 = 2;
			num3 = System.Math.Sqrt(num3);
			_1 = 0.0 - num2 - num3;
			_1 = 0.0 - num2 + num3;
		}
		else if (num3 < -1E-05)
		{
			_1 = 0;
			_1 = (_1 = 0.0);
		}
		else
		{
			_1 = 1;
			_1 = 0.0 - num2;
			_1 = 0.0;
		}
		return _1 != 0;
	}

	public static bool TestLine2Circle2(ref Line2 _1, ref Circle2 _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = vector2D.sqrMagnitude - _1.Radius * _1.Radius;
		if (num <= 1E-05)
		{
			return true;
		}
		double num2 = Vector2D.Dot(_1.Direction, vector2D);
		return num2 * num2 - num >= -1E-05;
	}

	public static bool FindLine2Circle2(ref Line2 _1, ref Circle2 _1, out Line2Circle2Intr _1)
	{
		if (Find(ref _1.Center, ref _1.Direction, ref _1.Center, _1.Radius, out var _2, out var _3, out var _4))
		{
			if (_2 == 1)
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point0 = _1.Center + _3 * _1.Direction;
				_1.Point1 = Vector2D.zero;
			}
			else
			{
				_1.IntersectionType = IntersectionTypes.Segment;
				_1.Point0 = _1.Center + _3 * _1.Direction;
				_1.Point1 = _1.Center + _4 * _1.Direction;
			}
		}
		else
		{
			_1.IntersectionType = IntersectionTypes.Empty;
			_1.Point0 = (_1.Point1 = Vector2D.zero);
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestLine2ConvexPolygon2(ref Line2 _1, Polygon2 _1)
	{
		Edge2[] edges = _1.Edges;
		int num = edges.Length;
		for (int i = 0; i < num; i++)
		{
			Segment2 _2 = new Segment2(ref edges[i].Point0, ref edges[i].Point1);
			if (TestLine2Segment2(ref _1, ref _2))
			{
				return true;
			}
		}
		return false;
	}

	public static bool FindLine2ConvexPolygon2(ref Line2 _1, Polygon2 _1, out Line2ConvexPolygon2Intr _1)
	{
		Edge2[] edges = _1.Edges;
		int num = edges.Length;
		double num2 = double.NegativeInfinity;
		double num3 = double.PositiveInfinity;
		Vector2D direction = _1.Direction;
		for (int i = 0; i < num; i++)
		{
			Vector2D vector2D = edges[i].Point1 - edges[i].Point0;
			Vector2D vector2D2 = new Vector2D(vector2D.y, 0.0 - vector2D.x);
			double num4 = vector2D2.Dot(edges[i].Point0 - _1.Center);
			double num5 = vector2D2.Dot(direction);
			if (System.Math.Abs(num5) < 1E-05)
			{
				if (num4 < 0.0)
				{
					_1 = default;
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
						_1 = default;
						return false;
					}
				}
			}
			else if (num6 < num3)
			{
				num3 = num6;
				if (num3 < num2)
				{
					_1 = default;
					return false;
				}
			}
		}
		if (num3 - num2 > 1E-05)
		{
			_1.IntersectionType = IntersectionTypes.Segment;
			_1.Quantity = 2;
			_1.Point0 = _1.Center + num2 * direction;
			_1.Point1 = _1.Center + num3 * direction;
			_1.Parameter0 = num2;
			_1.Parameter1 = num3;
		}
		else
		{
			_1.IntersectionType = IntersectionTypes.Point;
			_1.Quantity = 1;
			_1.Point0 = _1.Center + num2 * direction;
			_1.Point1 = Vector2Dex.Zero;
			_1.Parameter0 = num2;
			_1.Parameter1 = 0.0;
		}
		return true;
	}

	private static IntersectionTypes Classify(ref Line2 _1, ref Line2 _1, out double _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		_1 = 0.0;
		double num = _1.Direction.DotPerp(_1.Direction);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = vector2D.DotPerp(_1.Direction);
			_1 = num2 / num;
			return IntersectionTypes.Point;
		}
		vector2D.Normalize();
		if (System.Math.Abs(vector2D.DotPerp(_1.Direction)) <= _dotThreshold)
		{
			return IntersectionTypes.Line;
		}
		return IntersectionTypes.Empty;
	}

	public static bool TestLine2Line2(ref Line2 _1, ref Line2 _1, out IntersectionTypes _1)
	{
		_1 = Classify(ref _1, ref _1, out var _);
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestLine2Line2(ref Line2 _1, ref Line2 _1)
	{
		IntersectionTypes _2;
		return TestLine2Line2(ref _1, ref _1, out _2);
	}

	public static bool FindLine2Line2(ref Line2 _1, ref Line2 _1, out Line2Line2Intr _1)
	{
		_1.IntersectionType = Classify(ref _1, ref _1, out var _2);
		if (_1.IntersectionType == IntersectionTypes.Point)
		{
			_1.Point = _1.Center + _2 * _1.Direction;
			_1.Parameter = _2;
		}
		else
		{
			_1.Point = Vector2D.zero;
			_1.Parameter = 0.0;
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	private static IntersectionTypes Classify(ref Line2 _1, ref Ray2 _1, out double _1, out double _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		_1 = (_1 = 0.0);
		double num = _1.Direction.DotPerp(_1.Direction);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = 1.0 / num;
			double num3 = vector2D.DotPerp(_1.Direction);
			_1 = num3 * num2;
			double num4 = vector2D.DotPerp(_1.Direction);
			_1 = num4 * num2;
			return IntersectionTypes.Point;
		}
		vector2D.Normalize();
		if (System.Math.Abs(vector2D.DotPerp(_1.Direction)) <= _dotThreshold)
		{
			return IntersectionTypes.Ray;
		}
		return IntersectionTypes.Empty;
	}

	public static bool TestLine2Ray2(ref Line2 _1, ref Ray2 _1, out IntersectionTypes _1)
	{
		_1 = Classify(ref _1, ref _1, out var _, out var _3);
		if (_1 == IntersectionTypes.Point && !(_3 >= 0.0 - _intervalThreshold))
		{
			_1 = IntersectionTypes.Empty;
		}
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestLine2Ray2(ref Line2 _1, ref Ray2 _1)
	{
		IntersectionTypes _2;
		return TestLine2Ray2(ref _1, ref _1, out _2);
	}

	public static bool FindLine2Ray2(ref Line2 _1, ref Ray2 _1, out Line2Ray2Intr _1)
	{
		_1.IntersectionType = Classify(ref _1, ref _1, out var _2, out var _3);
		_1.Point = Vector2D.zero;
		_1.Parameter = 0.0;
		if (_1.IntersectionType == IntersectionTypes.Point)
		{
			if (_3 >= 0.0 - _intervalThreshold)
			{
				_1.Point = _1.Center + _2 * _1.Direction;
				_1.Parameter = _2;
			}
			else
			{
				_1.IntersectionType = IntersectionTypes.Empty;
			}
		}
		else if (_1.IntersectionType == IntersectionTypes.Ray)
		{
			_1.Point = _1.Center;
			_1.Parameter = _2;
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	private static IntersectionTypes Classify(ref Segment2 _1, ref Line2 _1, out double _1, out double _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		_1 = (_1 = 0.0);
		double num = _1.Direction.DotPerp(_1.Direction);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = 1.0 / num;
			double num3 = vector2D.DotPerp(_1.Direction);
			_1 = num3 * num2;
			double num4 = vector2D.DotPerp(_1.Direction);
			_1 = num4 * num2;
			return IntersectionTypes.Point;
		}
		vector2D.Normalize();
		if (System.Math.Abs(vector2D.DotPerp(_1.Direction)) <= _dotThreshold)
		{
			return IntersectionTypes.Segment;
		}
		return IntersectionTypes.Empty;
	}

	public static bool TestLine2Segment2(ref Line2 _1, ref Segment2 _1, out IntersectionTypes _1)
	{
		_1 = Classify(ref _1, ref _1, out var _, out var _3);
		if (_1 == IntersectionTypes.Point && !(System.Math.Abs(_3) <= _1.Extent))
		{
			_1 = IntersectionTypes.Empty;
		}
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestLine2Segment2(ref Line2 _1, ref Segment2 _1)
	{
		IntersectionTypes _2;
		return TestLine2Segment2(ref _1, ref _1, out _2);
	}

	public static bool FindLine2Segment2(ref Line2 _1, ref Segment2 _1, out Line2Segment2Intr _1)
	{
		_1.IntersectionType = Classify(ref _1, ref _1, out var _2, out var _3);
		_1.Point = Vector2D.zero;
		_1.Parameter = 0.0;
		if (_1.IntersectionType == IntersectionTypes.Point)
		{
			if (System.Math.Abs(_3) <= _1.Extent + _intervalThreshold)
			{
				_1.Point = _1.Center + _2 * _1.Direction;
				_1.Parameter = _2;
			}
			else
			{
				_1.IntersectionType = IntersectionTypes.Empty;
			}
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	private static void TriangleLineRelations(ref Vector2D _1, ref Vector2D _1, ref Triangle2 _1, out double _1, out double _1, out double _1, out int _1, out int _1, out int _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		Vector2D vector2D = _1.V0 - _1;
		_1 = vector2D.DotPerp(_1);
		if (_1 > 1E-05)
		{
			_1 = 1;
			_1++;
		}
		else if (_1 < -1E-05)
		{
			_1 = -1;
			_1++;
		}
		else
		{
			_1 = 0.0;
			_1 = 0;
			_1++;
		}
		vector2D = _1.V1 - _1;
		_1 = vector2D.DotPerp(_1);
		if (_1 > 1E-05)
		{
			_1 = 1;
			_1++;
		}
		else if (_1 < -1E-05)
		{
			_1 = -1;
			_1++;
		}
		else
		{
			_1 = 0.0;
			_1 = 0;
			_1++;
		}
		vector2D = _1.V2 - _1;
		_1 = vector2D.DotPerp(_1);
		if (_1 > 1E-05)
		{
			_1 = 1;
			_1++;
		}
		else if (_1 < -1E-05)
		{
			_1 = -1;
			_1++;
		}
		else
		{
			_1 = 0.0;
			_1 = 0;
			_1++;
		}
	}

	private static bool GetInterval(ref Vector2D _1, ref Vector2D _1, ref Triangle2 _1, double _1, double _1, double _1, int _1, int _1, int _1, out double _1, out double _1)
	{
		Vector2D vector2D = _1.V0 - _1;
		double num = _1.Dot(vector2D);
		vector2D = _1.V1 - _1;
		double num2 = _1.Dot(vector2D);
		vector2D = _1.V2 - _1;
		double num3 = _1.Dot(vector2D);
		_1 = 0.0;
		_1 = 0.0;
		int num4 = 0;
		if (_1 * _1 < 0)
		{
			_1 = (_1 * num - _1 * num3) / (_1 - _1);
			num4++;
		}
		if (_1 * _1 < 0)
		{
			if (num4 == 0)
			{
				_1 = (_1 * num2 - _1 * num) / (_1 - _1);
			}
			else
			{
				_1 = (_1 * num2 - _1 * num) / (_1 - _1);
			}
			num4++;
		}
		if (_1 * _1 < 0)
		{
			if (num4 > 1)
			{
				return true;
			}
			if (num4 == 0)
			{
				_1 = (_1 * num3 - _1 * num2) / (_1 - _1);
			}
			else
			{
				_1 = (_1 * num3 - _1 * num2) / (_1 - _1);
			}
			num4++;
		}
		if (num4 < 2)
		{
			if (_1 == 0)
			{
				if (num4 > 1)
				{
					return true;
				}
				if (num4 == 0)
				{
					_1 = num;
				}
				else
				{
					_1 = num;
				}
				num4++;
			}
			if (_1 == 0)
			{
				if (num4 > 1)
				{
					return true;
				}
				if (num4 == 0)
				{
					_1 = num2;
				}
				else
				{
					_1 = num2;
				}
				num4++;
			}
			if (_1 == 0)
			{
				if (num4 > 1)
				{
					return true;
				}
				if (num4 == 0)
				{
					_1 = num3;
				}
				else
				{
					_1 = num3;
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
			if (_1 > _1)
			{
				double num5 = _1;
				_1 = _1;
				_1 = num5;
			}
		}
		else
		{
			_1 = _1;
		}
		return false;
	}

	public static bool TestLine2Triangle2(ref Line2 _1, ref Triangle2 _1, out IntersectionTypes _1)
	{
		TriangleLineRelations(ref _1.Center, ref _1.Direction, ref _1, out var _2, out var _3, out var _4, out var _5, out var _6, out var _7, out var _8, out var _9, out var _);
		double _11;
		double _12;
		if (_8 == 3 || _9 == 3)
		{
			_1 = IntersectionTypes.Empty;
		}
		else if (GetInterval(ref _1.Center, ref _1.Direction, ref _1, _2, _3, _4, _5, _6, _7, out _11, out _12))
		{
			_1 = IntersectionTypes.Empty;
		}
		else
		{
			double _13;
			double _14;
			switch (FindSegment1Segment1(_11, _12, double.NegativeInfinity, double.PositiveInfinity, out _13, out _14))
			{
			case 2:
				_1 = IntersectionTypes.Segment;
				break;
			case 1:
				_1 = IntersectionTypes.Point;
				break;
			default:
				_1 = IntersectionTypes.Empty;
				break;
			}
		}
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestLine2Triangle2(ref Line2 _1, ref Triangle2 _1)
	{
		IntersectionTypes _2;
		return TestLine2Triangle2(ref _1, ref _1, out _2);
	}

	public static bool FindLine2Triangle2(ref Line2 _1, ref Triangle2 _1, out Line2Triangle2Intr _1)
	{
		TriangleLineRelations(ref _1.Center, ref _1.Direction, ref _1, out var _2, out var _3, out var _4, out var _5, out var _6, out var _7, out var _8, out var _9, out var _);
		double _11;
		double _12;
		if (_8 == 3 || _9 == 3)
		{
			_1.IntersectionType = IntersectionTypes.Empty;
			_1.Quantity = 0;
			_1.Point0 = Vector2D.zero;
			_1.Point1 = Vector2D.zero;
		}
		else if (GetInterval(ref _1.Center, ref _1.Direction, ref _1, _2, _3, _4, _5, _6, _7, out _11, out _12))
		{
			_1.IntersectionType = IntersectionTypes.Empty;
			_1.Quantity = 0;
			_1.Point0 = Vector2D.zero;
			_1.Point1 = Vector2D.zero;
		}
		else
		{
			_1.Quantity = FindSegment1Segment1(_11, _12, double.NegativeInfinity, double.PositiveInfinity, out var _13, out var _14);
			if (_1.Quantity == 2)
			{
				_1.IntersectionType = IntersectionTypes.Segment;
				_1.Point0 = _1.Center + _13 * _1.Direction;
				_1.Point1 = _1.Center + _14 * _1.Direction;
			}
			else if (_1.Quantity == 1)
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point0 = _1.Center + _13 * _1.Direction;
				_1.Point1 = Vector2D.zero;
			}
			else
			{
				_1.IntersectionType = IntersectionTypes.Empty;
				_1.Point0 = Vector2D.zero;
				_1.Point1 = Vector2D.zero;
			}
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestRay2AAB2(ref Ray2 _1, ref AAB2 _1)
	{
		_1.CalcCenterExtents(out var _2, out var _3);
		Vector2D vector2D = _1.Center - _2;
		double x = _1.Direction.x;
		double x2 = vector2D.x;
		if (System.Math.Abs(x2) > _3.x && x2 * x >= 0.0)
		{
			return false;
		}
		double y = _1.Direction.y;
		double y2 = vector2D.y;
		if (System.Math.Abs(y2) > _3.y && y2 * y >= 0.0)
		{
			return false;
		}
		Vector2D vector2D2 = _1.Direction.Perp();
		double num = System.Math.Abs(vector2D2.Dot(vector2D));
		double num2 = System.Math.Abs(vector2D2.x);
		double num3 = System.Math.Abs(vector2D2.y);
		double num4 = _3.x * num2 + _3.y * num3;
		return num <= num4;
	}

	public static bool FindRay2AAB2(ref Ray2 _1, ref AAB2 _1, out Ray2AAB2Intr _1)
	{
		return DoClipping(0.0, double.PositiveInfinity, ref _1.Center, ref _1.Direction, ref _1, _1: true, out _1.Quantity, out _1.Point0, out _1.Point1, out _1.IntersectionType);
	}

	public static bool TestRay2Box2(ref Ray2 _1, ref Box2 _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = _1.Direction.Dot(_1.Axis0);
		double num2 = vector2D.Dot(_1.Axis0);
		if (System.Math.Abs(num2) > _1.Extents.x && num2 * num >= 0.0)
		{
			return false;
		}
		double num3 = _1.Direction.Dot(_1.Axis1);
		double num4 = vector2D.Dot(_1.Axis1);
		if (System.Math.Abs(num4) > _1.Extents.y && num4 * num3 >= 0.0)
		{
			return false;
		}
		Vector2D vector2D2 = _1.Direction.Perp();
		double num5 = System.Math.Abs(vector2D2.Dot(vector2D));
		double num6 = System.Math.Abs(vector2D2.Dot(_1.Axis0));
		double num7 = System.Math.Abs(vector2D2.Dot(_1.Axis1));
		double num8 = _1.Extents.x * num6 + _1.Extents.y * num7;
		return num5 <= num8;
	}

	public static bool FindRay2Box2(ref Ray2 _1, ref Box2 _1, out Ray2Box2Intr _1)
	{
		return DoClipping(0.0, double.PositiveInfinity, ref _1.Center, ref _1.Direction, ref _1, _1: true, out _1.Quantity, out _1.Point0, out _1.Point1, out _1.IntersectionType);
	}

	public static bool TestRay2Circle2(ref Ray2 _1, ref Circle2 _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = vector2D.sqrMagnitude - _1.Radius * _1.Radius;
		if (num <= 1E-05)
		{
			return true;
		}
		double num2 = Vector2D.Dot(_1.Direction, vector2D);
		if (num2 >= 0.0)
		{
			return false;
		}
		return num2 * num2 - num >= -1E-05;
	}

	public static bool FindRay2Circle2(ref Ray2 _1, ref Circle2 _1, out Ray2Circle2Intr _1)
	{
		bool flag = Find(ref _1.Center, ref _1.Direction, ref _1.Center, _1.Radius, out var _2, out var _3, out var _4);
		_1.Point0 = (_1.Point1 = Vector2D.zero);
		if (flag)
		{
			if (_2 == 1)
			{
				if (_3 < 0.0)
				{
					_1.IntersectionType = IntersectionTypes.Empty;
				}
				else
				{
					_1.IntersectionType = IntersectionTypes.Point;
					_1.Point0 = _1.Center + _3 * _1.Direction;
				}
			}
			else if (_4 < 0.0)
			{
				_1.IntersectionType = IntersectionTypes.Empty;
			}
			else if (_3 < 0.0)
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point0 = _1.Center + _4 * _1.Direction;
			}
			else
			{
				_1.IntersectionType = IntersectionTypes.Segment;
				_1.Point0 = _1.Center + _3 * _1.Direction;
				_1.Point1 = _1.Center + _4 * _1.Direction;
			}
		}
		else
		{
			_1.IntersectionType = IntersectionTypes.Empty;
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestRay2ConvexPolygon2(ref Ray2 _1, Polygon2 _1)
	{
		Edge2[] edges = _1.Edges;
		int num = edges.Length;
		for (int i = 0; i < num; i++)
		{
			Segment2 _2 = new Segment2(ref edges[i].Point0, ref edges[i].Point1);
			if (TestRay2Segment2(ref _1, ref _2))
			{
				return true;
			}
		}
		return false;
	}

	public static bool FindRay2ConvexPolygon2(ref Ray2 _1, Polygon2 _1, out Ray2ConvexPolygon2Intr _1)
	{
		Edge2[] edges = _1.Edges;
		int num = edges.Length;
		double num2 = 0.0;
		double num3 = double.PositiveInfinity;
		Vector2D direction = _1.Direction;
		for (int i = 0; i < num; i++)
		{
			Vector2D vector2D = edges[i].Point1 - edges[i].Point0;
			Vector2D vector2D2 = new Vector2D(vector2D.y, 0.0 - vector2D.x);
			double num4 = vector2D2.Dot(edges[i].Point0 - _1.Center);
			double num5 = vector2D2.Dot(direction);
			if (System.Math.Abs(num5) < 1E-05)
			{
				if (num4 < 0.0)
				{
					_1 = default;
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
						_1 = default;
						return false;
					}
				}
			}
			else if (num6 < num3)
			{
				num3 = num6;
				if (num3 < num2)
				{
					_1 = default;
					return false;
				}
			}
		}
		if (num3 - num2 > 1E-05)
		{
			_1.IntersectionType = IntersectionTypes.Segment;
			_1.Quantity = 2;
			_1.Point0 = _1.Center + num2 * direction;
			_1.Point1 = _1.Center + num3 * direction;
			_1.Parameter0 = num2;
			_1.Parameter1 = num3;
		}
		else
		{
			_1.IntersectionType = IntersectionTypes.Point;
			_1.Quantity = 1;
			_1.Point0 = _1.Center + num2 * direction;
			_1.Point1 = Vector2Dex.Zero;
			_1.Parameter0 = num2;
			_1.Parameter1 = 0.0;
		}
		return true;
	}

	public static bool TestRay2Polygon2(ref Ray2 _1, Polygon2 _1)
	{
		Edge2[] edges = _1.Edges;
		int num = edges.Length;
		for (int i = 0; i < num; i++)
		{
			Segment2 _2 = new Segment2(ref edges[i].Point0, ref edges[i].Point1);
			if (TestRay2Segment2(ref _1, ref _2))
			{
				return true;
			}
		}
		return false;
	}

	public static bool TestRay2Polygon2(ref Ray2 _1, Segment2[] _1)
	{
		int num = _1.Length;
		for (int i = 0; i < num; i++)
		{
			if (TestRay2Segment2(ref _1, ref _1[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool FindRay2Polygon2(ref Ray2 _1, Polygon2 _1, out Ray2Polygon2Intr _1)
	{
		Edge2[] edges = _1.Edges;
		int num = edges.Length;
		Ray2Segment2Intr ray2Segment2Intr = default;
		double num2 = double.PositiveInfinity;
		for (int i = 0; i < num; i++)
		{
			Segment2 _2 = new Segment2(edges[i].Point0, edges[i].Point1);
			if (FindRay2Segment2(ref _1, ref _2, out var _3) && _3.Parameter0 < num2)
			{
				if (_3.IntersectionType == IntersectionTypes.Segment)
				{
					num2 = _3.Parameter0;
					ray2Segment2Intr = _3;
				}
				else if (num2 - _3.Parameter0 > 1E-05)
				{
					num2 = _3.Parameter0;
					ray2Segment2Intr = _3;
				}
			}
		}
		if (num2 != double.PositiveInfinity)
		{
			_1.IntersectionType = ray2Segment2Intr.IntersectionType;
			_1.Point0 = ray2Segment2Intr.Point0;
			_1.Point1 = ray2Segment2Intr.Point1;
			_1.Parameter0 = ray2Segment2Intr.Parameter0;
			_1.Parameter1 = ray2Segment2Intr.Parameter1;
			return true;
		}
		_1 = default;
		return false;
	}

	public static bool FindRay2Polygon2(ref Ray2 _1, Segment2[] _1, out Ray2Polygon2Intr _1)
	{
		int num = _1.Length;
		Ray2Segment2Intr ray2Segment2Intr = default;
		double num2 = double.PositiveInfinity;
		for (int i = 0; i < num; i++)
		{
			if (FindRay2Segment2(ref _1, ref _1[i], out var _2) && _2.Parameter0 < num2)
			{
				if (_2.IntersectionType == IntersectionTypes.Segment)
				{
					num2 = _2.Parameter0;
					ray2Segment2Intr = _2;
				}
				else if (num2 - _2.Parameter0 > 1E-05)
				{
					num2 = _2.Parameter0;
					ray2Segment2Intr = _2;
				}
			}
		}
		if (num2 != double.PositiveInfinity)
		{
			_1.IntersectionType = ray2Segment2Intr.IntersectionType;
			_1.Point0 = ray2Segment2Intr.Point0;
			_1.Point1 = ray2Segment2Intr.Point1;
			_1.Parameter0 = ray2Segment2Intr.Parameter0;
			_1.Parameter1 = ray2Segment2Intr.Parameter1;
			return true;
		}
		_1 = default;
		return false;
	}

	private static IntersectionTypes Classify(ref Ray2 _1, ref Ray2 _1, out double _1, out double _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		_1 = (_1 = 0.0);
		double num = _1.Direction.DotPerp(_1.Direction);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = 1.0 / num;
			double num3 = vector2D.DotPerp(_1.Direction);
			_1 = num3 * num2;
			double num4 = vector2D.DotPerp(_1.Direction);
			_1 = num4 * num2;
			return IntersectionTypes.Point;
		}
		vector2D.Normalize();
		if (System.Math.Abs(vector2D.DotPerp(_1.Direction)) <= _dotThreshold)
		{
			_1 = Vector2D.Dot(_1.Center - _1.Center, _1.Direction);
			return IntersectionTypes.Ray;
		}
		return IntersectionTypes.Empty;
	}

	public static bool TestRay2Ray2(ref Ray2 _1, ref Ray2 _1, out IntersectionTypes _1)
	{
		_1 = Classify(ref _1, ref _1, out var _2, out var _3);
		if (_1 == IntersectionTypes.Point)
		{
			if (!(_2 >= 0.0 - _intervalThreshold) || !(_3 >= 0.0 - _intervalThreshold))
			{
				_1 = IntersectionTypes.Empty;
			}
		}
		else if (_1 == IntersectionTypes.Ray)
		{
			if (System.Math.Abs(_2) == 0.0)
			{
				if (Vector2D.Dot(_1.Direction, _1.Direction) < 0.0)
				{
					_1 = IntersectionTypes.Point;
				}
			}
			else if (_2 < 0.0 && Vector2D.Dot(_1.Direction, _1.Direction) < 0.0)
			{
				_1 = IntersectionTypes.Empty;
			}
		}
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestRay2Ray2(ref Ray2 _1, ref Ray2 _1)
	{
		IntersectionTypes _2;
		return TestRay2Ray2(ref _1, ref _1, out _2);
	}

	public static bool FindRay2Ray2(ref Ray2 _1, ref Ray2 _1, out Ray2Ray2Intr _1)
	{
		_1.IntersectionType = Classify(ref _1, ref _1, out var _2, out var _3);
		_1.Point = Vector2D.zero;
		_1.Parameter = 0.0;
		if (_1.IntersectionType == IntersectionTypes.Point)
		{
			if (_2 >= 0.0 - _intervalThreshold && _3 >= 0.0 - _intervalThreshold)
			{
				if (_2 < 0.0)
				{
					_2 = 0.0;
				}
				_1.Point = _1.Center + _2 * _1.Direction;
				_1.Parameter = _2;
			}
			else
			{
				_1.IntersectionType = IntersectionTypes.Empty;
			}
		}
		else if (_1.IntersectionType == IntersectionTypes.Ray)
		{
			if (System.Math.Abs(_2) == 0.0)
			{
				if (Vector2D.Dot(_1.Direction, _1.Direction) < 0.0)
				{
					_1.IntersectionType = IntersectionTypes.Point;
				}
				_1.Point = _1.Center;
			}
			else if (_2 < 0.0)
			{
				if (Vector2D.Dot(_1.Direction, _1.Direction) < 0.0)
				{
					_1.IntersectionType = IntersectionTypes.Empty;
				}
				else
				{
					_1.Point = _1.Center;
					_1.Parameter = _2;
				}
			}
			else
			{
				_1.Point = _1.Center;
				_1.Parameter = _2;
			}
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	private static IntersectionTypes Classify(ref Ray2 _1, ref Segment2 _1, out double _1, out double _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		_1 = (_1 = 0.0);
		double num = _1.Direction.DotPerp(_1.Direction);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = 1.0 / num;
			double num3 = vector2D.DotPerp(_1.Direction);
			_1 = num3 * num2;
			double num4 = vector2D.DotPerp(_1.Direction);
			_1 = num4 * num2;
			return IntersectionTypes.Point;
		}
		vector2D.Normalize();
		if (System.Math.Abs(vector2D.DotPerp(_1.Direction)) <= _dotThreshold)
		{
			_1 = Vector2D.Dot(_1.P0 - _1.Center, _1.Direction);
			_1 = Vector2D.Dot(_1.P1 - _1.Center, _1.Direction);
			if (_1 > _1)
			{
				double num5 = _1;
				_1 = _1;
				_1 = num5;
			}
			return IntersectionTypes.Segment;
		}
		return IntersectionTypes.Empty;
	}

	public static bool TestRay2Segment2(ref Ray2 _1, ref Segment2 _1, out IntersectionTypes _1)
	{
		_1 = Classify(ref _1, ref _1, out var _2, out var _3);
		if (_1 == IntersectionTypes.Point)
		{
			if (!(_2 >= 0.0 - _intervalThreshold) || !(System.Math.Abs(_3) <= _1.Extent + _intervalThreshold))
			{
				_1 = IntersectionTypes.Empty;
			}
		}
		else if (_1 == IntersectionTypes.Segment)
		{
			double _4;
			double _5;
			switch (FindSegment1Segment1(0.0, double.PositiveInfinity, _2, _3, out _4, out _5))
			{
			case 1:
				_1 = IntersectionTypes.Point;
				break;
			case 0:
				_1 = IntersectionTypes.Empty;
				break;
			}
		}
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestRay2Segment2(ref Ray2 _1, ref Segment2 _1)
	{
		IntersectionTypes _2;
		return TestRay2Segment2(ref _1, ref _1, out _2);
	}

	public static bool FindRay2Segment2(ref Ray2 _1, ref Segment2 _1, out Ray2Segment2Intr _1)
	{
		_1.IntersectionType = Classify(ref _1, ref _1, out var _2, out var _3);
		_1.Point0 = (_1.Point1 = Vector2D.zero);
		_1.Parameter0 = (_1.Parameter1 = 0.0);
		if (_1.IntersectionType == IntersectionTypes.Point)
		{
			if (_2 >= 0.0 - _intervalThreshold && System.Math.Abs(_3) <= _1.Extent)
			{
				_1.Point0 = _1.Center + _2 * _1.Direction;
				_1.Parameter0 = _2;
			}
			else
			{
				_1.IntersectionType = IntersectionTypes.Empty;
			}
		}
		else if (_1.IntersectionType == IntersectionTypes.Segment)
		{
			double _4;
			double _5;
			switch (FindSegment1Segment1(0.0, double.PositiveInfinity, _2, _3, out _4, out _5))
			{
			case 2:
				_1.Point0 = _1.Center + _4 * _1.Direction;
				_1.Point1 = _1.Center + _5 * _1.Direction;
				_1.Parameter0 = _4;
				_1.Parameter1 = _5;
				break;
			case 1:
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point0 = _1.Center + _4 * _1.Direction;
				_1.Parameter0 = _4;
				break;
			default:
				_1.IntersectionType = IntersectionTypes.Empty;
				break;
			}
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestRay2Triangle2(ref Ray2 _1, ref Triangle2 _1, out IntersectionTypes _1)
	{
		TriangleLineRelations(ref _1.Center, ref _1.Direction, ref _1, out var _2, out var _3, out var _4, out var _5, out var _6, out var _7, out var _8, out var _9, out var _);
		double _11;
		double _12;
		if (_8 == 3 || _9 == 3)
		{
			_1 = IntersectionTypes.Empty;
		}
		else if (GetInterval(ref _1.Center, ref _1.Direction, ref _1, _2, _3, _4, _5, _6, _7, out _11, out _12))
		{
			_1 = IntersectionTypes.Empty;
		}
		else
		{
			double _13;
			double _14;
			switch (FindSegment1Segment1(_11, _12, 0.0, double.PositiveInfinity, out _13, out _14))
			{
			case 2:
				_1 = IntersectionTypes.Segment;
				break;
			case 1:
				_1 = IntersectionTypes.Point;
				break;
			default:
				_1 = IntersectionTypes.Empty;
				break;
			}
		}
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestRay2Triangle2(ref Ray2 _1, ref Triangle2 _1)
	{
		IntersectionTypes _2;
		return TestRay2Triangle2(ref _1, ref _1, out _2);
	}

	public static bool FindRay2Triangle2(ref Ray2 _1, ref Triangle2 _1, out Ray2Triangle2Intr _1)
	{
		TriangleLineRelations(ref _1.Center, ref _1.Direction, ref _1, out var _2, out var _3, out var _4, out var _5, out var _6, out var _7, out var _8, out var _9, out var _);
		double _11;
		double _12;
		if (_8 == 3 || _9 == 3)
		{
			_1.IntersectionType = IntersectionTypes.Empty;
			_1.Quantity = 0;
			_1.Point0 = Vector2D.zero;
			_1.Point1 = Vector2D.zero;
		}
		else if (GetInterval(ref _1.Center, ref _1.Direction, ref _1, _2, _3, _4, _5, _6, _7, out _11, out _12))
		{
			_1.IntersectionType = IntersectionTypes.Empty;
			_1.Quantity = 0;
			_1.Point0 = Vector2D.zero;
			_1.Point1 = Vector2D.zero;
		}
		else
		{
			_1.Quantity = FindSegment1Segment1(_11, _12, 0.0, double.PositiveInfinity, out var _13, out var _14);
			if (_1.Quantity == 2)
			{
				_1.IntersectionType = IntersectionTypes.Segment;
				_1.Point0 = _1.Center + _13 * _1.Direction;
				_1.Point1 = _1.Center + _14 * _1.Direction;
			}
			else if (_1.Quantity == 1)
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point0 = _1.Center + _13 * _1.Direction;
				_1.Point1 = Vector2D.zero;
			}
			else
			{
				_1.IntersectionType = IntersectionTypes.Empty;
				_1.Point0 = Vector2D.zero;
				_1.Point1 = Vector2D.zero;
			}
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestSegment2AAB2(ref Segment2 _1, ref AAB2 _1)
	{
		_1.CalcCenterExtents(out var _2, out var _3);
		Vector2D vector2D = _1.Center - _2;
		double num = System.Math.Abs(_1.Direction.x);
		double num2 = System.Math.Abs(vector2D.x);
		double num3 = _3.x + _1.Extent * num;
		if (num2 > num3)
		{
			return false;
		}
		double num4 = System.Math.Abs(_1.Direction.y);
		double num5 = System.Math.Abs(vector2D.y);
		num3 = _3.y + _1.Extent * num4;
		if (num5 > num3)
		{
			return false;
		}
		Vector2D vector2D2 = _1.Direction.Perp();
		double num6 = System.Math.Abs(vector2D2.Dot(vector2D));
		double num7 = System.Math.Abs(vector2D2.x);
		double num8 = System.Math.Abs(vector2D2.y);
		num3 = _3.x * num7 + _3.y * num8;
		return num6 <= num3;
	}

	public static bool FindSegment2AAB2(ref Segment2 _1, ref AAB2 _1, out Segment2AAB2Intr _1)
	{
		return DoClipping(0.0 - _1.Extent, _1.Extent, ref _1.Center, ref _1.Direction, ref _1, _1: true, out _1.Quantity, out _1.Point0, out _1.Point1, out _1.IntersectionType);
	}

	public static bool TestSegment2Box2(ref Segment2 _1, ref Box2 _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = System.Math.Abs(_1.Direction.Dot(_1.Axis0));
		double num2 = System.Math.Abs(vector2D.Dot(_1.Axis0));
		double num3 = _1.Extents.x + _1.Extent * num;
		if (num2 > num3)
		{
			return false;
		}
		double num4 = System.Math.Abs(_1.Direction.Dot(_1.Axis1));
		double num5 = System.Math.Abs(vector2D.Dot(_1.Axis1));
		num3 = _1.Extents.y + _1.Extent * num4;
		if (num5 > num3)
		{
			return false;
		}
		Vector2D vector2D2 = _1.Direction.Perp();
		double num6 = System.Math.Abs(vector2D2.Dot(vector2D));
		double num7 = System.Math.Abs(vector2D2.Dot(_1.Axis0));
		double num8 = System.Math.Abs(vector2D2.Dot(_1.Axis1));
		num3 = _1.Extents.x * num7 + _1.Extents.y * num8;
		return num6 <= num3;
	}

	public static bool FindSegment2Box2(ref Segment2 _1, ref Box2 _1, out Segment2Box2Intr _1)
	{
		return DoClipping(0.0 - _1.Extent, _1.Extent, ref _1.Center, ref _1.Direction, ref _1, _1: true, out _1.Quantity, out _1.Point0, out _1.Point1, out _1.IntersectionType);
	}

	public static bool TestSegment2Circle2(ref Segment2 _1, ref Circle2 _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		double num = vector2D.sqrMagnitude - _1.Radius * _1.Radius;
		if (num <= 1E-05)
		{
			return true;
		}
		double num2 = Vector2D.Dot(_1.Direction, vector2D);
		if (num2 * num2 - num < -1E-05)
		{
			return false;
		}
		double num3 = System.Math.Abs(num2);
		if (!(_1.Extent * (_1.Extent - 2.0 * num3) + num <= 1E-05))
		{
			return num3 <= _1.Extent;
		}
		return true;
	}

	public static bool FindSegment2Circle2(ref Segment2 _1, ref Circle2 _1, out Segment2Circle2Intr _1)
	{
		bool flag = Find(ref _1.Center, ref _1.Direction, ref _1.Center, _1.Radius, out var _2, out var _3, out var _4);
		_1.Point0 = (_1.Point1 = Vector2D.zero);
		if (flag)
		{
			if (_2 == 1)
			{
				if (System.Math.Abs(_3) > _1.Extent + 1E-05)
				{
					_1.IntersectionType = IntersectionTypes.Empty;
				}
				else
				{
					_1.IntersectionType = IntersectionTypes.Point;
					_1.Point0 = _1.Center + _3 * _1.Direction;
				}
			}
			else
			{
				double num = _1.Extent + 1E-05;
				if (_4 < 0.0 - num || _3 > num)
				{
					_1.IntersectionType = IntersectionTypes.Empty;
				}
				else
				{
					if (_4 <= num)
					{
						if (_3 < 0.0 - num)
						{
							_2 = 1;
							_3 = _4;
						}
					}
					else
					{
						_2 = ((_3 >= 0.0 - num) ? 1 : 0);
					}
					switch (_2)
					{
					default:
						_1.IntersectionType = IntersectionTypes.Empty;
						break;
					case 1:
						_1.IntersectionType = IntersectionTypes.Point;
						_1.Point0 = _1.Center + _3 * _1.Direction;
						break;
					case 2:
						_1.IntersectionType = IntersectionTypes.Segment;
						_1.Point0 = _1.Center + _3 * _1.Direction;
						_1.Point1 = _1.Center + _4 * _1.Direction;
						break;
					}
				}
			}
		}
		else
		{
			_1.IntersectionType = IntersectionTypes.Empty;
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestSegment2ConvexPolygon2(ref Segment2 _1, Polygon2 _1)
	{
		Segment2ConvexPolygon2Intr _2;
		return FindSegment2ConvexPolygon2(ref _1, _1, out _2);
	}

	public static bool FindSegment2ConvexPolygon2(ref Segment2 _1, Polygon2 _1, out Segment2ConvexPolygon2Intr _1)
	{
		Edge2[] edges = _1.Edges;
		int num = edges.Length;
		double num2 = 0.0;
		double num3 = 1.0;
		Vector2D vector2D = _1.P1 - _1.P0;
		for (int i = 0; i < num; i++)
		{
			Vector2D vector2D2 = edges[i].Point1 - edges[i].Point0;
			Vector2D vector2D3 = new Vector2D(vector2D2.y, 0.0 - vector2D2.x);
			double num4 = vector2D3.Dot(edges[i].Point0 - _1.P0);
			double num5 = vector2D3.Dot(vector2D);
			if (System.Math.Abs(num5) < 1E-05)
			{
				if (num4 < 0.0)
				{
					_1 = default;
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
						_1 = default;
						return false;
					}
				}
			}
			else if (num6 < num3)
			{
				num3 = num6;
				if (num3 < num2)
				{
					_1 = default;
					return false;
				}
			}
		}
		if (num3 - num2 > 1E-05)
		{
			_1.IntersectionType = IntersectionTypes.Segment;
			_1.Quantity = 2;
			_1.Point0 = _1.P0 + num2 * vector2D;
			_1.Point1 = _1.P0 + num3 * vector2D;
			_1.Parameter0 = num2;
			_1.Parameter1 = num3;
		}
		else
		{
			_1.IntersectionType = IntersectionTypes.Point;
			_1.Quantity = 1;
			_1.Point0 = _1.P0 + num2 * vector2D;
			_1.Point1 = Vector2Dex.Zero;
			_1.Parameter0 = num2;
			_1.Parameter1 = 0.0;
		}
		return true;
	}

	private static IntersectionTypes Classify(ref Segment2 _1, ref Segment2 _1, out double _1, out double _1)
	{
		Vector2D vector2D = _1.Center - _1.Center;
		_1 = (_1 = 0.0);
		double num = _1.Direction.DotPerp(_1.Direction);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = 1.0 / num;
			double num3 = vector2D.DotPerp(_1.Direction);
			_1 = num3 * num2;
			double num4 = vector2D.DotPerp(_1.Direction);
			_1 = num4 * num2;
			return IntersectionTypes.Point;
		}
		vector2D.Normalize();
		if (System.Math.Abs(vector2D.DotPerp(_1.Direction)) <= _dotThreshold)
		{
			_1 = Vector2D.Dot(_1.P0 - _1.Center, _1.Direction);
			_1 = Vector2D.Dot(_1.P1 - _1.Center, _1.Direction);
			if (_1 > _1)
			{
				double num5 = _1;
				_1 = _1;
				_1 = num5;
			}
			return IntersectionTypes.Segment;
		}
		return IntersectionTypes.Empty;
	}

	public static bool TestSegment2Segment2(ref Segment2 _1, ref Segment2 _1, out IntersectionTypes _1)
	{
		_1 = Classify(ref _1, ref _1, out var _2, out var _3);
		if (_1 == IntersectionTypes.Point)
		{
			if (!(System.Math.Abs(_2) <= _1.Extent + _intervalThreshold) || !(System.Math.Abs(_3) <= _1.Extent + _intervalThreshold))
			{
				_1 = IntersectionTypes.Empty;
			}
		}
		else if (_1 == IntersectionTypes.Segment)
		{
			double _4;
			double _5;
			switch (FindSegment1Segment1(0.0 - _1.Extent, _1.Extent, _2, _3, out _4, out _5))
			{
			case 1:
				_1 = IntersectionTypes.Point;
				break;
			case 0:
				_1 = IntersectionTypes.Empty;
				break;
			}
		}
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestSegment2Segment2(ref Segment2 _1, ref Segment2 _1)
	{
		IntersectionTypes _2;
		return TestSegment2Segment2(ref _1, ref _1, out _2);
	}

	public static bool FindSegment2Segment2(ref Segment2 _1, ref Segment2 _1, out Segment2Segment2Intr _1)
	{
		_1.IntersectionType = Classify(ref _1, ref _1, out var _2, out var _3);
		_1.Point0 = (_1.Point1 = Vector2D.zero);
		_1.Parameter0 = (_1.Parameter1 = 0.0);
		if (_1.IntersectionType == IntersectionTypes.Point)
		{
			if (System.Math.Abs(_2) <= _1.Extent + _intervalThreshold && System.Math.Abs(_3) <= _1.Extent + _intervalThreshold)
			{
				_1.Point0 = _1.Center + _2 * _1.Direction;
				_1.Parameter0 = _2 / (_1.Extent * 2.0) + 0.5;
			}
			else
			{
				_1.IntersectionType = IntersectionTypes.Empty;
			}
		}
		else if (_1.IntersectionType == IntersectionTypes.Segment)
		{
			double _4;
			double _5;
			switch (FindSegment1Segment1(0.0 - _1.Extent, _1.Extent, _2, _3, out _4, out _5))
			{
			case 2:
			{
				_1.Point0 = _1.Center + _4 * _1.Direction;
				_1.Point1 = _1.Center + _5 * _1.Direction;
				double num2 = _1.Extent * 2.0;
				_1.Parameter0 = _4 / num2 + 0.5;
				_1.Parameter1 = _5 / num2 + 0.5;
				break;
			}
			case 1:
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point0 = _1.Center + _4 * _1.Direction;
				double num = _1.Extent * 2.0;
				_1.Parameter0 = _4 / num + 0.5;
				break;
			}
			default:
				_1.IntersectionType = IntersectionTypes.Empty;
				break;
			}
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestSegment2Triangle2(ref Segment2 _1, ref Triangle2 _1, out IntersectionTypes _1)
	{
		TriangleLineRelations(ref _1.Center, ref _1.Direction, ref _1, out var _2, out var _3, out var _4, out var _5, out var _6, out var _7, out var _8, out var _9, out var _);
		double _11;
		double _12;
		if (_8 == 3 || _9 == 3)
		{
			_1 = IntersectionTypes.Empty;
		}
		else if (GetInterval(ref _1.Center, ref _1.Direction, ref _1, _2, _3, _4, _5, _6, _7, out _11, out _12))
		{
			_1 = IntersectionTypes.Empty;
		}
		else
		{
			double _13;
			double _14;
			switch (FindSegment1Segment1(_11, _12, 0.0 - _1.Extent, _1.Extent, out _13, out _14))
			{
			case 2:
				_1 = IntersectionTypes.Segment;
				break;
			case 1:
				_1 = IntersectionTypes.Point;
				break;
			default:
				_1 = IntersectionTypes.Empty;
				break;
			}
		}
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestSegment2Triangle2(ref Segment2 _1, ref Triangle2 _1)
	{
		IntersectionTypes _2;
		return TestSegment2Triangle2(ref _1, ref _1, out _2);
	}

	public static bool FindSegment2Triangle2(ref Segment2 _1, ref Triangle2 _1, out Segment2Triangle2Intr _1)
	{
		TriangleLineRelations(ref _1.Center, ref _1.Direction, ref _1, out var _2, out var _3, out var _4, out var _5, out var _6, out var _7, out var _8, out var _9, out var _);
		double _11;
		double _12;
		if (_8 == 3 || _9 == 3)
		{
			_1.IntersectionType = IntersectionTypes.Empty;
			_1.Quantity = 0;
			_1.Point0 = Vector2D.zero;
			_1.Point1 = Vector2D.zero;
		}
		else if (GetInterval(ref _1.Center, ref _1.Direction, ref _1, _2, _3, _4, _5, _6, _7, out _11, out _12))
		{
			_1.IntersectionType = IntersectionTypes.Empty;
			_1.Quantity = 0;
			_1.Point0 = Vector2D.zero;
			_1.Point1 = Vector2D.zero;
		}
		else
		{
			_1.Quantity = FindSegment1Segment1(_11, _12, 0.0 - _1.Extent, _1.Extent, out var _13, out var _14);
			if (_1.Quantity == 2)
			{
				_1.IntersectionType = IntersectionTypes.Segment;
				_1.Point0 = _1.Center + _13 * _1.Direction;
				_1.Point1 = _1.Center + _14 * _1.Direction;
			}
			else if (_1.Quantity == 1)
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point0 = _1.Center + _13 * _1.Direction;
				_1.Point1 = Vector3D.zero;
			}
			else
			{
				_1.IntersectionType = IntersectionTypes.Empty;
				_1.Point0 = Vector2D.zero;
				_1.Point1 = Vector2D.zero;
			}
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	private static int WhichSide(ref Triangle2 _1, ref Vector2D _1, ref Vector2D _1)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		double num4 = _1.Dot(_1.V0 - _1);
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
		num4 = _1.Dot(_1.V1 - _1);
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
		num4 = _1.Dot(_1.V2 - _1);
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

	private static void ClipConvexPolygonAgainstLine(ref Vector2D _1, ref Vector2D _1, ref int _1, ref Triangle2Triangle2Intr _1)
	{
		Vector2D vector2D = new Vector2D(_1.y - _1.y, _1.x - _1.x);
		double num = vector2D.Dot(_1);
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = -1;
		Float6 @float = default;
		for (int i = 0; i < _1; i++)
		{
			double num6 = vector2D.Dot(_1[i]) - num;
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
				int num9 = num8 - 1;
				double num10 = @float[num8] / (@float[num8] - @float[num9]);
				triangle2Triangle2Intr[num7++] = _1[num8] + num10 * (_1[num9] - _1[num8]);
				while (num8 < _1 && @float[num8] > 0.0)
				{
					triangle2Triangle2Intr[num7++] = _1[num8++];
				}
				if (num8 < _1)
				{
					num9 = num8 - 1;
				}
				else
				{
					num8 = 0;
					num9 = _1 - 1;
				}
				num10 = @float[num8] / (@float[num8] - @float[num9]);
				triangle2Triangle2Intr[num7++] = _1[num8] + num10 * (_1[num9] - _1[num8]);
			}
			else
			{
				int num8 = 0;
				while (num8 < _1 && @float[num8] > 0.0)
				{
					triangle2Triangle2Intr[num7++] = _1[num8++];
				}
				int num9 = num8 - 1;
				double num11 = @float[num8] / (@float[num8] - @float[num9]);
				triangle2Triangle2Intr[num7++] = _1[num8] + num11 * (_1[num9] - _1[num8]);
				for (; num8 < _1 && @float[num8] <= 0.0; num8++)
				{
				}
				if (num8 < _1)
				{
					num9 = num8 - 1;
					num11 = @float[num8] / (@float[num8] - @float[num9]);
					triangle2Triangle2Intr[num7++] = _1[num8] + num11 * (_1[num9] - _1[num8]);
					while (num8 < _1 && @float[num8] > 0.0)
					{
						triangle2Triangle2Intr[num7++] = _1[num8++];
					}
				}
				else
				{
					num9 = _1 - 1;
					num11 = @float[0] / (@float[0] - @float[num9]);
					triangle2Triangle2Intr[num7++] = _1[0] + num11 * (_1[num9] - _1[0]);
				}
			}
			_1 = num7;
			_1 = triangle2Triangle2Intr;
			return;
		}
		if (num4 == 0)
		{
			_1 = 0;
			return;
		}
		int num12 = ((System.Math.Abs(vector2D.y) > System.Math.Abs(vector2D.x)) ? 1 : 0);
		double num13 = double.PositiveInfinity;
		double num14 = double.NegativeInfinity;
		double num15;
		double num16;
		if (num12 == 0)
		{
			for (int j = 0; j < _1; j++)
			{
				if (@float[j] == 0.0)
				{
					double y = _1[j].y;
					if (y > num14)
					{
						num14 = y;
					}
					if (y < num13)
					{
						num13 = y;
					}
				}
			}
			if (_1.y < _1.y)
			{
				num15 = _1.y;
				num16 = _1.y;
			}
			else
			{
				num15 = _1.y;
				num16 = _1.y;
			}
		}
		else
		{
			for (int k = 0; k < _1; k++)
			{
				if (@float[k] == 0.0)
				{
					double x = _1[k].x;
					if (x > num14)
					{
						num14 = x;
					}
					if (x < num13)
					{
						num13 = x;
					}
				}
			}
			if (_1.x < _1.x)
			{
				num15 = _1.x;
				num16 = _1.x;
			}
			else
			{
				num15 = _1.x;
				num16 = _1.x;
			}
		}
		int num17 = FindSegment1Segment1(num13, num14, num15, num16, out var _2, out var _3);
		if (num17 > 0)
		{
			if (num12 == 0)
			{
				_1.Point0 = new Vector2D((num - vector2D.y * _2) / vector2D.x, _2);
				if (num17 == 2)
				{
					_1.Point1 = new Vector2D((num - vector2D.y * _3) / vector2D.x, _3);
				}
			}
			else
			{
				_1.Point0 = new Vector2D(_2, (num - vector2D.x * _2) / vector2D.y);
				if (num17 == 2)
				{
					_1.Point1 = new Vector2D(_3, (num - vector2D.x * _3) / vector2D.y);
				}
			}
			_1.IntersectionType = ((num17 == 1) ? IntersectionTypes.Point : IntersectionTypes.Segment);
			_1.Quantity = num17;
			_1 = -1;
		}
		else
		{
			_1 = 0;
		}
	}

	public static bool TestTriangle2Triangle2(ref Triangle2 _1, ref Triangle2 _1)
	{
		Vector2D _2 = default;
		Vector2D vector2D = default;
		Vector2D vector2D2 = default;
		vector2D = _1.V0;
		vector2D2 = _1.V1;
		_2.x = vector2D2.y - vector2D.y;
		_2.y = vector2D.x - vector2D2.x;
		if (WhichSide(ref _1, ref vector2D, ref _2) > 0)
		{
			return false;
		}
		vector2D = _1.V1;
		vector2D2 = _1.V2;
		_2.x = vector2D2.y - vector2D.y;
		_2.y = vector2D.x - vector2D2.x;
		if (WhichSide(ref _1, ref vector2D, ref _2) > 0)
		{
			return false;
		}
		vector2D = _1.V2;
		vector2D2 = _1.V0;
		_2.x = vector2D2.y - vector2D.y;
		_2.y = vector2D.x - vector2D2.x;
		if (WhichSide(ref _1, ref vector2D, ref _2) > 0)
		{
			return false;
		}
		vector2D = _1.V0;
		vector2D2 = _1.V1;
		_2.x = vector2D2.y - vector2D.y;
		_2.y = vector2D.x - vector2D2.x;
		if (WhichSide(ref _1, ref vector2D, ref _2) > 0)
		{
			return false;
		}
		vector2D = _1.V1;
		vector2D2 = _1.V2;
		_2.x = vector2D2.y - vector2D.y;
		_2.y = vector2D.x - vector2D2.x;
		if (WhichSide(ref _1, ref vector2D, ref _2) > 0)
		{
			return false;
		}
		vector2D = _1.V2;
		vector2D2 = _1.V0;
		_2.x = vector2D2.y - vector2D.y;
		_2.y = vector2D.x - vector2D2.x;
		if (WhichSide(ref _1, ref vector2D, ref _2) > 0)
		{
			return false;
		}
		return true;
	}

	public static bool FindTriangle2Triangle2(ref Triangle2 _1, ref Triangle2 _1, out Triangle2Triangle2Intr _1)
	{
		_1 = default;
		_1.Point0 = _1.V0;
		_1.Point1 = _1.V1;
		_1.Point2 = _1.V2;
		int _2 = 3;
		ClipConvexPolygonAgainstLine(ref _1.V2, ref _1.V0, ref _2, ref _1);
		if (_2 == 0)
		{
			return false;
		}
		if (_2 < 0)
		{
			return true;
		}
		ClipConvexPolygonAgainstLine(ref _1.V0, ref _1.V1, ref _2, ref _1);
		if (_2 == 0)
		{
			return false;
		}
		if (_2 < 0)
		{
			return true;
		}
		ClipConvexPolygonAgainstLine(ref _1.V1, ref _1.V2, ref _2, ref _1);
		if (_2 == 0)
		{
			return false;
		}
		if (_2 < 0)
		{
			return true;
		}
		_1.IntersectionType = IntersectionTypes.Polygon;
		_1.Quantity = _2;
		return true;
	}

	public static bool TestAAB3AAB3(ref AAB3 _1, ref AAB3 _1)
	{
		if (_1.Max.x < _1.Min.x || _1.Min.x > _1.Max.x)
		{
			return false;
		}
		if (_1.Max.y < _1.Min.y || _1.Min.y > _1.Max.y)
		{
			return false;
		}
		if (_1.Max.z < _1.Min.z || _1.Min.z > _1.Max.z)
		{
			return false;
		}
		return true;
	}

	public static bool FindAAB3AAB3(ref AAB3 _1, ref AAB3 _1, out AAB3 _1)
	{
		_1 = default;
		if (_1.Max.x < _1.Min.x || _1.Min.x > _1.Max.x)
		{
			return false;
		}
		if (_1.Max.y < _1.Min.y || _1.Min.y > _1.Max.y)
		{
			return false;
		}
		if (_1.Max.z < _1.Min.z || _1.Min.z > _1.Max.z)
		{
			return false;
		}
		_1.Max.x = ((_1.Max.x <= _1.Max.x) ? _1.Max.x : _1.Max.x);
		_1.Min.x = ((_1.Min.x <= _1.Min.x) ? _1.Min.x : _1.Min.x);
		_1.Max.y = ((_1.Max.y <= _1.Max.y) ? _1.Max.y : _1.Max.y);
		_1.Min.y = ((_1.Min.y <= _1.Min.y) ? _1.Min.y : _1.Min.y);
		_1.Max.z = ((_1.Max.z <= _1.Max.z) ? _1.Max.z : _1.Max.z);
		_1.Min.z = ((_1.Min.z <= _1.Min.z) ? _1.Min.z : _1.Min.z);
		return true;
	}

	public static bool TestAAB3AAB3OverlapX(ref AAB3 _1, ref AAB3 _1)
	{
		if (_1.Max.x >= _1.Min.x)
		{
			return _1.Min.x <= _1.Max.x;
		}
		return false;
	}

	public static bool TestAAB3AAB3OverlapY(ref AAB3 _1, ref AAB3 _1)
	{
		if (_1.Max.y >= _1.Min.y)
		{
			return _1.Min.y <= _1.Max.y;
		}
		return false;
	}

	public static bool TestAAB3AAB3OverlapZ(ref AAB3 _1, ref AAB3 _1)
	{
		if (_1.Max.z >= _1.Min.z)
		{
			return _1.Min.z <= _1.Max.z;
		}
		return false;
	}

	public static bool TestAAB3Sphere3(ref AAB3 _1, ref Sphere3 _1)
	{
		double num = 0.0;
		double x = _1.Center.x;
		if (x < _1.Min.x)
		{
			double num2 = x - _1.Min.x;
			num += num2 * num2;
		}
		else if (x > _1.Max.x)
		{
			double num2 = x - _1.Max.x;
			num += num2 * num2;
		}
		x = _1.Center.y;
		if (x < _1.Min.y)
		{
			double num2 = x - _1.Min.y;
			num += num2 * num2;
		}
		else if (x > _1.Max.y)
		{
			double num2 = x - _1.Max.y;
			num += num2 * num2;
		}
		x = _1.Center.z;
		if (x < _1.Min.z)
		{
			double num2 = x - _1.Min.z;
			num += num2 * num2;
		}
		else if (x > _1.Max.z)
		{
			double num2 = x - _1.Max.z;
			num += num2 * num2;
		}
		return num <= _1.Radius * _1.Radius;
	}

	public static bool TestBox3Box3(ref Box3 _1, ref Box3 _1)
	{
		double num = 0.99999;
		bool flag = false;
		Vector3D axis = _1.Axis0;
		Vector3D axis2 = _1.Axis1;
		Vector3D axis3 = _1.Axis2;
		Vector3D axis4 = _1.Axis0;
		Vector3D axis5 = _1.Axis1;
		Vector3D axis6 = _1.Axis2;
		double x = _1.Extents.x;
		double y = _1.Extents.y;
		double z = _1.Extents.z;
		double x2 = _1.Extents.x;
		double y2 = _1.Extents.y;
		double z2 = _1.Extents.z;
		Vector3D vector3D = _1.Center - _1.Center;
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
		double num8 = axis.Dot(vector3D);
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
		double num18 = axis2.Dot(vector3D);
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
		double num26 = axis3.Dot(vector3D);
		double num27 = System.Math.Abs(num26);
		num10 = x2 * num21 + y2 * num23 + z2 * num25;
		num11 = z + num10;
		if (num27 > num11)
		{
			return false;
		}
		double num28 = System.Math.Abs(axis4.Dot(vector3D));
		num11 = x * num3 + y * num13 + z * num21 + x2;
		if (num28 > num11)
		{
			return false;
		}
		double num29 = System.Math.Abs(axis5.Dot(vector3D));
		num11 = x * num5 + y * num15 + z * num23 + y2;
		if (num29 > num11)
		{
			return false;
		}
		double num30 = System.Math.Abs(axis6.Dot(vector3D));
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

	public static bool TestBox3Capsule3(ref Box3 _1, ref Capsule3 _1)
	{
		return Distance.Segment3Box3(ref _1.Segment, ref _1) <= _1.Radius;
	}

	public static bool TestBox3Sphere3(ref Box3 _1, ref Sphere3 _1)
	{
		double num = 0.0;
		Vector3D vector3D = _1.Center - _1.Center;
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
		num2 = vector3D.Dot(_1.Axis1);
		x = _1.Extents.y;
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
		num2 = vector3D.Dot(_1.Axis2);
		x = _1.Extents.z;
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
		return num <= _1.Radius * _1.Radius;
	}

	public static bool TestCapsule3Capsule3(ref Capsule3 _1, ref Capsule3 _1)
	{
		double num = _1.Radius + _1.Radius;
		return Distance.SqrSegment3Segment3(ref _1.Segment, ref _1.Segment) <= num * num;
	}

	public static bool TestCapsule3Capsule3(ref Capsule3 _1, ref Capsule3 _1, out ContactInfo _1)
	{
		double num = _1.Radius + _1.Radius;
		double num2 = Distance.SqrSegment3Segment3(ref _1.Segment, ref _1.Segment, out var _2, out var _3);
		if (num2 <= num * num)
		{
			if (num2 > 1E-05)
			{
				double num3 = System.Math.Sqrt(num2);
				_1.Normal = (_2 - _3) / num3;
				_1.Point = _3 + _1.Normal * _1.Radius;
				_1.Depth = _1.Radius + _1.Radius - num3;
			}
			else
			{
				double num4 = Distance.SqrPoint3Segment3(ref _1.Segment.Center, ref _1.Segment, out var _4);
				if (num4 > 1E-05)
				{
					double num5 = System.Math.Sqrt(num4);
					_1.Normal = (_1.Segment.Center - _4) / num5;
					_1.Point = _3 + _1.Normal * _1.Radius;
				}
				else
				{
					_1.Normal = new Vector3D(1.0, 0.0, 0.0);
					_1.Point = _3;
				}
				_1.Depth = _1.Radius + _1.Radius;
			}
			return true;
		}
		_1.Point = (_1.Normal = Vector3D.zero);
		_1.Depth = 0.0;
		return false;
	}

	private static bool DoClipping(double _1, double _1, ref Vector3D _1, ref Vector3D _1, ref AAB3 _1, bool _1, out int _1, out Vector3D _1, out Vector3D _1, out IntersectionTypes _1)
	{
		_1.CalcCenterExtents(out var _2, out var _3);
		Vector3D vector3D = new Vector3D(_1.x - _2.x, _1.y - _2.y, _1.z - _2.z);
		double num = _1;
		double num2 = _1;
		if (Clip(_1.x, 0.0 - vector3D.x - _3.x, ref _1, ref _1) && Clip(0.0 - _1.x, vector3D.x - _3.x, ref _1, ref _1) && Clip(_1.y, 0.0 - vector3D.y - _3.y, ref _1, ref _1) && Clip(0.0 - _1.y, vector3D.y - _3.y, ref _1, ref _1) && Clip(_1.z, 0.0 - vector3D.z - _3.z, ref _1, ref _1) && Clip(0.0 - _1.z, vector3D.z - _3.z, ref _1, ref _1) && (_1 || _1 != num || _1 != num2))
		{
			if (_1 > _1)
			{
				_1 = IntersectionTypes.Segment;
				_1 = 2;
				_1 += _1 * _1;
				_1 += _1 * _1;
			}
			else
			{
				_1 = IntersectionTypes.Point;
				_1 = 1;
				_1 += _1 * _1;
				_1 = Vector3Dex.Zero;
			}
		}
		else
		{
			_1 = IntersectionTypes.Empty;
			_1 = 0;
			_1 = Vector3Dex.Zero;
			_1 = Vector3Dex.Zero;
		}
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestLine3AAB3(ref Line3 _1, ref AAB3 _1)
	{
		_1.CalcCenterExtents(out var _2, out var _3);
		Vector3D vector3D = _1.Center - _2;
		Vector3D vector3D2 = _1.Direction.Cross(vector3D);
		double num = System.Math.Abs(_1.Direction.y);
		double num2 = System.Math.Abs(_1.Direction.z);
		double num3 = System.Math.Abs(vector3D2.x);
		double num4 = _3.y * num2 + _3.z * num;
		if (num3 > num4)
		{
			return false;
		}
		double num5 = System.Math.Abs(_1.Direction.x);
		double num6 = System.Math.Abs(vector3D2.y);
		num4 = _3.x * num2 + _3.z * num5;
		if (num6 > num4)
		{
			return false;
		}
		double num7 = System.Math.Abs(vector3D2.z);
		num4 = _3.x * num + _3.y * num5;
		if (num7 > num4)
		{
			return false;
		}
		return true;
	}

	public static bool FindLine3AAB3(ref Line3 _1, ref AAB3 _1, out Line3AAB3Intr _1)
	{
		return DoClipping(double.NegativeInfinity, double.PositiveInfinity, ref _1.Center, ref _1.Direction, ref _1, _1: true, out _1.Quantity, out _1.Point0, out _1.Point1, out _1.IntersectionType);
	}

	private static bool DoClipping(double _1, double _1, ref Vector3D _1, ref Vector3D _1, ref Box3 _1, bool _1, out int _1, out Vector3D _1, out Vector3D _1, out IntersectionTypes _1)
	{
		Vector3D vector3D = _1 - _1.Center;
		Vector3D vector3D2 = new Vector3D(vector3D.Dot(_1.Axis0), vector3D.Dot(_1.Axis1), vector3D.Dot(_1.Axis2));
		Vector3D vector3D3 = new Vector3D(_1.Dot(_1.Axis0), _1.Dot(_1.Axis1), _1.Dot(_1.Axis2));
		double num = _1;
		double num2 = _1;
		if (Clip(vector3D3.x, 0.0 - vector3D2.x - _1.Extents.x, ref _1, ref _1) && Clip(0.0 - vector3D3.x, vector3D2.x - _1.Extents.x, ref _1, ref _1) && Clip(vector3D3.y, 0.0 - vector3D2.y - _1.Extents.y, ref _1, ref _1) && Clip(0.0 - vector3D3.y, vector3D2.y - _1.Extents.y, ref _1, ref _1) && Clip(vector3D3.z, 0.0 - vector3D2.z - _1.Extents.z, ref _1, ref _1) && Clip(0.0 - vector3D3.z, vector3D2.z - _1.Extents.z, ref _1, ref _1) && (_1 || _1 != num || _1 != num2))
		{
			if (_1 > _1)
			{
				_1 = IntersectionTypes.Segment;
				_1 = 2;
				_1 += _1 * _1;
				_1 += _1 * _1;
			}
			else
			{
				_1 = IntersectionTypes.Point;
				_1 = 1;
				_1 += _1 * _1;
				_1 = Vector3Dex.Zero;
			}
		}
		else
		{
			_1 = IntersectionTypes.Empty;
			_1 = 0;
			_1 = Vector3Dex.Zero;
			_1 = Vector3Dex.Zero;
		}
		return _1 != IntersectionTypes.Empty;
	}

	public static bool TestLine3Box3(ref Line3 _1, ref Box3 _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		Vector3D vector3D2 = _1.Direction.Cross(vector3D);
		double num = System.Math.Abs(_1.Direction.Dot(_1.Axis1));
		double num2 = System.Math.Abs(_1.Direction.Dot(_1.Axis2));
		double num3 = System.Math.Abs(vector3D2.Dot(_1.Axis0));
		double num4 = _1.Extents.y * num2 + _1.Extents.z * num;
		if (num3 > num4)
		{
			return false;
		}
		double num5 = System.Math.Abs(_1.Direction.Dot(_1.Axis0));
		double num6 = System.Math.Abs(vector3D2.Dot(_1.Axis1));
		num4 = _1.Extents.x * num2 + _1.Extents.z * num5;
		if (num6 > num4)
		{
			return false;
		}
		double num7 = System.Math.Abs(vector3D2.Dot(_1.Axis2));
		num4 = _1.Extents.x * num + _1.Extents.y * num5;
		if (num7 > num4)
		{
			return false;
		}
		return true;
	}

	public static bool FindLine3Box3(ref Line3 _1, ref Box3 _1, out Line3Box3Intr _1)
	{
		return DoClipping(double.NegativeInfinity, double.PositiveInfinity, ref _1.Center, ref _1.Direction, ref _1, _1: true, out _1.Quantity, out _1.Point0, out _1.Point1, out _1.IntersectionType);
	}

	public static bool TestLine3Circle3(ref Line3 _1, ref Circle3 _1)
	{
		Line3Circle3Intr _2;
		return FindLine3Circle3(ref _1, ref _1, out _2);
	}

	public static bool FindLine3Circle3(ref Line3 _1, ref Circle3 _1, out Line3Circle3Intr _1)
	{
		double num = _1.Direction.Dot(_1.Normal);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = (0.0 - _1.Normal.Dot(_1.Center - _1.Center)) / num;
			Vector3D vector3D = _1.Eval(num2);
			if ((vector3D - _1.Center).sqrMagnitude <= _1.Radius * _1.Radius)
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point = vector3D;
				return true;
			}
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.Point = Vector3D.zero;
		return false;
	}

	public static bool TestLine3Plane3(ref Line3 _1, ref Plane3 _1, out IntersectionTypes _1)
	{
		if (System.Math.Abs(_1.Direction.Dot(_1.Normal)) > _dotThreshold)
		{
			_1 = IntersectionTypes.Point;
			return true;
		}
		if (System.Math.Abs(_1.SignedDistanceTo(ref _1.Center)) <= _distanceThreshold)
		{
			_1 = IntersectionTypes.Line;
			return true;
		}
		_1 = IntersectionTypes.Empty;
		return false;
	}

	public static bool TestLine3Plane3(ref Line3 _1, ref Plane3 _1)
	{
		IntersectionTypes _2;
		return TestLine3Plane3(ref _1, ref _1, out _2);
	}

	public static bool FindLine3Plane3(ref Line3 _1, ref Plane3 _1, out Line3Plane3Intr _1)
	{
		double num = _1.Direction.Dot(_1.Normal);
		double num2 = _1.SignedDistanceTo(ref _1.Center);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			_1.LineParameter = (0.0 - num2) / num;
			_1.IntersectionType = IntersectionTypes.Point;
			_1.Point = _1.Eval(_1.LineParameter);
			return true;
		}
		if (System.Math.Abs(num2) <= _distanceThreshold)
		{
			_1.LineParameter = 0.0;
			_1.IntersectionType = IntersectionTypes.Line;
			_1.Point = Vector3D.zero;
			return true;
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.LineParameter = 0.0;
		_1.Point = Vector3D.zero;
		return false;
	}

	public static bool TestLine3Polygon3(ref Line3 _1, Polygon3 _1)
	{
		Line3Polygon3Intr _2;
		return FindLine3Polygon3(ref _1, _1, out _2);
	}

	public static bool FindLine3Polygon3(ref Line3 _1, Polygon3 _1, out Line3Polygon3Intr _1)
	{
		Plane3 plane = _1.Plane;
		double num = _1.Direction.Dot(plane.Normal);
		double num2 = plane.SignedDistanceTo(ref _1.Center);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num3 = (0.0 - num2) / num;
			Vector3D vector3D = _1.Eval(num3);
			ProjectionPlanes projectionPlane = plane.Normal.GetProjectionPlane();
			Polygon2 polygon = Polygon2.CreateProjected(_1, projectionPlane);
			Vector2D vector2D = vector3D.ToVector2(projectionPlane);
			if (polygon.ContainsSimple(vector2D))
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point = vector3D;
				return true;
			}
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.Point = Vector3D.zero;
		return false;
	}

	private static bool Point3InsideRectangle3(ref Vector3D _1, ref Rectangle3 _1)
	{
		Vector3D vector3D = _1 - _1.Center;
		double num = vector3D.Dot(_1.Axis0);
		double num2 = vector3D.Dot(_1.Axis1);
		double x = _1.Extents.x;
		if (num < 0.0 - x)
		{
			return false;
		}
		if (num > x)
		{
			return false;
		}
		x = _1.Extents.y;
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

	public static bool TestLine3Rectangle3(ref Line3 _1, ref Rectangle3 _1)
	{
		Line3Rectangle3Intr _2;
		return FindLine3Rectangle3(ref _1, ref _1, out _2);
	}

	public static bool FindLine3Rectangle3(ref Line3 _1, ref Rectangle3 _1, out Line3Rectangle3Intr _1)
	{
		double num = _1.Direction.Dot(_1.Normal);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = (0.0 - _1.Normal.Dot(_1.Center - _1.Center)) / num;
			Vector3D _2 = _1.Eval(num2);
			if (Point3InsideRectangle3(ref _2, ref _1))
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point = _2;
				return true;
			}
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.Point = Vector3D.zero;
		return false;
	}

	public static bool TestLine3Sphere3(ref Line3 _1, ref Sphere3 _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = vector3D.sqrMagnitude - _1.Radius * _1.Radius;
		double num2 = _1.Direction.Dot(vector3D);
		return num2 * num2 - num >= -1E-05;
	}

	public static bool FindLine3Sphere3(ref Line3 _1, ref Sphere3 _1, out Line3Sphere3Intr _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = vector3D.Dot(vector3D) - _1.Radius * _1.Radius;
		double num2 = _1.Direction.Dot(vector3D);
		double num3 = num2 * num2 - num;
		if (num3 < -1E-05)
		{
			_1 = default;
		}
		else if (num3 > 1E-05)
		{
			double num4 = System.Math.Sqrt(num3);
			_1.LineParameter0 = 0.0 - num2 - num4;
			_1.LineParameter1 = 0.0 - num2 + num4;
			_1.Point0 = _1.Center + _1.LineParameter0 * _1.Direction;
			_1.Point1 = _1.Center + _1.LineParameter1 * _1.Direction;
			_1.IntersectionType = IntersectionTypes.Segment;
			_1.Quantity = 2;
		}
		else
		{
			_1.LineParameter0 = 0.0 - num2;
			_1.LineParameter1 = 0.0;
			_1.Point0 = _1.Center + _1.LineParameter0 * _1.Direction;
			_1.Point1 = Vector3D.zero;
			_1.IntersectionType = IntersectionTypes.Point;
			_1.Quantity = 1;
		}
		return (float)_1.Quantity > 0f;
	}

	public static bool TestLine3Triangle3(ref Line3 _1, ref Triangle3 _1, out IntersectionTypes _1)
	{
		Vector3D vector3D = _1.Center - _1.V0;
		Vector3D vector3D2 = _1.V1 - _1.V0;
		Vector3D vector3D3 = _1.V2 - _1.V0;
		Vector3D vector3D4 = vector3D2.Cross(vector3D3);
		double num = _1.Direction.Dot(vector3D4);
		double num2;
		if (num > _dotThreshold)
		{
			num2 = 1.0;
		}
		else
		{
			if (!(num < 0.0 - _dotThreshold))
			{
				_1 = IntersectionTypes.Empty;
				return false;
			}
			num2 = -1.0;
			num = 0.0 - num;
		}
		double num3 = num2 * _1.Direction.Dot(vector3D.Cross(vector3D3));
		if (num3 >= -1E-05)
		{
			double num4 = num2 * _1.Direction.Dot(vector3D2.Cross(vector3D));
			if (num4 >= -1E-05 && num3 + num4 <= num + 1E-05)
			{
				_1 = IntersectionTypes.Point;
				return true;
			}
		}
		_1 = IntersectionTypes.Empty;
		return false;
	}

	public static bool TestLine3Triangle3(ref Line3 _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, out IntersectionTypes _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		return TestLine3Triangle3(ref _1, ref _2, out _1);
	}

	public static bool TestLine3Triangle3(ref Line3 _1, Vector3D _1, Vector3D _1, Vector3D _1, out IntersectionTypes _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		return TestLine3Triangle3(ref _1, ref _2, out _1);
	}

	public static bool TestLine3Triangle3(ref Line3 _1, ref Triangle3 _1)
	{
		IntersectionTypes _2;
		return TestLine3Triangle3(ref _1, ref _1, out _2);
	}

	public static bool TestLine3Triangle3(ref Line3 _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		IntersectionTypes _3;
		return TestLine3Triangle3(ref _1, ref _2, out _3);
	}

	public static bool TestLine3Triangle3(ref Line3 _1, Vector3D _1, Vector3D _1, Vector3D _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		IntersectionTypes _3;
		return TestLine3Triangle3(ref _1, ref _2, out _3);
	}

	public static bool FindLine3Triangle3(ref Line3 _1, ref Triangle3 _1, out Line3Triangle3Intr _1)
	{
		Vector3D vector3D = _1.Center - _1.V0;
		Vector3D vector3D2 = _1.V1 - _1.V0;
		Vector3D vector3D3 = _1.V2 - _1.V0;
		Vector3D vector3D4 = vector3D2.Cross(vector3D3);
		double num = _1.Direction.Dot(vector3D4);
		double num2;
		if (num > _dotThreshold)
		{
			num2 = 1.0;
		}
		else
		{
			if (!(num < 0.0 - _dotThreshold))
			{
				_1 = default;
				return false;
			}
			num2 = -1.0;
			num = 0.0 - num;
		}
		double num3 = num2 * _1.Direction.Dot(vector3D.Cross(vector3D3));
		if (num3 >= -1E-05)
		{
			double num4 = num2 * _1.Direction.Dot(vector3D2.Cross(vector3D));
			if (num4 >= -1E-05 && num3 + num4 <= num + 1E-05)
			{
				double num5 = (0.0 - num2) * vector3D.Dot(vector3D4);
				double num6 = 1.0 / num;
				_1.IntersectionType = IntersectionTypes.Point;
				_1.LineParameter = num5 * num6;
				_1.Point = _1.Eval(_1.LineParameter);
				_1.TriBary1 = num3 * num6;
				_1.TriBary2 = num4 * num6;
				_1.TriBary0 = 1.0 - _1.TriBary1 - _1.TriBary2;
				return true;
			}
		}
		_1 = default;
		return false;
	}

	public static bool FindLine3Triangle3(ref Line3 _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, out Line3Triangle3Intr _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		return FindLine3Triangle3(ref _1, ref _2, out _1);
	}

	public static bool FindLine3Triangle3(ref Line3 _1, Vector3D _1, Vector3D _1, Vector3D _1, out Line3Triangle3Intr _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		return FindLine3Triangle3(ref _1, ref _2, out _1);
	}

	public static bool TestPlane3AAB3(ref Plane3 _1, ref AAB3 _1)
	{
		Vector3D _2 = default;
		Vector3D _3 = default;
		if (_1.Normal.x >= 0.0)
		{
			_2.x = _1.Min.x;
			_3.x = _1.Max.x;
		}
		else
		{
			_2.x = _1.Max.x;
			_3.x = _1.Min.x;
		}
		if (_1.Normal.y >= 0.0)
		{
			_2.y = _1.Min.y;
			_3.y = _1.Max.y;
		}
		else
		{
			_2.y = _1.Max.y;
			_3.y = _1.Min.y;
		}
		if (_1.Normal.z >= 0.0)
		{
			_2.z = _1.Min.z;
			_3.z = _1.Max.z;
		}
		else
		{
			_2.z = _1.Max.z;
			_3.z = _1.Min.z;
		}
		if (_1.SignedDistanceTo(ref _2) >= 0.0)
		{
			return false;
		}
		return _1.SignedDistanceTo(ref _3) > 0.0;
	}

	public static bool TestPlane3Box3(ref Plane3 _1, ref Box3 _1)
	{
		double value = _1.Extents.x * _1.Normal.Dot(_1.Axis0);
		double value2 = _1.Extents.y * _1.Normal.Dot(_1.Axis1);
		double value3 = _1.Extents.z * _1.Normal.Dot(_1.Axis2);
		double num = System.Math.Abs(value) + System.Math.Abs(value2) + System.Math.Abs(value3);
		return System.Math.Abs(_1.SignedDistanceTo(ref _1.Center)) <= num;
	}

	public static bool TestPlane3Plane3(ref Plane3 _1, ref Plane3 _1)
	{
		return System.Math.Abs(_1.Normal.Dot(_1.Normal)) < 0.99999;
	}

	public static bool FindPlane3Plane3(ref Plane3 _1, ref Plane3 _1, out Plane3Plane3Intr _1)
	{
		double num = _1.Normal.Dot(_1.Normal);
		if (System.Math.Abs(num) >= 0.99999)
		{
			double value = ((!(num >= 0.0)) ? (_1.Constant + _1.Constant) : (_1.Constant - _1.Constant));
			if (System.Math.Abs(value) < 1E-05)
			{
				_1.IntersectionType = IntersectionTypes.Plane;
				_1.Line = default;
				return true;
			}
			_1.IntersectionType = IntersectionTypes.Empty;
			_1.Line = default;
			return false;
		}
		double num2 = 1.0 / (1.0 - num * num);
		double num3 = (_1.Constant - num * _1.Constant) * num2;
		double num4 = (_1.Constant - num * _1.Constant) * num2;
		_1.IntersectionType = IntersectionTypes.Line;
		_1.Line.Center = num3 * _1.Normal + num4 * _1.Normal;
		_1.Line.Direction = _1.Normal.UnitCross(_1.Normal);
		return true;
	}

	public static bool TestPlane3Sphere3(ref Plane3 _1, ref Sphere3 _1)
	{
		return System.Math.Abs(_1.SignedDistanceTo(ref _1.Center)) <= _1.Radius + 1E-05;
	}

	public static bool FindPlane3Sphere3(ref Plane3 _1, ref Sphere3 _1, out Plane3Sphere3Intr _1)
	{
		double num = _1.SignedDistanceTo(ref _1.Center);
		double num2 = System.Math.Abs(num);
		if (num2 <= _1.Radius + 1E-05)
		{
			if (num2 >= _1.Radius - 1E-05)
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Circle = default;
			}
			else
			{
				Vector3D _2 = _1.Center - num * _1.Normal;
				double num3 = System.Math.Sqrt(System.Math.Abs(_1.Radius * _1.Radius - num2 * num2));
				_1.IntersectionType = IntersectionTypes.Other;
				_1.Circle = new Circle3(ref _2, ref _1.Normal, num3);
			}
			return true;
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.Circle = default;
		return false;
	}

	public static bool TestPlane3Triangle3(ref Plane3 _1, ref Triangle3 _1)
	{
		double num = 0.0;
		double num2 = _1.SignedDistanceTo(ref _1.V0);
		if (System.Math.Abs(num2) <= _distanceThreshold)
		{
			num2 = num;
		}
		double num3 = _1.SignedDistanceTo(ref _1.V1);
		if (System.Math.Abs(num3) <= _distanceThreshold)
		{
			num3 = num;
		}
		double num4 = _1.SignedDistanceTo(ref _1.V2);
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

	public static bool FindPlane3Triangle3(ref Plane3 _1, ref Triangle3 _1, out Plane3Triangle3Intr _1)
	{
		double num = 0.0;
		double num2 = _1.SignedDistanceTo(ref _1.V0);
		if (System.Math.Abs(num2) <= _distanceThreshold)
		{
			num2 = num;
		}
		double num3 = _1.SignedDistanceTo(ref _1.V1);
		if (System.Math.Abs(num3) <= _distanceThreshold)
		{
			num3 = num;
		}
		double num4 = _1.SignedDistanceTo(ref _1.V2);
		if (System.Math.Abs(num4) <= _distanceThreshold)
		{
			num4 = num;
		}
		Vector3D v = _1.V0;
		Vector3D v2 = _1.V1;
		Vector3D v3 = _1.V2;
		_1.Point0 = (_1.Point1 = (_1.Point2 = Vector3D.zero));
		if (num2 > num)
		{
			if (num3 > num)
			{
				if (num4 > num)
				{
					_1.IntersectionType = IntersectionTypes.Empty;
					_1.Quantity = 0;
				}
				else if (num4 < num)
				{
					_1.Quantity = 2;
					_1.Point0 = v + num2 / (num2 - num4) * (v3 - v);
					_1.Point1 = v2 + num3 / (num3 - num4) * (v3 - v2);
					_1.IntersectionType = IntersectionTypes.Segment;
				}
				else
				{
					_1.Quantity = 1;
					_1.Point0 = v3;
					_1.IntersectionType = IntersectionTypes.Point;
				}
			}
			else if (num3 < num)
			{
				if (num4 > num)
				{
					_1.Quantity = 2;
					_1.Point0 = v + num2 / (num2 - num3) * (v2 - v);
					_1.Point1 = v2 + num3 / (num3 - num4) * (v3 - v2);
					_1.IntersectionType = IntersectionTypes.Segment;
				}
				else if (num4 < num)
				{
					_1.Quantity = 2;
					_1.Point0 = v + num2 / (num2 - num3) * (v2 - v);
					_1.Point1 = v + num2 / (num2 - num4) * (v3 - v);
					_1.IntersectionType = IntersectionTypes.Segment;
				}
				else
				{
					_1.Quantity = 2;
					_1.Point0 = v + num2 / (num2 - num3) * (v2 - v);
					_1.Point1 = v3;
					_1.IntersectionType = IntersectionTypes.Segment;
				}
			}
			else if (num4 > num)
			{
				_1.Quantity = 1;
				_1.Point0 = v2;
				_1.IntersectionType = IntersectionTypes.Point;
			}
			else if (num4 < num)
			{
				_1.Quantity = 2;
				_1.Point0 = v + num2 / (num2 - num4) * (v3 - v);
				_1.Point1 = v2;
				_1.IntersectionType = IntersectionTypes.Segment;
			}
			else
			{
				_1.Quantity = 2;
				_1.Point0 = v2;
				_1.Point1 = v3;
				_1.IntersectionType = IntersectionTypes.Segment;
			}
		}
		else if (num2 < num)
		{
			if (num3 > num)
			{
				if (num4 > num)
				{
					_1.Quantity = 2;
					_1.Point0 = v + num2 / (num2 - num3) * (v2 - v);
					_1.Point1 = v + num2 / (num2 - num4) * (v3 - v);
					_1.IntersectionType = IntersectionTypes.Segment;
				}
				else if (num4 < num)
				{
					_1.Quantity = 2;
					_1.Point0 = v + num2 / (num2 - num3) * (v2 - v);
					_1.Point1 = v2 + num3 / (num3 - num4) * (v3 - v2);
					_1.IntersectionType = IntersectionTypes.Segment;
				}
				else
				{
					_1.Quantity = 2;
					_1.Point0 = v + num2 / (num2 - num3) * (v2 - v);
					_1.Point1 = v3;
					_1.IntersectionType = IntersectionTypes.Segment;
				}
			}
			else if (num3 < num)
			{
				if (num4 > num)
				{
					_1.Quantity = 2;
					_1.Point0 = v + num2 / (num2 - num4) * (v3 - v);
					_1.Point1 = v2 + num3 / (num3 - num4) * (v3 - v2);
					_1.IntersectionType = IntersectionTypes.Segment;
				}
				else if (num4 < num)
				{
					_1.Quantity = 0;
					_1.IntersectionType = IntersectionTypes.Empty;
				}
				else
				{
					_1.Quantity = 1;
					_1.Point0 = v3;
					_1.IntersectionType = IntersectionTypes.Point;
				}
			}
			else if (num4 > num)
			{
				_1.Quantity = 2;
				_1.Point0 = v + num2 / (num2 - num4) * (v3 - v);
				_1.Point1 = v2;
				_1.IntersectionType = IntersectionTypes.Segment;
			}
			else if (num4 < num)
			{
				_1.Quantity = 1;
				_1.Point0 = v2;
				_1.IntersectionType = IntersectionTypes.Point;
			}
			else
			{
				_1.Quantity = 2;
				_1.Point0 = v2;
				_1.Point1 = v3;
				_1.IntersectionType = IntersectionTypes.Segment;
			}
		}
		else if (num3 > num)
		{
			if (num4 > num)
			{
				_1.Quantity = 1;
				_1.Point0 = v;
				_1.IntersectionType = IntersectionTypes.Point;
			}
			else if (num4 < num)
			{
				_1.Quantity = 2;
				_1.Point0 = v2 + num3 / (num3 - num4) * (v3 - v2);
				_1.Point1 = v;
				_1.IntersectionType = IntersectionTypes.Segment;
			}
			else
			{
				_1.Quantity = 2;
				_1.Point0 = v;
				_1.Point1 = v3;
				_1.IntersectionType = IntersectionTypes.Segment;
			}
		}
		else if (num3 < num)
		{
			if (num4 > num)
			{
				_1.Quantity = 2;
				_1.Point0 = v2 + num3 / (num3 - num4) * (v3 - v2);
				_1.Point1 = v;
				_1.IntersectionType = IntersectionTypes.Segment;
			}
			else if (num4 < num)
			{
				_1.Quantity = 1;
				_1.Point0 = v;
				_1.IntersectionType = IntersectionTypes.Point;
			}
			else
			{
				_1.Quantity = 2;
				_1.Point0 = v;
				_1.Point1 = v3;
				_1.IntersectionType = IntersectionTypes.Segment;
			}
		}
		else if (num4 > num)
		{
			_1.Quantity = 2;
			_1.Point0 = v;
			_1.Point1 = v2;
			_1.IntersectionType = IntersectionTypes.Segment;
		}
		else if (num4 < num)
		{
			_1.Quantity = 2;
			_1.Point0 = v;
			_1.Point1 = v2;
			_1.IntersectionType = IntersectionTypes.Segment;
		}
		else
		{
			_1.Quantity = 3;
			_1.Point0 = v;
			_1.Point1 = v2;
			_1.Point2 = v3;
			_1.IntersectionType = IntersectionTypes.Polygon;
		}
		return _1.IntersectionType != IntersectionTypes.Empty;
	}

	public static bool TestRay3AAB3(ref Ray3 _1, ref AAB3 _1)
	{
		_1.CalcCenterExtents(out var _2, out var _3);
		Vector3D vector3D = _1.Center - _2;
		double x = _1.Direction.x;
		double num = System.Math.Abs(x);
		double x2 = vector3D.x;
		if (System.Math.Abs(x2) > _3.x && x2 * x >= 0.0)
		{
			return false;
		}
		double y = _1.Direction.y;
		double num2 = System.Math.Abs(y);
		double y2 = vector3D.y;
		if (System.Math.Abs(y2) > _3.y && y2 * y >= 0.0)
		{
			return false;
		}
		double z = _1.Direction.z;
		double num3 = System.Math.Abs(z);
		double z2 = vector3D.z;
		if (System.Math.Abs(z2) > _3.z && z2 * z >= 0.0)
		{
			return false;
		}
		Vector3D vector3D2 = _1.Direction.Cross(vector3D);
		double num4 = System.Math.Abs(vector3D2.x);
		double num5 = _3.y * num3 + _3.z * num2;
		if (num4 > num5)
		{
			return false;
		}
		double num6 = System.Math.Abs(vector3D2.y);
		num5 = _3.x * num3 + _3.z * num;
		if (num6 > num5)
		{
			return false;
		}
		double num7 = System.Math.Abs(vector3D2.z);
		num5 = _3.x * num2 + _3.y * num;
		if (num7 > num5)
		{
			return false;
		}
		return true;
	}

	public static bool FindRay3AAB3(ref Ray3 _1, ref AAB3 _1, out Ray3AAB3Intr _1)
	{
		return DoClipping(0.0, double.PositiveInfinity, ref _1.Center, ref _1.Direction, ref _1, _1: true, out _1.Quantity, out _1.Point0, out _1.Point1, out _1.IntersectionType);
	}

	public static bool TestRay3Box3(ref Ray3 _1, ref Box3 _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = _1.Direction.Dot(_1.Axis0);
		double num2 = System.Math.Abs(num);
		double num3 = vector3D.Dot(_1.Axis0);
		if (System.Math.Abs(num3) > _1.Extents.x && num3 * num >= 0.0)
		{
			return false;
		}
		double num4 = _1.Direction.Dot(_1.Axis1);
		double num5 = System.Math.Abs(num4);
		double num6 = vector3D.Dot(_1.Axis1);
		if (System.Math.Abs(num6) > _1.Extents.y && num6 * num4 >= 0.0)
		{
			return false;
		}
		double num7 = _1.Direction.Dot(_1.Axis2);
		double num8 = System.Math.Abs(num7);
		double num9 = vector3D.Dot(_1.Axis2);
		if (System.Math.Abs(num9) > _1.Extents.z && num9 * num7 >= 0.0)
		{
			return false;
		}
		Vector3D vector3D2 = _1.Direction.Cross(vector3D);
		double num10 = System.Math.Abs(vector3D2.Dot(_1.Axis0));
		double num11 = _1.Extents.y * num8 + _1.Extents.z * num5;
		if (num10 > num11)
		{
			return false;
		}
		double num12 = System.Math.Abs(vector3D2.Dot(_1.Axis1));
		num11 = _1.Extents.x * num8 + _1.Extents.z * num2;
		if (num12 > num11)
		{
			return false;
		}
		double num13 = System.Math.Abs(vector3D2.Dot(_1.Axis2));
		num11 = _1.Extents.x * num5 + _1.Extents.y * num2;
		if (num13 > num11)
		{
			return false;
		}
		return true;
	}

	public static bool FindRay3Box3(ref Ray3 _1, ref Box3 _1, out Ray3Box3Intr _1)
	{
		return DoClipping(0.0, double.PositiveInfinity, ref _1.Center, ref _1.Direction, ref _1, _1: true, out _1.Quantity, out _1.Point0, out _1.Point1, out _1.IntersectionType);
	}

	public static bool TestRay3Circle3(ref Ray3 _1, ref Circle3 _1)
	{
		Ray3Circle3Intr _2;
		return FindRay3Circle3(ref _1, ref _1, out _2);
	}

	public static bool FindRay3Circle3(ref Ray3 _1, ref Circle3 _1, out Ray3Circle3Intr _1)
	{
		double num = _1.Direction.Dot(_1.Normal);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = (0.0 - _1.Normal.Dot(_1.Center - _1.Center)) / num;
			if (num2 >= 0.0 - _intervalThreshold)
			{
				Vector3D vector3D = _1.Center + num2 * _1.Direction;
				if ((vector3D - _1.Center).sqrMagnitude <= _1.Radius * _1.Radius)
				{
					_1.IntersectionType = IntersectionTypes.Point;
					_1.Point = vector3D;
					return true;
				}
			}
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.Point = Vector3D.zero;
		return false;
	}

	public static bool TestRay3Plane3(ref Ray3 _1, ref Plane3 _1, out IntersectionTypes _1)
	{
		bool result = FindRay3Plane3(ref _1, ref _1, out var _2);
		_1 = _2.IntersectionType;
		return result;
	}

	public static bool TestRay3Plane3(ref Ray3 _1, ref Plane3 _1)
	{
		Ray3Plane3Intr _2;
		return FindRay3Plane3(ref _1, ref _1, out _2);
	}

	public static bool FindRay3Plane3(ref Ray3 _1, ref Plane3 _1, out Ray3Plane3Intr _1)
	{
		double num = _1.Direction.Dot(_1.Normal);
		double num2 = _1.SignedDistanceTo(ref _1.Center);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num3 = (0.0 - num2) / num;
			if (num3 >= 0.0 - _intervalThreshold)
			{
				_1.RayParameter = num3;
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point = _1.Center + num3 * _1.Direction;
				return true;
			}
			_1.IntersectionType = IntersectionTypes.Empty;
			_1.RayParameter = 0.0;
			_1.Point = Vector3D.zero;
			return false;
		}
		if (System.Math.Abs(num2) <= _distanceThreshold)
		{
			_1.RayParameter = 0.0;
			_1.IntersectionType = IntersectionTypes.Ray;
			_1.Point = Vector3D.zero;
			return true;
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.RayParameter = 0.0;
		_1.Point = Vector3D.zero;
		return false;
	}

	public static bool TestRay3Polygon3(ref Ray3 _1, Polygon3 _1)
	{
		Ray3Polygon3Intr _2;
		return FindRay3Polygon3(ref _1, _1, out _2);
	}

	public static bool FindRay3Polygon3(ref Ray3 _1, Polygon3 _1, out Ray3Polygon3Intr _1)
	{
		Plane3 plane = _1.Plane;
		double num = _1.Direction.Dot(plane.Normal);
		double num2 = plane.SignedDistanceTo(ref _1.Center);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num3 = (0.0 - num2) / num;
			if (!(num3 >= 0.0 - _intervalThreshold))
			{
				_1.IntersectionType = IntersectionTypes.Empty;
				_1.Point = Vector3D.zero;
				return false;
			}
			Vector3D vector3D = _1.Center + num3 * _1.Direction;
			ProjectionPlanes projectionPlane = plane.Normal.GetProjectionPlane();
			Polygon2 polygon = Polygon2.CreateProjected(_1, projectionPlane);
			Vector2D vector2D = vector3D.ToVector2(projectionPlane);
			if (polygon.ContainsSimple(vector2D))
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point = vector3D;
				return true;
			}
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.Point = Vector3D.zero;
		return false;
	}

	public static bool TestRay3Rectangle3(ref Ray3 _1, ref Rectangle3 _1)
	{
		Ray3Rectangle3Intr _2;
		return FindRay3Rectangle3(ref _1, ref _1, out _2);
	}

	public static bool FindRay3Rectangle3(ref Ray3 _1, ref Rectangle3 _1, out Ray3Rectangle3Intr _1)
	{
		double num = _1.Direction.Dot(_1.Normal);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = (0.0 - _1.Normal.Dot(_1.Center - _1.Center)) / num;
			if (num2 >= 0.0 - _intervalThreshold)
			{
				Vector3D _2 = _1.Center + num2 * _1.Direction;
				if (Point3InsideRectangle3(ref _2, ref _1))
				{
					_1.IntersectionType = IntersectionTypes.Point;
					_1.Point = _2;
					return true;
				}
			}
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.Point = Vector3D.zero;
		return false;
	}

	public static bool TestRay3Sphere3(ref Ray3 _1, ref Sphere3 _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = vector3D.Dot(vector3D) - _1.Radius * _1.Radius;
		if (num <= 0.0)
		{
			return true;
		}
		double num2 = _1.Direction.Dot(vector3D);
		if (num2 >= 0.0)
		{
			return false;
		}
		return num2 * num2 >= num;
	}

	public static bool FindRay3Sphere3(ref Ray3 _1, ref Sphere3 _1, out Ray3Sphere3Intr _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = vector3D.Dot(vector3D) - _1.Radius * _1.Radius;
		double num2;
		double d;
		if (num <= 0.0)
		{
			num2 = _1.Direction.Dot(vector3D);
			d = num2 * num2 - num;
			double num3 = System.Math.Sqrt(d);
			_1.RayParameter0 = 0.0 - num2 + num3;
			_1.RayParameter1 = 0.0;
			_1.Point0 = _1.Center + _1.RayParameter0 * _1.Direction;
			_1.Point1 = Vector3D.zero;
			_1.Quantity = 1;
			_1.IntersectionType = IntersectionTypes.Point;
			return true;
		}
		num2 = _1.Direction.Dot(vector3D);
		if (num2 >= 0.0)
		{
			_1 = default;
			return false;
		}
		d = num2 * num2 - num;
		if (d < 0.0)
		{
			_1 = default;
		}
		else if (d >= 1E-05)
		{
			double num3 = System.Math.Sqrt(d);
			_1.RayParameter0 = 0.0 - num2 - num3;
			_1.RayParameter1 = 0.0 - num2 + num3;
			_1.Point0 = _1.Center + _1.RayParameter0 * _1.Direction;
			_1.Point1 = _1.Center + _1.RayParameter1 * _1.Direction;
			_1.Quantity = 2;
			_1.IntersectionType = IntersectionTypes.Segment;
		}
		else
		{
			_1.RayParameter0 = 0.0 - num2;
			_1.RayParameter1 = 0.0;
			_1.Point0 = _1.Center + _1.RayParameter0 * _1.Direction;
			_1.Point1 = Vector3D.zero;
			_1.Quantity = 1;
			_1.IntersectionType = IntersectionTypes.Point;
		}
		return _1.Quantity > 0;
	}

	public static bool TestRay3Triangle3(ref Ray3 _1, ref Triangle3 _1, out IntersectionTypes _1)
	{
		Vector3D vector3D = _1.Center - _1.V0;
		Vector3D vector3D2 = _1.V1 - _1.V0;
		Vector3D vector3D3 = _1.V2 - _1.V0;
		Vector3D vector3D4 = vector3D2.Cross(vector3D3);
		double num = _1.Direction.Dot(vector3D4);
		double num2;
		if (num > _dotThreshold)
		{
			num2 = 1.0;
		}
		else
		{
			if (!(num < 0.0 - _dotThreshold))
			{
				_1 = IntersectionTypes.Empty;
				return false;
			}
			num2 = -1.0;
			num = 0.0 - num;
		}
		double num3 = num2 * _1.Direction.Dot(vector3D.Cross(vector3D3));
		if (num3 >= -1E-05)
		{
			double num4 = num2 * _1.Direction.Dot(vector3D2.Cross(vector3D));
			if (num4 >= -1E-05 && num3 + num4 <= num + 1E-05 && (0.0 - num2) * vector3D.Dot(vector3D4) >= 0.0 - _intervalThreshold)
			{
				_1 = IntersectionTypes.Point;
				return true;
			}
		}
		_1 = IntersectionTypes.Empty;
		return false;
	}

	public static bool TestRay3Triangle3(ref Ray3 _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, out IntersectionTypes _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		return TestRay3Triangle3(ref _1, ref _2, out _1);
	}

	public static bool TestRay3Triangle3(ref Ray3 _1, Vector3D _1, Vector3D _1, Vector3D _1, out IntersectionTypes _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		return TestRay3Triangle3(ref _1, ref _2, out _1);
	}

	public static bool TestRay3Triangle3(ref Ray3 _1, ref Triangle3 _1)
	{
		IntersectionTypes _2;
		return TestRay3Triangle3(ref _1, ref _1, out _2);
	}

	public static bool TestRay3Triangle3(ref Ray3 _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		IntersectionTypes _3;
		return TestRay3Triangle3(ref _1, ref _2, out _3);
	}

	public static bool TestRay3Triangle3(ref Ray3 _1, Vector3D _1, Vector3D _1, Vector3D _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		IntersectionTypes _3;
		return TestRay3Triangle3(ref _1, ref _2, out _3);
	}

	public static bool FindRay3Triangle3(ref Ray3 _1, ref Triangle3 _1, out Ray3Triangle3Intr _1)
	{
		Vector3D vector3D = _1.Center - _1.V0;
		Vector3D vector3D2 = _1.V1 - _1.V0;
		Vector3D vector3D3 = _1.V2 - _1.V0;
		Vector3D vector3D4 = vector3D2.Cross(vector3D3);
		double num = _1.Direction.Dot(vector3D4);
		double num2;
		if (num > _dotThreshold)
		{
			num2 = 1.0;
		}
		else
		{
			if (!(num < 0.0 - _dotThreshold))
			{
				_1 = default;
				return false;
			}
			num2 = -1.0;
			num = 0.0 - num;
		}
		double num3 = num2 * _1.Direction.Dot(vector3D.Cross(vector3D3));
		if (num3 >= -1E-05)
		{
			double num4 = num2 * _1.Direction.Dot(vector3D2.Cross(vector3D));
			if (num4 >= -1E-05 && num3 + num4 <= num + 1E-05)
			{
				double num5 = (0.0 - num2) * vector3D.Dot(vector3D4);
				if (num5 >= 0.0 - _intervalThreshold)
				{
					double num6 = 1.0 / num;
					_1.IntersectionType = IntersectionTypes.Point;
					_1.RayParameter = num5 * num6;
					_1.Point = _1.Eval(_1.RayParameter);
					_1.TriBary1 = num3 * num6;
					_1.TriBary2 = num4 * num6;
					_1.TriBary0 = 1.0 - _1.TriBary1 - _1.TriBary2;
					return true;
				}
			}
		}
		_1 = default;
		return false;
	}

	public static bool FindRay3Triangle3(ref Ray3 _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, out Ray3Triangle3Intr _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		return FindRay3Triangle3(ref _1, ref _2, out _1);
	}

	public static bool FindRay3Triangle3(ref Ray3 _1, Vector3D _1, Vector3D _1, Vector3D _1, out Ray3Triangle3Intr _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		return FindRay3Triangle3(ref _1, ref _2, out _1);
	}

	public static bool TestSegment3AAB3(ref Segment3 _1, ref AAB3 _1)
	{
		_1.CalcCenterExtents(out var _2, out var _3);
		Vector3D vector3D = _1.Center - _2;
		double num = System.Math.Abs(_1.Direction.x);
		double num2 = System.Math.Abs(vector3D.x);
		double num3 = _3.x + _1.Extent * num;
		if (num2 > num3)
		{
			return false;
		}
		double num4 = System.Math.Abs(_1.Direction.y);
		double num5 = System.Math.Abs(vector3D.y);
		num3 = _3.y + _1.Extent * num4;
		if (num5 > num3)
		{
			return false;
		}
		double num6 = System.Math.Abs(_1.Direction.z);
		double num7 = System.Math.Abs(vector3D.z);
		num3 = _3.z + _1.Extent * num6;
		if (num7 > num3)
		{
			return false;
		}
		Vector3D vector3D2 = _1.Direction.Cross(vector3D);
		double num8 = System.Math.Abs(vector3D2.x);
		num3 = _3.y * num6 + _3.z * num4;
		if (num8 > num3)
		{
			return false;
		}
		double num9 = System.Math.Abs(vector3D2.y);
		num3 = _3.x * num6 + _3.z * num;
		if (num9 > num3)
		{
			return false;
		}
		double num10 = System.Math.Abs(vector3D2.z);
		num3 = _3.x * num4 + _3.y * num;
		if (num10 > num3)
		{
			return false;
		}
		return true;
	}

	public static bool FindSegment3AAB3(ref Segment3 _1, ref AAB3 _1, out Segment3AAB3Intr _1)
	{
		return DoClipping(0.0 - _1.Extent, _1.Extent, ref _1.Center, ref _1.Direction, ref _1, _1: true, out _1.Quantity, out _1.Point0, out _1.Point1, out _1.IntersectionType);
	}

	public static bool TestSegment3Box3(ref Segment3 _1, ref Box3 _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = System.Math.Abs(_1.Direction.Dot(_1.Axis0));
		double num2 = System.Math.Abs(vector3D.Dot(_1.Axis0));
		double num3 = _1.Extents.x + _1.Extent * num;
		if (num2 > num3)
		{
			return false;
		}
		double num4 = System.Math.Abs(_1.Direction.Dot(_1.Axis1));
		double num5 = System.Math.Abs(vector3D.Dot(_1.Axis1));
		num3 = _1.Extents.y + _1.Extent * num4;
		if (num5 > num3)
		{
			return false;
		}
		double num6 = System.Math.Abs(_1.Direction.Dot(_1.Axis2));
		double num7 = System.Math.Abs(vector3D.Dot(_1.Axis2));
		num3 = _1.Extents.z + _1.Extent * num6;
		if (num7 > num3)
		{
			return false;
		}
		Vector3D vector3D2 = _1.Direction.Cross(vector3D);
		double num8 = System.Math.Abs(vector3D2.Dot(_1.Axis0));
		num3 = _1.Extents.y * num6 + _1.Extents.z * num4;
		if (num8 > num3)
		{
			return false;
		}
		double num9 = System.Math.Abs(vector3D2.Dot(_1.Axis1));
		num3 = _1.Extents.x * num6 + _1.Extents.z * num;
		if (num9 > num3)
		{
			return false;
		}
		double num10 = System.Math.Abs(vector3D2.Dot(_1.Axis2));
		num3 = _1.Extents.x * num4 + _1.Extents.y * num;
		if (num10 > num3)
		{
			return false;
		}
		return true;
	}

	public static bool FindSegment3Box3(ref Segment3 _1, ref Box3 _1, out Segment3Box3Intr _1)
	{
		return DoClipping(0.0 - _1.Extent, _1.Extent, ref _1.Center, ref _1.Direction, ref _1, _1: true, out _1.Quantity, out _1.Point0, out _1.Point1, out _1.IntersectionType);
	}

	public static bool TestSegment3Circle3(ref Segment3 _1, ref Circle3 _1)
	{
		Segment3Circle3Intr _2;
		return FindSegment3Circle3(ref _1, ref _1, out _2);
	}

	public static bool FindSegment3Circle3(ref Segment3 _1, ref Circle3 _1, out Segment3Circle3Intr _1)
	{
		double num = _1.Direction.Dot(_1.Normal);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = (0.0 - _1.Normal.Dot(_1.Center - _1.Center)) / num;
			if (System.Math.Abs(num2) <= _1.Extent + _intervalThreshold)
			{
				Vector3D vector3D = _1.Center + num2 * _1.Direction;
				if ((vector3D - _1.Center).sqrMagnitude <= _1.Radius * _1.Radius)
				{
					_1.IntersectionType = IntersectionTypes.Point;
					_1.Point = vector3D;
					return true;
				}
			}
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.Point = Vector3D.zero;
		return false;
	}

	public static bool TestSegment3Plane3(ref Segment3 _1, ref Plane3 _1, out IntersectionTypes _1)
	{
		Vector3D _2 = _1.P0;
		double num = _1.SignedDistanceTo(ref _2);
		if (System.Math.Abs(num) <= _distanceThreshold)
		{
			num = 0.0;
		}
		Vector3D _3 = _1.P1;
		double num2 = _1.SignedDistanceTo(ref _3);
		if (System.Math.Abs(num2) <= _distanceThreshold)
		{
			num2 = 0.0;
		}
		double num3 = num * num2;
		if (num3 < 0.0)
		{
			_1 = IntersectionTypes.Point;
			return true;
		}
		if (num3 > 0.0)
		{
			_1 = IntersectionTypes.Empty;
			return false;
		}
		if (num != 0.0 || num2 != 0.0)
		{
			_1 = IntersectionTypes.Point;
			return true;
		}
		_1 = IntersectionTypes.Segment;
		return true;
	}

	public static bool TestSegment3Plane3(ref Segment3 _1, ref Plane3 _1)
	{
		IntersectionTypes _2;
		return TestSegment3Plane3(ref _1, ref _1, out _2);
	}

	public static bool FindSegment3Plane3(ref Segment3 _1, ref Plane3 _1, out Segment3Plane3Intr _1)
	{
		double num = _1.Direction.Dot(_1.Normal);
		double num2 = _1.SignedDistanceTo(ref _1.Center);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num3 = (0.0 - num2) / num;
			if (System.Math.Abs(num3) <= _1.Extent + _intervalThreshold)
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point = _1.Center + num3 * _1.Direction;
				_1.SegmentParameter = (num3 + _1.Extent) / (_1.Extent * 2.0);
				return true;
			}
			_1.IntersectionType = IntersectionTypes.Empty;
			_1.Point = Vector3D.zero;
			_1.SegmentParameter = 0.0;
			return false;
		}
		if (System.Math.Abs(num2) <= _distanceThreshold)
		{
			_1.IntersectionType = IntersectionTypes.Segment;
			_1.Point = Vector3D.zero;
			_1.SegmentParameter = 0.0;
			return true;
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.Point = Vector3D.zero;
		_1.SegmentParameter = 0.0;
		return false;
	}

	public static bool TestSegment3Polygon3(ref Segment3 _1, Polygon3 _1)
	{
		Segment3Polygon3Intr _2;
		return FindSegment3Polygon3(ref _1, _1, out _2);
	}

	public static bool FindSegment3Polygon3(ref Segment3 _1, Polygon3 _1, out Segment3Polygon3Intr _1)
	{
		Plane3 plane = _1.Plane;
		double num = _1.Direction.Dot(plane.Normal);
		double num2 = plane.SignedDistanceTo(ref _1.Center);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num3 = (0.0 - num2) / num;
			if (!(System.Math.Abs(num3) <= _1.Extent + _intervalThreshold))
			{
				_1.IntersectionType = IntersectionTypes.Empty;
				_1.Point = Vector3D.zero;
				return false;
			}
			Vector3D vector3D = _1.Center + num3 * _1.Direction;
			ProjectionPlanes projectionPlane = plane.Normal.GetProjectionPlane();
			Polygon2 polygon = Polygon2.CreateProjected(_1, projectionPlane);
			Vector2D vector2D = vector3D.ToVector2(projectionPlane);
			if (polygon.ContainsSimple(vector2D))
			{
				_1.IntersectionType = IntersectionTypes.Point;
				_1.Point = vector3D;
				return true;
			}
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.Point = Vector3D.zero;
		return false;
	}

	public static bool TestSegment3Rectangle3(ref Segment3 _1, ref Rectangle3 _1)
	{
		Segment3Rectangle3Intr _2;
		return FindSegment3Rectangle3(ref _1, ref _1, out _2);
	}

	public static bool FindSegment3Rectangle3(ref Segment3 _1, ref Rectangle3 _1, out Segment3Rectangle3Intr _1)
	{
		double num = _1.Direction.Dot(_1.Normal);
		if (System.Math.Abs(num) > _dotThreshold)
		{
			double num2 = (0.0 - _1.Normal.Dot(_1.Center - _1.Center)) / num;
			if (System.Math.Abs(num2) <= _1.Extent + _intervalThreshold)
			{
				Vector3D _2 = _1.Center + num2 * _1.Direction;
				if (Point3InsideRectangle3(ref _2, ref _1))
				{
					_1.IntersectionType = IntersectionTypes.Point;
					_1.Point = _2;
					return true;
				}
			}
		}
		_1.IntersectionType = IntersectionTypes.Empty;
		_1.Point = Vector3D.zero;
		return false;
	}

	public static bool TestSegment3Sphere3(ref Segment3 _1, ref Sphere3 _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = vector3D.Dot(vector3D) - _1.Radius * _1.Radius;
		double num2 = _1.Direction.Dot(vector3D);
		if (num2 * num2 - num < 0.0)
		{
			return false;
		}
		double num3 = _1.Extent * _1.Extent + num;
		double num4 = 2.0 * num2 * _1.Extent;
		double num5 = num3 - num4;
		double num6 = num3 + num4;
		if (num5 * num6 <= 0.0)
		{
			return true;
		}
		if (num5 > 0.0)
		{
			return System.Math.Abs(num2) < _1.Extent;
		}
		return false;
	}

	public static bool FindSegment3Sphere3(ref Segment3 _1, ref Sphere3 _1, out Segment3Sphere3Intr _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = vector3D.Dot(vector3D) - _1.Radius * _1.Radius;
		double num2 = _1.Direction.Dot(vector3D);
		double num3 = num2 * num2 - num;
		if (num3 < 0.0)
		{
			_1 = default;
			return false;
		}
		double num4 = _1.Extent * _1.Extent + num;
		double num5 = 2.0 * num2 * _1.Extent;
		double num6 = num4 - num5;
		double num7 = num4 + num5;
		if (num6 * num7 <= 0.0)
		{
			double num8 = System.Math.Sqrt(num3);
			_1.SegmentParameter0 = ((num6 > 0.0) ? (0.0 - num2 - num8) : (0.0 - num2 + num8));
			_1.SegmentParameter1 = 0.0;
			_1.Point0 = _1.Center + _1.SegmentParameter0 * _1.Direction;
			_1.Point1 = Vector3D.zero;
			_1.SegmentParameter0 = (_1.SegmentParameter0 + _1.Extent) / (2.0 * _1.Extent);
			_1.Quantity = 1;
			_1.IntersectionType = IntersectionTypes.Point;
			return true;
		}
		if (num6 > 0.0 && System.Math.Abs(num2) < _1.Extent)
		{
			if (num3 >= 1E-05)
			{
				double num8 = System.Math.Sqrt(num3);
				_1.SegmentParameter0 = 0.0 - num2 - num8;
				_1.SegmentParameter1 = 0.0 - num2 + num8;
				_1.Point0 = _1.Center + _1.SegmentParameter0 * _1.Direction;
				_1.Point1 = _1.Center + _1.SegmentParameter1 * _1.Direction;
				_1.SegmentParameter0 = (_1.SegmentParameter0 + _1.Extent) / (2.0 * _1.Extent);
				_1.SegmentParameter1 = (_1.SegmentParameter1 + _1.Extent) / (2.0 * _1.Extent);
				_1.Quantity = 2;
				_1.IntersectionType = IntersectionTypes.Segment;
			}
			else
			{
				_1.SegmentParameter0 = 0.0 - num2;
				_1.SegmentParameter1 = 0.0;
				_1.Point0 = _1.Center + _1.SegmentParameter0 * _1.Direction;
				_1.Point1 = Vector3D.zero;
				_1.SegmentParameter0 = (_1.SegmentParameter0 + _1.Extent) / (2.0 * _1.Extent);
				_1.Quantity = 1;
				_1.IntersectionType = IntersectionTypes.Point;
			}
		}
		else
		{
			_1 = default;
		}
		return _1.Quantity > 0;
	}

	public static bool TestSegment3Triangle3(ref Segment3 _1, ref Triangle3 _1, out IntersectionTypes _1)
	{
		Vector3D vector3D = _1.Center - _1.V0;
		Vector3D vector3D2 = _1.V1 - _1.V0;
		Vector3D vector3D3 = _1.V2 - _1.V0;
		Vector3D vector3D4 = vector3D2.Cross(vector3D3);
		double num = _1.Direction.Dot(vector3D4);
		double num2;
		if (num > _dotThreshold)
		{
			num2 = 1.0;
		}
		else
		{
			if (!(num < 0.0 - _dotThreshold))
			{
				_1 = IntersectionTypes.Empty;
				return false;
			}
			num2 = -1.0;
			num = 0.0 - num;
		}
		double num3 = num2 * _1.Direction.Dot(vector3D.Cross(vector3D3));
		if (num3 >= -1E-05)
		{
			double num4 = num2 * _1.Direction.Dot(vector3D2.Cross(vector3D));
			if (num4 >= -1E-05 && num3 + num4 <= num + 1E-05)
			{
				double num5 = (0.0 - num2) * vector3D.Dot(vector3D4);
				double num6 = _1.Extent * num;
				if (0.0 - num6 - 1E-05 <= num5 && num5 <= num6 + 1E-05)
				{
					_1 = IntersectionTypes.Point;
					return true;
				}
			}
		}
		_1 = IntersectionTypes.Empty;
		return false;
	}

	public static bool TestSegment3Triangle3(ref Segment3 _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, out IntersectionTypes _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		return TestSegment3Triangle3(ref _1, ref _2, out _1);
	}

	public static bool TestSegment3Triangle3(ref Segment3 _1, Vector3D _1, Vector3D _1, Vector3D _1, out IntersectionTypes _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		return TestSegment3Triangle3(ref _1, ref _2, out _1);
	}

	public static bool TestSegment3Triangle3(ref Segment3 _1, ref Triangle3 _1)
	{
		IntersectionTypes _2;
		return TestSegment3Triangle3(ref _1, ref _1, out _2);
	}

	public static bool TestSegment3Triangle3(ref Segment3 _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		IntersectionTypes _3;
		return TestSegment3Triangle3(ref _1, ref _2, out _3);
	}

	public static bool TestSegment3Triangle3(ref Segment3 _1, Vector3D _1, Vector3D _1, Vector3D _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		IntersectionTypes _3;
		return TestSegment3Triangle3(ref _1, ref _2, out _3);
	}

	public static bool FindSegment3Triangle3(ref Segment3 _1, ref Triangle3 _1, out Segment3Triangle3Intr _1)
	{
		Vector3D vector3D = _1.Center - _1.V0;
		Vector3D vector3D2 = _1.V1 - _1.V0;
		Vector3D vector3D3 = _1.V2 - _1.V0;
		Vector3D vector3D4 = vector3D2.Cross(vector3D3);
		double num = _1.Direction.Dot(vector3D4);
		double num2;
		if (num > _dotThreshold)
		{
			num2 = 1.0;
		}
		else
		{
			if (!(num < 0.0 - _dotThreshold))
			{
				_1 = default;
				return false;
			}
			num2 = -1.0;
			num = 0.0 - num;
		}
		double num3 = num2 * _1.Direction.Dot(vector3D.Cross(vector3D3));
		if (num3 >= -1E-05)
		{
			double num4 = num2 * _1.Direction.Dot(vector3D2.Cross(vector3D));
			if (num4 >= -1E-05 && num3 + num4 <= num + 1E-05)
			{
				double num5 = (0.0 - num2) * vector3D.Dot(vector3D4);
				double num6 = _1.Extent * num;
				if (0.0 - num6 - 1E-05 <= num5 && num5 <= num6 + 1E-05)
				{
					double num7 = 1.0 / num;
					_1.IntersectionType = IntersectionTypes.Point;
					_1.SegmentParameter = num5 * num7;
					_1.Point = _1.Center + _1.SegmentParameter * _1.Direction;
					_1.SegmentParameter = (_1.SegmentParameter + _1.Extent) / (2.0 * _1.Extent);
					_1.TriBary1 = num3 * num7;
					_1.TriBary2 = num4 * num7;
					_1.TriBary0 = 1.0 - _1.TriBary1 - _1.TriBary2;
					return true;
				}
			}
		}
		_1 = default;
		return false;
	}

	public static bool FindSegment3Triangle3(ref Segment3 _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, out Segment3Triangle3Intr _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		return FindSegment3Triangle3(ref _1, ref _2, out _1);
	}

	public static bool FindSegment3Triangle3(ref Segment3 _1, Vector3D _1, Vector3D _1, Vector3D _1, out Segment3Triangle3Intr _1)
	{
		Triangle3 _2 = new Triangle3
		{
			V0 = _1,
			V1 = _1,
			V2 = _1
		};
		return FindSegment3Triangle3(ref _1, ref _2, out _1);
	}

	public static bool TestSphere3Capsule3(ref Sphere3 _1, ref Capsule3 _1)
	{
		double num = _1.Radius + _1.Radius;
		return Distance.SqrPoint3Segment3(ref _1.Center, ref _1.Segment) <= num * num;
	}

	public static bool TestSphere3Capsule3(ref Sphere3 _1, ref Capsule3 _1, out ContactInfo _1)
	{
		double num = _1.Radius + _1.Radius;
		double num2 = Distance.SqrPoint3Segment3(ref _1.Center, ref _1.Segment, out var _2);
		if (num2 <= num * num)
		{
			if (num2 > 1E-05)
			{
				double num3 = System.Math.Sqrt(num2);
				_1.Normal = (_1.Center - _2) / num3;
				_1.Point = _2 + _1.Normal * _1.Radius;
				_1.Depth = _1.Radius + _1.Radius - num3;
			}
			else
			{
				_1.Normal = new Vector3D(1.0, 0.0, 0.0);
				_1.Point = _1.Center;
				_1.Depth = _1.Radius + _1.Radius;
			}
			return true;
		}
		_1.Point = (_1.Normal = Vector3D.zero);
		_1.Depth = 0.0;
		return false;
	}

	public static bool TestCapsule3Sphere3(ref Capsule3 _1, ref Sphere3 _1, out ContactInfo _1)
	{
		double num = _1.Radius + _1.Radius;
		double num2 = Distance.SqrPoint3Segment3(ref _1.Center, ref _1.Segment, out var _2);
		if (num2 <= num * num)
		{
			if (num2 > 1E-05)
			{
				double num3 = System.Math.Sqrt(num2);
				_1.Normal = (_2 - _1.Center) / num3;
				_1.Point = _1.Center + _1.Normal * _1.Radius;
				_1.Depth = _1.Radius + _1.Radius - num3;
			}
			else
			{
				_1.Normal = new Vector3D(1.0, 0.0, 0.0);
				_1.Point = _1.Center;
				_1.Depth = _1.Radius + _1.Radius;
			}
			return true;
		}
		_1.Point = (_1.Normal = Vector3D.zero);
		_1.Depth = 0.0;
		return false;
	}

	public static bool TestSphere3Sphere3(ref Sphere3 _1, ref Sphere3 _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = _1.Radius + _1.Radius;
		return vector3D.sqrMagnitude <= num * num;
	}

	public static bool TestSphere3Sphere3(ref Sphere3 _1, ref Sphere3 _1, out ContactInfo _1)
	{
		Vector3D vector3D = _1.Center - _1.Center;
		double num = _1.Radius + _1.Radius;
		double sqrMagnitude = vector3D.sqrMagnitude;
		if (sqrMagnitude <= num * num)
		{
			if (sqrMagnitude > 1E-05)
			{
				double num2 = System.Math.Sqrt(sqrMagnitude);
				_1.Normal = vector3D / num2;
				_1.Point = _1.Center + _1.Normal * _1.Radius;
				_1.Depth = _1.Radius + _1.Radius - num2;
			}
			else
			{
				_1.Normal = new Vector3D(1.0, 0.0, 0.0);
				_1.Point = _1.Center;
				_1.Depth = _1.Radius + _1.Radius;
			}
			return true;
		}
		_1.Point = (_1.Normal = Vector3D.zero);
		_1.Depth = 0.0;
		return false;
	}

	public static bool FindSphere3Sphere3(ref Sphere3 _1, ref Sphere3 _1, out Sphere3Sphere3Intr _1)
	{
		Vector3D _2 = _1.Center - _1.Center;
		double sqrMagnitude = _2.sqrMagnitude;
		double radius = _1.Radius;
		double radius2 = _1.Radius;
		double num = radius - radius2;
		if (_2.sqrMagnitude < 1.0000000000000002E-10 && System.Math.Abs(num) < 1E-05)
		{
			_1.IntersectionType = Sphere3Sphere3IntrTypes.Same;
			_1.ContactPoint = Vector3Dex.Zero;
			_1.Circle = default;
			return true;
		}
		double num2 = radius + radius2;
		double num3 = num2 * num2;
		if (sqrMagnitude > num3)
		{
			_1 = default;
			return false;
		}
		if (sqrMagnitude == num3)
		{
			_2.Normalize();
			_1.ContactPoint = _1.Center + radius * _2;
			_1.Circle = default;
			_1.IntersectionType = Sphere3Sphere3IntrTypes.Point;
			return true;
		}
		double num4 = num * num;
		if (sqrMagnitude < num4)
		{
			_2.Normalize();
			_1.ContactPoint = 0.5 * (_1.Center + _1.Center);
			_1.Circle = default;
			_1.IntersectionType = ((num <= 0.0) ? Sphere3Sphere3IntrTypes.Sphere0 : Sphere3Sphere3IntrTypes.Sphere1);
			return true;
		}
		if (sqrMagnitude == num4)
		{
			_2.Normalize();
			if (num <= 0.0)
			{
				_1.IntersectionType = Sphere3Sphere3IntrTypes.Sphere0Point;
				_1.ContactPoint = _1.Center + radius2 * _2;
			}
			else
			{
				_1.IntersectionType = Sphere3Sphere3IntrTypes.Sphere1Point;
				_1.ContactPoint = _1.Center + radius * _2;
			}
			_1.Circle = default;
			return true;
		}
		double num5 = 0.5 * (1.0 + num * num2 / sqrMagnitude);
		Vector3D _3 = _1.Center + num5 * _2;
		double num6 = System.Math.Sqrt(System.Math.Abs(radius * radius - num5 * num5 * sqrMagnitude));
		_2.Normalize();
		_1.Circle = new Circle3(ref _3, ref _2, num6);
		_1.IntersectionType = Sphere3Sphere3IntrTypes.Circle;
		_1.ContactPoint = Vector3Dex.Zero;
		return true;
	}

	private static void ProjectOntoAxis(ref Triangle3 _1, ref Vector3D _1, out double _1, out double _1)
	{
		double num = _1.Dot(_1.V0);
		double num2 = _1.Dot(_1.V1);
		double num3 = _1.Dot(_1.V2);
		_1 = num;
		_1 = _1;
		if (num2 < _1)
		{
			_1 = num2;
		}
		else if (num2 > _1)
		{
			_1 = num2;
		}
		if (num3 < _1)
		{
			_1 = num3;
		}
		else if (num3 > _1)
		{
			_1 = num3;
		}
	}

	private static void TrianglePlaneRelations(ref Triangle3 _1, ref Plane3 _1, out double _1, out double _1, out double _1, out int _1, out int _1, out int _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		_1 = _1.SignedDistanceTo(ref _1.V0);
		if (_1 > 1E-05)
		{
			_1 = 1;
			_1++;
		}
		else if (_1 < -1E-05)
		{
			_1 = -1;
			_1++;
		}
		else
		{
			_1 = 0.0;
			_1 = 0;
			_1++;
		}
		_1 = _1.SignedDistanceTo(ref _1.V1);
		if (_1 > 1E-05)
		{
			_1 = 1;
			_1++;
		}
		else if (_1 < -1E-05)
		{
			_1 = -1;
			_1++;
		}
		else
		{
			_1 = 0.0;
			_1 = 0;
			_1++;
		}
		_1 = _1.SignedDistanceTo(ref _1.V2);
		if (_1 > 1E-05)
		{
			_1 = 1;
			_1++;
		}
		else if (_1 < -1E-05)
		{
			_1 = -1;
			_1++;
		}
		else
		{
			_1 = 0.0;
			_1 = 0;
			_1++;
		}
	}

	private static bool TrianglePlaneRelationsQuick(ref Triangle3 _1, ref Plane3 _1)
	{
		double num = _1.SignedDistanceTo(ref _1.V0);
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
		num = _1.SignedDistanceTo(ref _1.V1);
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
		num = _1.SignedDistanceTo(ref _1.V2);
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

	private static bool IntersectsSegment(ref Plane3 _1, ref Triangle3 _1, ref Vector3D _1, ref Vector3D _1, bool _1, out Triangle3Triangle3Intr _1)
	{
		int num = 0;
		double num2 = System.Math.Abs(_1.Normal.x);
		double num3 = System.Math.Abs(_1.Normal.y);
		if (num3 > num2)
		{
			num = 1;
			num2 = num3;
		}
		num3 = System.Math.Abs(_1.Normal.z);
		if (num3 > num2)
		{
			num = 2;
		}
		Triangle2 _2 = default;
		Vector2D _3 = default;
		Vector2D _4 = default;
		switch (num)
		{
		case 0:
			_2.V0.x = _1.V0.y;
			_2.V0.y = _1.V0.z;
			_2.V1.x = _1.V1.y;
			_2.V1.y = _1.V1.z;
			_2.V2.x = _1.V2.y;
			_2.V2.y = _1.V2.z;
			_3.x = _1.y;
			_3.y = _1.z;
			_4.x = _1.y;
			_4.y = _1.z;
			break;
		case 1:
			_2.V0.x = _1.V0.x;
			_2.V0.y = _1.V0.z;
			_2.V1.x = _1.V1.x;
			_2.V1.y = _1.V1.z;
			_2.V2.x = _1.V2.x;
			_2.V2.y = _1.V2.z;
			_3.x = _1.x;
			_3.y = _1.z;
			_4.x = _1.x;
			_4.y = _1.z;
			break;
		default:
			_2.V0.x = _1.V0.x;
			_2.V0.y = _1.V0.y;
			_2.V1.x = _1.V1.x;
			_2.V1.y = _1.V1.y;
			_2.V2.x = _1.V2.x;
			_2.V2.y = _1.V2.y;
			_3.x = _1.x;
			_3.y = _1.y;
			_4.x = _1.x;
			_4.y = _1.y;
			break;
		}
		Segment2 _5 = new Segment2(ref _3, ref _4);
		if (!FindSegment2Triangle2(ref _5, ref _2, out var _6))
		{
			_1 = default;
			return false;
		}
		Vector2D point;
		Vector2D vector2D;
		if (_6.IntersectionType == IntersectionTypes.Segment)
		{
			_1.IntersectionType = IntersectionTypes.Segment;
			_1.Touching = _1;
			_1.Quantity = 2;
			point = _6.Point0;
			vector2D = _6.Point1;
		}
		else
		{
			_1.IntersectionType = IntersectionTypes.Point;
			_1.Touching = true;
			_1.Quantity = 1;
			point = _6.Point0;
			vector2D = Vector2D.zero;
		}
		switch (num)
		{
		case 0:
		{
			double num6 = 1.0 / _1.Normal.x;
			_1.Point0 = new Vector3D(num6 * (_1.Constant - _1.Normal.y * point.x - _1.Normal.z * point.y), point.x, point.y);
			_1.Point1 = ((_1.Quantity == 2) ? new Vector3D(num6 * (_1.Constant - _1.Normal.y * vector2D.x - _1.Normal.z * vector2D.y), vector2D.x, vector2D.y) : Vector3D.zero);
			break;
		}
		case 1:
		{
			double num5 = 1.0 / _1.Normal.y;
			_1.Point0 = new Vector3D(point.x, num5 * (_1.Constant - _1.Normal.x * point.x - _1.Normal.z * point.y), point.y);
			_1.Point1 = ((_1.Quantity == 2) ? new Vector3D(vector2D.x, num5 * (_1.Constant - _1.Normal.x * vector2D.x - _1.Normal.z * vector2D.y), vector2D.y) : Vector3D.zero);
			break;
		}
		default:
		{
			double num4 = 1.0 / _1.Normal.z;
			_1.Point0 = new Vector3D(point.x, point.y, num4 * (_1.Constant - _1.Normal.x * point.x - _1.Normal.y * point.y));
			_1.Point1 = ((_1.Quantity == 2) ? new Vector3D(vector2D.x, vector2D.y, num4 * (_1.Constant - _1.Normal.x * vector2D.x - _1.Normal.y * vector2D.y)) : Vector3D.zero);
			break;
		}
		}
		_1.CoplanarIntersectionType = IntersectionTypes.Empty;
		_1.Point2 = Vector3D.zero;
		_1.Point3 = Vector3D.zero;
		_1.Point4 = Vector3D.zero;
		_1.Point5 = Vector3D.zero;
		return true;
	}

	private static int QueryToLine(ref Vector2D _1, ref Vector2D _1, ref Vector2D _1)
	{
		double num = _1.x - _1.x;
		double num2 = _1.y - _1.y;
		double num3 = _1.x - _1.x;
		double num4 = _1.y - _1.y;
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

	private static int QueryToTriangle(ref Vector2D _1, ref Vector2D _1, ref Vector2D _1, ref Vector2D _1)
	{
		int num = QueryToLine(ref _1, ref _1, ref _1);
		if (num > 0)
		{
			return 1;
		}
		int num2 = QueryToLine(ref _1, ref _1, ref _1);
		if (num2 < 0)
		{
			return 1;
		}
		int num3 = QueryToLine(ref _1, ref _1, ref _1);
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

	private static bool ContainsPoint(ref Triangle3 _1, ref Plane3 _1, ref Vector3D _1, out Triangle3Triangle3Intr _1)
	{
		Vector3Dex.CreateOrthonormalBasis(out var _2, out var _3, ref _1.Normal);
		Vector3D vector3D = _1 - _1.V0;
		Vector3D vector3D2 = _1.V1 - _1.V0;
		Vector3D vector3D3 = _1.V2 - _1.V0;
		Vector2D _4 = new Vector2D(_2.Dot(vector3D), _3.Dot(vector3D));
		Vector2D _5 = Vector2D.zero;
		Vector2D _6 = new Vector2D(_2.Dot(vector3D2), _3.Dot(vector3D2));
		Vector2D _7 = new Vector2D(_2.Dot(vector3D3), _3.Dot(vector3D3));
		if (QueryToTriangle(ref _4, ref _5, ref _6, ref _7) <= 0)
		{
			_1.IntersectionType = IntersectionTypes.Point;
			_1.CoplanarIntersectionType = IntersectionTypes.Empty;
			_1.Touching = true;
			_1.Quantity = 1;
			_1.Point0 = _1;
			_1.Point1 = Vector3D.zero;
			_1.Point2 = Vector3D.zero;
			_1.Point3 = Vector3D.zero;
			_1.Point4 = Vector3D.zero;
			_1.Point5 = Vector3D.zero;
			return true;
		}
		_1 = default;
		return false;
	}

	private static bool GetCoplanarIntersection(ref Plane3 _1, ref Triangle3 _1, ref Triangle3 _1, out Triangle3Triangle3Intr _1)
	{
		int num = 0;
		double num2 = System.Math.Abs(_1.Normal.x);
		double num3 = System.Math.Abs(_1.Normal.y);
		if (num3 > num2)
		{
			num = 1;
			num2 = num3;
		}
		num3 = System.Math.Abs(_1.Normal.z);
		if (num3 > num2)
		{
			num = 2;
		}
		Triangle2 _2 = default;
		Triangle2 _3 = default;
		switch (num)
		{
		case 0:
			_2.V0.x = _1.V0.y;
			_2.V0.y = _1.V0.z;
			_3.V0.x = _1.V0.y;
			_3.V0.y = _1.V0.z;
			_2.V1.x = _1.V1.y;
			_2.V1.y = _1.V1.z;
			_3.V1.x = _1.V1.y;
			_3.V1.y = _1.V1.z;
			_2.V2.x = _1.V2.y;
			_2.V2.y = _1.V2.z;
			_3.V2.x = _1.V2.y;
			_3.V2.y = _1.V2.z;
			break;
		case 1:
			_2.V0.x = _1.V0.x;
			_2.V0.y = _1.V0.z;
			_3.V0.x = _1.V0.x;
			_3.V0.y = _1.V0.z;
			_2.V1.x = _1.V1.x;
			_2.V1.y = _1.V1.z;
			_3.V1.x = _1.V1.x;
			_3.V1.y = _1.V1.z;
			_2.V2.x = _1.V2.x;
			_2.V2.y = _1.V2.z;
			_3.V2.x = _1.V2.x;
			_3.V2.y = _1.V2.z;
			break;
		default:
			_2.V0.x = _1.V0.x;
			_2.V0.y = _1.V0.y;
			_3.V0.x = _1.V0.x;
			_3.V0.y = _1.V0.y;
			_2.V1.x = _1.V1.x;
			_2.V1.y = _1.V1.y;
			_3.V1.x = _1.V1.x;
			_3.V1.y = _1.V1.y;
			_2.V2.x = _1.V2.x;
			_2.V2.y = _1.V2.y;
			_3.V2.x = _1.V2.x;
			_3.V2.y = _1.V2.y;
			break;
		}
		Vector2D vector2D = _2.V1 - _2.V0;
		Vector2D vector2D2 = _2.V2 - _2.V0;
		if (vector2D.DotPerp(vector2D2) < 0.0)
		{
			Vector2D v = _2.V1;
			_2.V1 = _2.V2;
			_2.V2 = v;
		}
		Vector2D vector2D3 = _3.V1 - _3.V0;
		vector2D2 = _3.V2 - _3.V0;
		if (vector2D3.DotPerp(vector2D2) < 0.0)
		{
			Vector2D v = _3.V1;
			_3.V1 = _3.V2;
			_3.V2 = v;
		}
		bool flag = FindTriangle2Triangle2(ref _2, ref _3, out var _4);
		_1 = default;
		if (!flag)
		{
			return false;
		}
		int num4 = (_1.Quantity = _4.Quantity);
		switch (num)
		{
		case 0:
		{
			double num6 = 1.0 / _1.Normal.x;
			for (int j = 0; j < num4; j++)
			{
				_1[j] = new Vector3D(num6 * (_1.Constant - _1.Normal.y * _4[j].x - _1.Normal.z * _4[j].y), _4[j].x, _4[j].y);
			}
			break;
		}
		case 1:
		{
			double num7 = 1.0 / _1.Normal.y;
			for (int k = 0; k < num4; k++)
			{
				_1[k] = new Vector3D(_4[k].x, num7 * (_1.Constant - _1.Normal.x * _4[k].x - _1.Normal.z * _4[k].y), _4[k].y);
			}
			break;
		}
		default:
		{
			double num5 = 1.0 / _1.Normal.z;
			for (int i = 0; i < num4; i++)
			{
				_1[i] = new Vector3D(_4[i].x, _4[i].y, num5 * (_1.Constant - _1.Normal.x * _4[i].x - _1.Normal.y * _4[i].y));
			}
			break;
		}
		}
		_1.IntersectionType = IntersectionTypes.Plane;
		_1.CoplanarIntersectionType = _4.IntersectionType;
		return true;
	}

	public static bool TestTriangle3Triangle3(ref Triangle3 _1, ref Triangle3 _1, out IntersectionTypes _1)
	{
		Vector3D vector3D = _1.V1 - _1.V0;
		Vector3D vector3D2 = _1.V2 - _1.V1;
		Vector3D vector3D3 = _1.V0 - _1.V2;
		Vector3D _2 = vector3D.UnitCross(vector3D2);
		double num = _2.Dot(_1.V0);
		ProjectOntoAxis(ref _1, ref _2, out var _3, out var _4);
		if (num < _3 || num > _4)
		{
			_1 = IntersectionTypes.Empty;
			return false;
		}
		Vector3D vector3D4 = _1.V1 - _1.V0;
		Vector3D vector3D5 = _1.V2 - _1.V1;
		Vector3D vector3D6 = _1.V0 - _1.V2;
		Vector3D _5 = vector3D4.UnitCross(vector3D5);
		_1 = IntersectionTypes.Empty;
		Vector3D vector3D7 = _2.UnitCross(_5);
		double _6;
		double _7;
		if (vector3D7.Dot(vector3D7) >= 1E-05)
		{
			double num2 = _5.Dot(_1.V0);
			ProjectOntoAxis(ref _1, ref _5, out _6, out _7);
			if (num2 < _6 || num2 > _7)
			{
				return false;
			}
			Vector3D _8 = vector3D.UnitCross(vector3D4);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = vector3D.UnitCross(vector3D5);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = vector3D.UnitCross(vector3D6);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = vector3D2.UnitCross(vector3D4);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = vector3D2.UnitCross(vector3D5);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = vector3D2.UnitCross(vector3D6);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = vector3D3.UnitCross(vector3D4);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = vector3D3.UnitCross(vector3D5);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = vector3D3.UnitCross(vector3D6);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_1 = IntersectionTypes.Other;
		}
		else
		{
			Vector3D _8 = _2.UnitCross(vector3D);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = _2.UnitCross(vector3D2);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = _2.UnitCross(vector3D3);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = _5.UnitCross(vector3D4);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = _5.UnitCross(vector3D5);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_8 = _5.UnitCross(vector3D6);
			ProjectOntoAxis(ref _1, ref _8, out _6, out _7);
			ProjectOntoAxis(ref _1, ref _8, out _3, out _4);
			if (_7 < _3 || _4 < _6)
			{
				return false;
			}
			_1 = IntersectionTypes.Plane;
		}
		return true;
	}

	public static bool TestTriangle3Triangle3(ref Triangle3 _1, ref Triangle3 _1)
	{
		IntersectionTypes _2;
		return TestTriangle3Triangle3(ref _1, ref _1, out _2);
	}

	public static bool FindTriangle3Triangle3(ref Triangle3 _1, ref Triangle3 _1, out Triangle3Triangle3Intr _1, bool _1 = false)
	{
		Plane3 _2 = new Plane3(ref _1.V0, ref _1.V1, ref _1.V2);
		TrianglePlaneRelations(ref _1, ref _2, out var _3, out var _4, out var _5, out var _6, out var _7, out var _8, out var _9, out var _10, out var _11);
		if (_9 == 3 || _10 == 3)
		{
			_1 = default;
			return false;
		}
		if (_11 == 3)
		{
			if (_1)
			{
				return GetCoplanarIntersection(ref _2, ref _1, ref _1, out _1);
			}
			_1 = default;
			return false;
		}
		if (_9 == 0 || _10 == 0)
		{
			if (_11 == 2)
			{
				if (_6 != 0)
				{
					return IntersectsSegment(ref _2, ref _1, ref _1.V2, ref _1.V1, _1: true, out _1);
				}
				if (_7 != 0)
				{
					return IntersectsSegment(ref _2, ref _1, ref _1.V0, ref _1.V2, _1: true, out _1);
				}
				if (_8 != 0)
				{
					return IntersectsSegment(ref _2, ref _1, ref _1.V1, ref _1.V0, _1: true, out _1);
				}
			}
			else
			{
				if (_6 == 0)
				{
					return ContainsPoint(ref _1, ref _2, ref _1.V0, out _1);
				}
				if (_7 == 0)
				{
					return ContainsPoint(ref _1, ref _2, ref _1.V1, out _1);
				}
				if (_8 == 0)
				{
					return ContainsPoint(ref _1, ref _2, ref _1.V2, out _1);
				}
			}
		}
		Plane3 _12 = new Plane3(ref _1.V0, ref _1.V1, ref _1.V2);
		if (TrianglePlaneRelationsQuick(ref _1, ref _12))
		{
			_1 = default;
			return false;
		}
		if (_11 == 0)
		{
			int num = ((_9 == 1) ? 1 : (-1));
			if (_6 == num)
			{
				double num2 = _3 / (_3 - _5);
				Vector3D _13 = _1.V0 + num2 * (_1.V2 - _1.V0);
				num2 = _3 / (_3 - _4);
				Vector3D _14 = _1.V0 + num2 * (_1.V1 - _1.V0);
				return IntersectsSegment(ref _2, ref _1, ref _13, ref _14, _1: false, out _1);
			}
			if (_7 == num)
			{
				double num2 = _4 / (_4 - _3);
				Vector3D _13 = _1.V1 + num2 * (_1.V0 - _1.V1);
				num2 = _4 / (_4 - _5);
				Vector3D _14 = _1.V1 + num2 * (_1.V2 - _1.V1);
				return IntersectsSegment(ref _2, ref _1, ref _13, ref _14, _1: false, out _1);
			}
			if (_8 == num)
			{
				double num2 = _5 / (_5 - _4);
				Vector3D _13 = _1.V2 + num2 * (_1.V1 - _1.V2);
				num2 = _5 / (_5 - _3);
				Vector3D _14 = _1.V2 + num2 * (_1.V0 - _1.V2);
				return IntersectsSegment(ref _2, ref _1, ref _13, ref _14, _1: false, out _1);
			}
		}
		else
		{
			if (_6 == 0)
			{
				double num2 = _5 / (_5 - _4);
				Vector3D _13 = _1.V2 + num2 * (_1.V1 - _1.V2);
				return IntersectsSegment(ref _2, ref _1, ref _1.V0, ref _13, _1: false, out _1);
			}
			if (_7 == 0)
			{
				double num2 = _3 / (_3 - _5);
				Vector3D _13 = _1.V0 + num2 * (_1.V2 - _1.V0);
				return IntersectsSegment(ref _2, ref _1, ref _1.V1, ref _13, _1: false, out _1);
			}
			if (_8 == 0)
			{
				double num2 = _4 / (_4 - _3);
				Vector3D _13 = _1.V1 + num2 * (_1.V0 - _1.V1);
				return IntersectsSegment(ref _2, ref _1, ref _1.V2, ref _13, _1: false, out _1);
			}
		}
		_1 = default;
		return false;
	}

	static Intersection()
	{
		_intervalThreshold = (_dotThreshold = (_distanceThreshold = 1E-05));
	}

	public static int FindSegment1Segment1(double _1, double _1, double _1, double _1, out double _1, out double _1)
	{
		_1 = (_1 = 0.0);
		double distanceThreshold = _distanceThreshold;
		if (_1 < _1 - distanceThreshold || _1 > _1 + distanceThreshold)
		{
			return 0;
		}
		if (_1 > _1 + distanceThreshold)
		{
			if (_1 < _1 - distanceThreshold)
			{
				if (_1 < _1)
				{
					_1 = _1;
				}
				else
				{
					_1 = _1;
				}
				if (_1 > _1)
				{
					_1 = _1;
				}
				else
				{
					_1 = _1;
				}
				if (_1 - _1 <= distanceThreshold)
				{
					return 1;
				}
				return 2;
			}
			_1 = _1;
			return 1;
		}
		_1 = _1;
		return 1;
	}
}
