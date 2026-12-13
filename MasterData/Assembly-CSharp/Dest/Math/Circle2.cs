using System;
using System.Collections.Generic;

namespace Dest.Math;

public struct Circle2
{
	public Vector2D Center;

	public double Radius;

	public Circle2(ref Vector2D _1, double _1)
	{
		Center = _1;
		Radius = _1;
	}

	public Circle2(Vector2D _1, double _1)
	{
		Center = _1;
		Radius = _1;
	}

	public static Circle2 CreateFromPointsAAB(IEnumerable<Vector2D> _1)
	{
		IEnumerator<Vector2D> enumerator = _1.GetEnumerator();
		enumerator.Reset();
		if (!enumerator.MoveNext())
		{
			return default;
		}
		AAB2.CreateFromPoints(_1).CalcCenterExtents(out var _2, out var _3);
		Circle2 result = default;
		result.Center = _2;
		result.Radius = _3.magnitude;
		return result;
	}

	public static Circle2 CreateFromPointsAAB(IList<Vector2D> _1)
	{
		if (_1.Count == 0)
		{
			return default;
		}
		AAB2.CreateFromPoints(_1).CalcCenterExtents(out var _2, out var _3);
		Circle2 result = default;
		result.Center = _2;
		result.Radius = _3.magnitude;
		return result;
	}

	public static Circle2 CreateFromPointsAverage(IEnumerable<Vector2D> _1)
	{
		IEnumerator<Vector2D> enumerator = _1.GetEnumerator();
		enumerator.Reset();
		if (!enumerator.MoveNext())
		{
			return default;
		}
		Vector2D current = enumerator.Current;
		int num = 1;
		while (enumerator.MoveNext())
		{
			current += enumerator.Current;
			num++;
		}
		current /= (double)num;
		double num2 = 0.0;
		foreach (Vector2D item in _1)
		{
			double sqrMagnitude = (item - current).sqrMagnitude;
			if (sqrMagnitude > num2)
			{
				num2 = sqrMagnitude;
			}
		}
		Circle2 result = default;
		result.Center = current;
		result.Radius = System.Math.Sqrt(num2);
		return result;
	}

	public static Circle2 CreateFromPointsAverage(IList<Vector2D> _1)
	{
		int count = _1.Count;
		if (count == 0)
		{
			return default;
		}
		Vector2D vector2D = _1.get_Item(0);
		for (int i = 1; i < count; i++)
		{
			vector2D += _1.get_Item(i);
		}
		vector2D /= (double)count;
		double num = 0.0;
		for (int j = 0; j < count; j++)
		{
			double sqrMagnitude = (_1.get_Item(j) - vector2D).sqrMagnitude;
			if (sqrMagnitude > num)
			{
				num = sqrMagnitude;
			}
		}
		Circle2 result = default;
		result.Center = vector2D;
		result.Radius = System.Math.Sqrt(num);
		return result;
	}

	public static bool CreateCircumscribed(Vector2D _1, Vector2D _1, Vector2D _1, out Circle2 _1)
	{
		Vector2D vector2D = _1 - _1;
		Vector2D vector2D2 = _1 - _1;
		double[,] array = new double[2, 2]
		{
			{ vector2D.x, vector2D.y },
			{ vector2D2.x, vector2D2.y }
		};
		double[] array2 = new double[2]
		{
			0.5 * vector2D.sqrMagnitude,
			0.5 * vector2D2.sqrMagnitude
		};
		if (LinearSystem.Solve2(array, array2, out Vector2D _2, 1E-05))
		{
			_1.Center = _1 + _2;
			_1.Radius = _2.magnitude;
			return true;
		}
		_1 = default;
		return false;
	}

	public static bool CreateInscribed(Vector2D _1, Vector2D _1, Vector2D _1, out Circle2 _1)
	{
		Vector2D vector2D = _1 - _1;
		Vector2D vector2D2 = _1 - _1;
		Vector2D vector2D3 = _1 - _1;
		double magnitude = vector2D.magnitude;
		double magnitude2 = vector2D2.magnitude;
		double magnitude3 = vector2D3.magnitude;
		double num = magnitude + magnitude2 + magnitude3;
		if (num > 1E-05)
		{
			double num2 = 1.0 / num;
			magnitude *= num2;
			magnitude2 *= num2;
			magnitude3 *= num2;
			_1.Center = magnitude3 * _1 + magnitude2 * _1 + magnitude * _1;
			_1.Radius = num2 * System.Math.Abs(vector2D.DotPerp(vector2D2));
			if (_1.Radius > 1E-05)
			{
				return true;
			}
		}
		_1 = default;
		return false;
	}

	public double CalcPerimeter()
	{
		return System.Math.PI * 2.0 * Radius;
	}

	public double CalcArea()
	{
		return System.Math.PI * Radius * Radius;
	}

	public Vector2D Eval(double _1)
	{
		return new Vector2D(Center.x + Radius * System.Math.Cos(_1), Center.y + Radius * System.Math.Sin(_1));
	}

	public Vector2D Eval(double _1, double _1)
	{
		return new Vector2D(Center.x + _1 * System.Math.Cos(_1), Center.y + _1 * System.Math.Sin(_1));
	}

	public double DistanceTo(Vector2D _1)
	{
		return Distance.Point2Circle2(ref _1, ref this);
	}

	public Vector2D Project(Vector2D _1)
	{
		Distance.SqrPoint2Circle2(ref _1, ref this, out var _2);
		return _2;
	}

	public bool Contains(ref Vector2D _1)
	{
		return (_1 - Center).sqrMagnitude <= Radius * Radius;
	}

	public bool Contains(Vector2D _1)
	{
		return (_1 - Center).sqrMagnitude <= Radius * Radius;
	}

	public void Include(ref Circle2 _1)
	{
		Vector2D vector2D = _1.Center - Center;
		double sqrMagnitude = vector2D.sqrMagnitude;
		double num = _1.Radius - Radius;
		if (num * num >= sqrMagnitude)
		{
			if (num >= 0.0)
			{
				this = _1;
			}
			return;
		}
		double num2 = System.Math.Sqrt(sqrMagnitude);
		if (num2 > 1E-05)
		{
			double num3 = (num2 + num) / (2.0 * num2);
			Center += num3 * vector2D;
		}
		Radius = 0.5 * (num2 + Radius + _1.Radius);
	}

	public void Include(Circle2 _1)
	{
		Include(ref _1);
	}

	public override string ToString()
	{
		return $"[Center: {Center.ToStringEx()} Radius: {Radius.ToString()}]";
	}
}
