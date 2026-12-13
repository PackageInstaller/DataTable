using System;
using System.Collections.Generic;

namespace Dest.Math;

public static class Vector3Dex
{
	internal class Information
	{
		public int Dimension;

		public Vector3D Min;

		public Vector3D Max;

		public double MaxRange;

		public Vector3D Origin;

		public Vector3D[] Direction = new Vector3D[3];

		public int[] Extreme = new int[4];

		public bool ExtremeCCW;
	}

	public static readonly Vector3D Zero = new Vector3D(0.0, 0.0, 0.0);

	public static readonly Vector3D One = new Vector3D(1.0, 1.0, 1.0);

	public static readonly Vector3D UnitX = new Vector3D(1.0, 0.0, 0.0);

	public static readonly Vector3D UnitY = new Vector3D(0.0, 1.0, 0.0);

	public static readonly Vector3D UnitZ = new Vector3D(0.0, 0.0, 1.0);

	public static readonly Vector3D PositiveInfinity = new Vector3D(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity);

	public static readonly Vector3D NegativeInfinity = new Vector3D(double.NegativeInfinity, double.NegativeInfinity, double.NegativeInfinity);

	internal static Information GetInformation(IList<Vector3D> _1, double _1)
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
		double num9 = (x = _1.get_Item(0).z);
		double num10 = x;
		int num11 = 0;
		int num12 = 0;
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
			x = _1.get_Item(i).z;
			if (x < num9)
			{
				num9 = x;
				num11 = i;
			}
			else if (x > num10)
			{
				num10 = x;
				num12 = i;
			}
		}
		information.Min.x = num;
		information.Min.y = num5;
		information.Min.z = num9;
		information.Max.x = num2;
		information.Max.y = num6;
		information.Max.z = num10;
		information.MaxRange = num2 - num;
		information.Extreme[0] = num3;
		information.Extreme[1] = num4;
		double num13 = num6 - num5;
		if (num13 > information.MaxRange)
		{
			information.MaxRange = num13;
			information.Extreme[0] = num7;
			information.Extreme[1] = num8;
		}
		num13 = num10 - num9;
		if (num13 > information.MaxRange)
		{
			information.MaxRange = num13;
			information.Extreme[0] = num11;
			information.Extreme[1] = num12;
		}
		information.Origin = _1.get_Item(information.Extreme[0]);
		if (information.MaxRange < _1)
		{
			information.Dimension = 0;
			information.Extreme[1] = information.Extreme[0];
			information.Extreme[2] = information.Extreme[0];
			information.Extreme[3] = information.Extreme[0];
			information.Direction[0] = Zero;
			information.Direction[1] = Zero;
			information.Direction[2] = Zero;
			return information;
		}
		information.Direction[0] = _1.get_Item(information.Extreme[1]) - information.Origin;
		information.Direction[0].Normalize();
		double num14 = 0.0;
		information.Extreme[2] = information.Extreme[0];
		double num15;
		for (int j = 0; j < count; j++)
		{
			Vector3D vector3D = _1.get_Item(j) - information.Origin;
			num15 = information.Direction[0].Dot(vector3D);
			double magnitude = (vector3D - num15 * information.Direction[0]).magnitude;
			if (magnitude > num14)
			{
				num14 = magnitude;
				information.Extreme[2] = j;
			}
		}
		if (num14 < _1 * information.MaxRange)
		{
			information.Dimension = 1;
			information.Extreme[2] = information.Extreme[1];
			information.Extreme[3] = information.Extreme[1];
			return information;
		}
		information.Direction[1] = _1.get_Item(information.Extreme[2]) - information.Origin;
		num15 = information.Direction[0].Dot(information.Direction[1]);
		information.Direction[1] -= num15 * information.Direction[0];
		information.Direction[1].Normalize();
		information.Direction[2] = information.Direction[0].Cross(information.Direction[1]);
		num14 = 0.0;
		double num16 = 0.0;
		information.Extreme[3] = information.Extreme[0];
		for (int k = 0; k < count; k++)
		{
			Vector3D vector3D2 = _1.get_Item(k) - information.Origin;
			double magnitude = information.Direction[2].Dot(vector3D2);
			double num17 = System.Math.Sign(magnitude);
			magnitude = System.Math.Abs(magnitude);
			if (magnitude > num14)
			{
				num14 = magnitude;
				num16 = num17;
				information.Extreme[3] = k;
			}
		}
		if (num14 < _1 * information.MaxRange)
		{
			information.Dimension = 2;
			information.Extreme[3] = information.Extreme[2];
			return information;
		}
		information.Dimension = 3;
		information.ExtremeCCW = num16 > 0.0;
		return information;
	}

	public static double Length(this Vector3D _1)
	{
		return System.Math.Sqrt(_1.x * _1.x + _1.y * _1.y + _1.z * _1.z);
	}

	public static double LengthSqr(this Vector3D _1)
	{
		return _1.x * _1.x + _1.y * _1.y + _1.z * _1.z;
	}

	public static double Dot(this Vector3D _1, Vector3D _1)
	{
		return _1.x * _1.x + _1.y * _1.y + _1.z * _1.z;
	}

	public static double Dot(this Vector3D _1, ref Vector3D _1)
	{
		return _1.x * _1.x + _1.y * _1.y + _1.z * _1.z;
	}

	public static double Dot(ref Vector3D _1, ref Vector3D _1)
	{
		return _1.x * _1.x + _1.y * _1.y + _1.z * _1.z;
	}

	public static double AngleDeg(this Vector3D _1, Vector3D _1)
	{
		Normalize(ref _1);
		Normalize(ref _1);
		double num = _1.x * _1.x + _1.y * _1.y + _1.z * _1.z;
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

	public static double AngleRad(this Vector3D _1, Vector3D _1)
	{
		Normalize(ref _1);
		Normalize(ref _1);
		double num = _1.x * _1.x + _1.y * _1.y + _1.z * _1.z;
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

	public static double SignedAngleDeg(this Vector3D _1, Vector3D _1, Vector3D _1)
	{
		Normalize(ref _1);
		Normalize(ref _1);
		double num = _1.x * _1.x + _1.y * _1.y + _1.z * _1.z;
		if (num > 1.0)
		{
			num = 1.0;
		}
		else if (num < -1.0)
		{
			num = -1.0;
		}
		double num2 = System.Math.Acos(num) * 57.295780181884766;
		Vector3D vector3D = _1.Cross(_1);
		if (_1.Dot(vector3D) < 0.0)
		{
			num2 = 0.0 - num2;
		}
		return num2;
	}

	public static double SignedAngleRad(this Vector3D _1, Vector3D _1, Vector3D _1)
	{
		Normalize(ref _1);
		Normalize(ref _1);
		double num = _1.x * _1.x + _1.y * _1.y + _1.z * _1.z;
		if (num > 1.0)
		{
			num = 1.0;
		}
		else if (num < -1.0)
		{
			num = -1.0;
		}
		double num2 = System.Math.Acos(num);
		Vector3D vector3D = _1.Cross(_1);
		if (_1.Dot(vector3D) < 0.0)
		{
			num2 = 0.0 - num2;
		}
		return num2;
	}

	public static Vector3D Cross(this Vector3D _1, Vector3D _1)
	{
		return new Vector3D(_1.y * _1.z - _1.z * _1.y, _1.z * _1.x - _1.x * _1.z, _1.x * _1.y - _1.y * _1.x);
	}

	public static Vector3D Cross(this Vector3D _1, ref Vector3D _1)
	{
		return new Vector3D(_1.y * _1.z - _1.z * _1.y, _1.z * _1.x - _1.x * _1.z, _1.x * _1.y - _1.y * _1.x);
	}

	public static Vector3D Cross(ref Vector3D _1, ref Vector3D _1)
	{
		return new Vector3D(_1.y * _1.z - _1.z * _1.y, _1.z * _1.x - _1.x * _1.z, _1.x * _1.y - _1.y * _1.x);
	}

	public static Vector3D UnitCross(this Vector3D _1, Vector3D _1)
	{
		Vector3D _2 = new Vector3D(_1.y * _1.z - _1.z * _1.y, _1.z * _1.x - _1.x * _1.z, _1.x * _1.y - _1.y * _1.x);
		Normalize(ref _2);
		return _2;
	}

	public static Vector3D UnitCross(this Vector3D _1, ref Vector3D _1)
	{
		Vector3D _2 = new Vector3D(_1.y * _1.z - _1.z * _1.y, _1.z * _1.x - _1.x * _1.z, _1.x * _1.y - _1.y * _1.x);
		Normalize(ref _2);
		return _2;
	}

	public static Vector3D UnitCross(ref Vector3D _1, ref Vector3D _1)
	{
		Vector3D _2 = new Vector3D(_1.y * _1.z - _1.z * _1.y, _1.z * _1.x - _1.x * _1.z, _1.x * _1.y - _1.y * _1.x);
		Normalize(ref _2);
		return _2;
	}

	public static double Normalize(ref Vector3D _1, double _1 = 1E-05)
	{
		double num = System.Math.Sqrt(_1.x * _1.x + _1.y * _1.y + _1.z * _1.z);
		if (num >= _1)
		{
			double num2 = 1.0 / num;
			_1.x *= num2;
			_1.y *= num2;
			_1.z *= num2;
			return num;
		}
		_1.x = 0.0;
		_1.y = 0.0;
		_1.z = 0.0;
		return 0.0;
	}

	public static double SetLength(ref Vector3D _1, double _1, double _1 = 1E-05)
	{
		double num = System.Math.Sqrt(_1.x * _1.x + _1.y * _1.y + _1.z * _1.z);
		if (num >= _1)
		{
			double num2 = _1 / num;
			_1.x *= num2;
			_1.y *= num2;
			_1.z *= num2;
			return _1;
		}
		_1.x = 0.0;
		_1.y = 0.0;
		_1.z = 0.0;
		return 0.0;
	}

	public static double GrowLength(ref Vector3D _1, double _1, double _1 = 1E-05)
	{
		double num = System.Math.Sqrt(_1.x * _1.x + _1.y * _1.y + _1.z * _1.z);
		if (num >= _1)
		{
			double num2 = num + _1;
			double num3 = num2 / num;
			_1.x *= num3;
			_1.y *= num3;
			_1.z *= num3;
			return num2;
		}
		_1.x = 0.0;
		_1.y = 0.0;
		_1.z = 0.0;
		return 0.0;
	}

	public static Vector3D Replicate(double _1)
	{
		return new Vector3D(_1, _1, _1);
	}

	public static void CreateOrthonormalBasis(out Vector3D _1, out Vector3D _1, ref Vector3D _1)
	{
		_1 = default;
		_1 = default;
		if (System.Math.Abs(_1.x) >= System.Math.Abs(_1.y))
		{
			double num = Mathex.InvSqrt(_1.x * _1.x + _1.z * _1.z);
			_1.x = (0.0 - _1.z) * num;
			_1.y = 0.0;
			_1.z = _1.x * num;
			_1.x = _1.y * _1.z;
			_1.y = _1.z * _1.x - _1.x * _1.z;
			_1.z = (0.0 - _1.y) * _1.x;
		}
		else
		{
			double num2 = Mathex.InvSqrt(_1.y * _1.y + _1.z * _1.z);
			_1.x = 0.0;
			_1.y = _1.z * num2;
			_1.z = (0.0 - _1.y) * num2;
			_1.x = _1.y * _1.z - _1.z * _1.y;
			_1.y = (0.0 - _1.x) * _1.z;
			_1.z = _1.x * _1.y;
		}
	}

	public static bool SameDirection(Vector3D _1, Vector3D _1)
	{
		return _1.Dot(_1) > 1E-05;
	}

	public static Vector2D ToVector2XY(this Vector3D _1)
	{
		return new Vector2D(_1.x, _1.y);
	}

	public static Vector2D ToVector2XZ(this Vector3D _1)
	{
		return new Vector2D(_1.x, _1.z);
	}

	public static Vector2D ToVector2YZ(this Vector3D _1)
	{
		return new Vector2D(_1.y, _1.z);
	}

	public static Vector2D ToVector2(this Vector3D _1, ProjectionPlanes _1)
	{
		return _1 switch
		{
			ProjectionPlanes.XY => new Vector2D(_1.x, _1.y), 
			ProjectionPlanes.XZ => new Vector2D(_1.x, _1.z), 
			_ => new Vector2D(_1.y, _1.z), 
		};
	}

	public static ProjectionPlanes GetProjectionPlane(this Vector3D _1)
	{
		ProjectionPlanes result = ProjectionPlanes.YZ;
		double num = System.Math.Abs(_1.x);
		double num2 = System.Math.Abs(_1.y);
		if (num2 > num)
		{
			result = ProjectionPlanes.XZ;
			num = num2;
		}
		num2 = System.Math.Abs(_1.z);
		if (num2 > num)
		{
			result = ProjectionPlanes.XY;
		}
		return result;
	}

	public static string ToStringEx(this Vector3D _1)
	{
		return $"({_1.x.ToString()}, {_1.y.ToString()}, {_1.z.ToString()})";
	}
}
