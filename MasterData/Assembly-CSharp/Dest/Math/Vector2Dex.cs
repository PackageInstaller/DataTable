using System;
using System.Collections.Generic;

namespace Dest.Math;

public static class Vector2Dex
{
	internal class Information
	{
		public int Dimension;

		public Vector2D Min;

		public Vector2D Max;

		public double MaxRange;

		public Vector2D Origin;

		public Vector2D[] Direction = new Vector2D[2];

		public int[] Extreme = new int[3];

		public bool ExtremeCCW;
	}

	public static readonly Vector2D Zero = new Vector2D(0.0, 0.0);

	public static readonly Vector2D One = new Vector2D(1.0, 1.0);

	public static readonly Vector2D UnitX = new Vector2D(1.0, 0.0);

	public static readonly Vector2D UnitY = new Vector2D(0.0, 1.0);

	public static readonly Vector2D PositiveInfinity = new Vector2D(double.PositiveInfinity, double.PositiveInfinity);

	public static readonly Vector2D NegativeInfinity = new Vector2D(double.NegativeInfinity, double.NegativeInfinity);

	internal static Information GetInformation(IList<Vector2D> _1, double _1)
	{
		if (_1 == null)
		{
			return null;
		}
		int count = _1.Count;
		if (count == 0 || _1 < 0.0)
		{
			return null;
		}
		Information information = new Information();
		information.ExtremeCCW = false;
		double x;
		double num = (x = _1.get_Item(0).x);
		double num2 = x;
		int num3 = 0;
		int num4 = 0;
		double num5 = (x = _1.get_Item(0).y);
		double num6 = x;
		int num7 = 0;
		int num8 = 0;
		for (int i = 1; i < count; i++)
		{
			x = _1.get_Item(i).x;
			if (x < num)
			{
				num = x;
				num3 = i;
			}
			else if (x > num2)
			{
				num2 = x;
				num4 = i;
			}
			x = _1.get_Item(i).y;
			if (x < num5)
			{
				num5 = x;
				num7 = i;
			}
			else if (x > num6)
			{
				num6 = x;
				num8 = i;
			}
		}
		information.Min.x = num;
		information.Min.y = num5;
		information.Max.x = num2;
		information.Max.y = num6;
		information.MaxRange = num2 - num;
		information.Extreme[0] = num3;
		information.Extreme[1] = num4;
		double num9 = num6 - num5;
		if (num9 > information.MaxRange)
		{
			information.MaxRange = num9;
			information.Extreme[0] = num7;
			information.Extreme[1] = num8;
		}
		information.Origin = _1.get_Item(information.Extreme[0]);
		if (information.MaxRange < _1)
		{
			information.Dimension = 0;
			information.Extreme[1] = information.Extreme[0];
			information.Extreme[2] = information.Extreme[0];
			information.Direction[0] = Zero;
			information.Direction[1] = Zero;
			return information;
		}
		information.Direction[0] = _1.get_Item(information.Extreme[1]) - information.Origin;
		information.Direction[0].Normalize();
		information.Direction[1] = -information.Direction[0].Perp();
		double num10 = 0.0;
		double num11 = 0.0;
		information.Extreme[2] = information.Extreme[0];
		for (int j = 0; j < count; j++)
		{
			Vector2D vector2D = _1.get_Item(j) - information.Origin;
			double value = information.Direction[1].Dot(vector2D);
			double num12 = System.Math.Sign(value);
			value = System.Math.Abs(value);
			if (value > num10)
			{
				num10 = value;
				num11 = num12;
				information.Extreme[2] = j;
			}
		}
		if (num10 < _1 * information.MaxRange)
		{
			information.Dimension = 1;
			information.Extreme[2] = information.Extreme[1];
			return information;
		}
		information.Dimension = 2;
		information.ExtremeCCW = num11 > 0.0;
		return information;
	}

	public static double Length(this Vector2D _1)
	{
		return System.Math.Sqrt(_1.x * _1.x + _1.y * _1.y);
	}

	public static double LengthSqr(this Vector2D _1)
	{
		return _1.x * _1.x + _1.y * _1.y;
	}

	public static double DotPerp(this Vector2D _1, Vector2D _1)
	{
		return _1.x * _1.y - _1.y * _1.x;
	}

	public static double DotPerp(this Vector2D _1, ref Vector2D _1)
	{
		return _1.x * _1.y - _1.y * _1.x;
	}

	public static double DotPerp(ref Vector2D _1, ref Vector2D _1)
	{
		return _1.x * _1.y - _1.y * _1.x;
	}

	public static double Dot(this Vector2D _1, Vector2D _1)
	{
		return _1.x * _1.x + _1.y * _1.y;
	}

	public static double Dot(this Vector2D _1, ref Vector2D _1)
	{
		return _1.x * _1.x + _1.y * _1.y;
	}

	public static double Dot(ref Vector2D _1, ref Vector2D _1)
	{
		return _1.x * _1.x + _1.y * _1.y;
	}

	public static Vector2D Perp(this Vector2D _1)
	{
		return new Vector2D(_1.y, 0.0 - _1.x);
	}

	public static double AngleDeg(this Vector2D _1, Vector2D _1)
	{
		Normalize(ref _1);
		Normalize(ref _1);
		double num = _1.x * _1.x + _1.y * _1.y;
		if (num > 1.0)
		{
			num = 1.0;
		}
		else if (num < -1.0)
		{
			num = -1.0;
		}
		return System.Math.Acos(num) * 57.295780181884766;
	}

	public static double AngleRad(this Vector2D _1, Vector2D _1)
	{
		Normalize(ref _1);
		Normalize(ref _1);
		double num = _1.x * _1.x + _1.y * _1.y;
		if (num > 1.0)
		{
			num = 1.0;
		}
		else if (num < -1.0)
		{
			num = -1.0;
		}
		return System.Math.Acos(num);
	}

	public static double Normalize(ref Vector2D _1, double _1 = 1E-05)
	{
		double num = System.Math.Sqrt(_1.x * _1.x + _1.y * _1.y);
		if (num >= _1)
		{
			double num2 = 1.0 / num;
			_1.x *= num2;
			_1.y *= num2;
			return num;
		}
		_1.x = 0.0;
		_1.y = 0.0;
		return 0.0;
	}

	public static double SetLength(ref Vector2D _1, double _1, double _1 = 1E-05)
	{
		double num = System.Math.Sqrt(_1.x * _1.x + _1.y * _1.y);
		if (num >= _1)
		{
			double num2 = _1 / num;
			_1.x *= num2;
			_1.y *= num2;
			return _1;
		}
		_1.x = 0.0;
		_1.y = 0.0;
		return 0.0;
	}

	public static double GrowLength(ref Vector2D _1, double _1, double _1 = 1E-05)
	{
		double num = System.Math.Sqrt(_1.x * _1.x + _1.y * _1.y);
		if (num >= _1)
		{
			double num2 = num + _1;
			double num3 = num2 / num;
			_1.x *= num3;
			_1.y *= num3;
			return num2;
		}
		_1.x = 0.0;
		_1.y = 0.0;
		return 0.0;
	}

	public static Vector2D Replicate(double _1)
	{
		return new Vector2D(_1, _1);
	}

	public static Vector3D ToVector3XY(this Vector2D _1)
	{
		return new Vector3D(_1.x, _1.y, 0.0);
	}

	public static Vector3D ToVector3XZ(this Vector2D _1)
	{
		return new Vector3D(_1.x, 0.0, _1.y);
	}

	public static Vector3D ToVector3YZ(this Vector2D _1)
	{
		return new Vector3D(0.0, _1.x, _1.y);
	}

	public static string ToStringEx(this Vector2D _1)
	{
		return $"({_1.x.ToString()}, {_1.y.ToString()})";
	}
}
