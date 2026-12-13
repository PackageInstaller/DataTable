using System;

namespace Dest.Math;

public struct Triangle2
{
	public Vector2D V0;

	public Vector2D V1;

	public Vector2D V2;

	public Vector2D this[int _1]
	{
		get
		{
			return _1 switch
			{
				0 => V0, 
				1 => V1, 
				2 => V2, 
				_ => Vector2D.zero, 
			};
		}
		set
		{
			switch (_1)
			{
			case 0:
				V0 = value;
				break;
			case 1:
				V1 = value;
				break;
			case 2:
				V2 = value;
				break;
			}
		}
	}

	public Triangle2(ref Vector2D _1, ref Vector2D _1, ref Vector2D _1)
	{
		V0 = _1;
		V1 = _1;
		V2 = _1;
	}

	public Triangle2(Vector2D _1, Vector2D _1, Vector2D _1)
	{
		V0 = _1;
		V1 = _1;
		V2 = _1;
	}

	public Vector2D CalcEdge(int _1)
	{
		return _1 switch
		{
			0 => V1 - V0, 
			1 => V2 - V1, 
			2 => V0 - V2, 
			_ => Vector2D.zero, 
		};
	}

	public double CalcDeterminant()
	{
		return V1.x * V2.y + V0.x * V1.y + V2.x * V0.y - V1.x * V0.y - V2.x * V1.y - V0.x * V2.y;
	}

	public Orientations CalcOrientation(double _1 = 1E-05)
	{
		double num = CalcDeterminant();
		if (num > _1)
		{
			return Orientations.CCW;
		}
		if (num < 0.0 - _1)
		{
			return Orientations.CW;
		}
		return Orientations.None;
	}

	public double CalcArea()
	{
		return 0.5 * System.Math.Abs(CalcDeterminant());
	}

	public static double CalcArea(ref Vector2D _1, ref Vector2D _1, ref Vector2D _1)
	{
		return 0.5 * System.Math.Abs(_1.x * _1.y + _1.x * _1.y + _1.x * _1.y - _1.x * _1.y - _1.x * _1.y - _1.x * _1.y);
	}

	public static double CalcArea(Vector2D _1, Vector2D _1, Vector2D _1)
	{
		return 0.5 * System.Math.Abs(_1.x * _1.y + _1.x * _1.y + _1.x * _1.y - _1.x * _1.y - _1.x * _1.y - _1.x * _1.y);
	}

	public Vector3D CalcAnglesDeg()
	{
		double num = V2.x - V1.x;
		double num2 = V2.y - V1.y;
		double num3 = num * num + num2 * num2;
		double num4 = V2.x - V0.x;
		num2 = V2.y - V0.y;
		double num5 = num4 * num4 + num2 * num2;
		double num6 = V1.x - V0.x;
		num2 = V1.y - V0.y;
		double num7 = num6 * num6 + num2 * num2;
		double num8 = 2.0 * System.Math.Sqrt(num7);
		Vector3D result = default;
		result.x = System.Math.Acos((num5 + num7 - num3) / (System.Math.Sqrt(num5) * num8)) * 57.295780181884766;
		result.y = System.Math.Acos((num3 + num7 - num5) / (System.Math.Sqrt(num3) * num8)) * 57.295780181884766;
		result.z = 180.0 - result.x - result.y;
		return result;
	}

	public static Vector3D CalcAnglesDeg(ref Vector2D _1, ref Vector2D _1, ref Vector2D _1)
	{
		double num = _1.x - _1.x;
		double num2 = _1.y - _1.y;
		double num3 = num * num + num2 * num2;
		double num4 = _1.x - _1.x;
		num2 = _1.y - _1.y;
		double num5 = num4 * num4 + num2 * num2;
		double num6 = _1.x - _1.x;
		num2 = _1.y - _1.y;
		double num7 = num6 * num6 + num2 * num2;
		double num8 = 2.0 * System.Math.Sqrt(num7);
		Vector3D result = default;
		result.x = System.Math.Acos((num5 + num7 - num3) / (System.Math.Sqrt(num5) * num8)) * 57.295780181884766;
		result.y = System.Math.Acos((num3 + num7 - num5) / (System.Math.Sqrt(num3) * num8)) * 57.295780181884766;
		result.z = 180.0 - result.x - result.y;
		return result;
	}

	public static Vector3D CalcAnglesDeg(Vector2D _1, Vector2D _1, Vector2D _1)
	{
		return CalcAnglesDeg(ref _1, ref _1, ref _1);
	}

	public Vector3D CalcAnglesRad()
	{
		double num = V2.x - V1.x;
		double num2 = V2.y - V1.y;
		double num3 = num * num + num2 * num2;
		double num4 = V2.x - V0.x;
		num2 = V2.y - V0.y;
		double num5 = num4 * num4 + num2 * num2;
		double num6 = V1.x - V0.x;
		num2 = V1.y - V0.y;
		double num7 = num6 * num6 + num2 * num2;
		double num8 = 2.0 * System.Math.Sqrt(num7);
		Vector3D result = default;
		result.x = System.Math.Acos((num5 + num7 - num3) / (System.Math.Sqrt(num5) * num8));
		result.y = System.Math.Acos((num3 + num7 - num5) / (System.Math.Sqrt(num3) * num8));
		result.z = System.Math.PI - result.x - result.y;
		return result;
	}

	public static Vector3D CalcAnglesRad(ref Vector2D _1, ref Vector2D _1, ref Vector2D _1)
	{
		double num = _1.x - _1.x;
		double num2 = _1.y - _1.y;
		double num3 = num * num + num2 * num2;
		double num4 = _1.x - _1.x;
		num2 = _1.y - _1.y;
		double num5 = num4 * num4 + num2 * num2;
		double num6 = _1.x - _1.x;
		num2 = _1.y - _1.y;
		double num7 = num6 * num6 + num2 * num2;
		double num8 = 2.0 * System.Math.Sqrt(num7);
		Vector3D result = default;
		result.x = System.Math.Acos((num5 + num7 - num3) / (System.Math.Sqrt(num5) * num8));
		result.y = System.Math.Acos((num3 + num7 - num5) / (System.Math.Sqrt(num3) * num8));
		result.z = System.Math.PI - result.x - result.y;
		return result;
	}

	public static Vector3D CalcAnglesRad(Vector2D _1, Vector2D _1, Vector2D _1)
	{
		return CalcAnglesRad(ref _1, ref _1, ref _1);
	}

	public Vector2D EvalBarycentric(double _1, double _1)
	{
		double num = 1.0 - _1 - _1;
		return _1 * V0 + _1 * V1 + num * V2;
	}

	public Vector2D EvalBarycentric(ref Vector3D _1)
	{
		return _1.x * V0 + _1.y * V1 + _1.z * V2;
	}

	public Vector2D EvalBarycentric(Vector3D _1)
	{
		return _1.x * V0 + _1.y * V1 + _1.z * V2;
	}

	public static void CalcBarycentricCoords(ref Vector2D _1, ref Vector2D _1, ref Vector2D _1, ref Vector2D _1, out Vector3D _1)
	{
		Vector2D _2 = _1 - _1;
		Vector2D _3 = _1 - _1;
		Vector2D _4 = _1 - _1;
		double num = Vector2Dex.Dot(ref _2, ref _2);
		double num2 = Vector2Dex.Dot(ref _2, ref _3);
		double num3 = Vector2Dex.Dot(ref _3, ref _3);
		double num4 = Vector2Dex.Dot(ref _4, ref _2);
		double num5 = Vector2Dex.Dot(ref _4, ref _3);
		double num6 = 1.0 / (num * num3 - num2 * num2);
		_1 = default;
		_1.y = (num3 * num4 - num2 * num5) * num6;
		_1.z = (num * num5 - num2 * num4) * num6;
		_1.x = 1.0 - _1.y - _1.z;
	}

	public Vector3D CalcBarycentricCoords(ref Vector2D _1)
	{
		CalcBarycentricCoords(ref _1, ref V0, ref V1, ref V2, out var _2);
		return _2;
	}

	public Vector3D CalcBarycentricCoords(Vector2D _1)
	{
		CalcBarycentricCoords(ref _1, ref V0, ref V1, ref V2, out var _2);
		return _2;
	}

	public double DistanceTo(Vector2D _1)
	{
		return Distance.Point2Triangle2(ref _1, ref this);
	}

	public int QuerySideCCW(Vector2D _1, double _1 = 1E-05)
	{
		double num = (_1.x - V0.x) * (V1.y - V0.y) - (_1.y - V0.y) * (V1.x - V0.x);
		if (num > _1)
		{
			return 1;
		}
		double num2 = (_1.x - V1.x) * (V2.y - V1.y) - (_1.y - V1.y) * (V2.x - V1.x);
		if (num2 > _1)
		{
			return 1;
		}
		double num3 = (_1.x - V2.x) * (V0.y - V2.y) - (_1.y - V2.y) * (V0.x - V2.x);
		if (num3 > _1)
		{
			return 1;
		}
		double num4 = 0.0 - _1;
		if (!(num < num4) || !(num2 < num4) || !(num3 < num4))
		{
			return 0;
		}
		return -1;
	}

	public int QuerySideCW(Vector2D _1, double _1 = 1E-05)
	{
		double num = 0.0 - _1;
		double num2 = (_1.x - V0.x) * (V1.y - V0.y) - (_1.y - V0.y) * (V1.x - V0.x);
		if (num2 < num)
		{
			return 1;
		}
		double num3 = (_1.x - V1.x) * (V2.y - V1.y) - (_1.y - V1.y) * (V2.x - V1.x);
		if (num3 < num)
		{
			return 1;
		}
		double num4 = (_1.x - V2.x) * (V0.y - V2.y) - (_1.y - V2.y) * (V0.x - V2.x);
		if (num4 < num)
		{
			return 1;
		}
		if (!(num2 > _1) || !(num3 > _1) || !(num4 > _1))
		{
			return 0;
		}
		return -1;
	}

	public Vector2D Project(Vector2D _1)
	{
		Distance.SqrPoint2Triangle2(ref _1, ref this, out var _2);
		return _2;
	}

	public bool Contains(ref Vector2D _1)
	{
		bool flag = (_1.x - V1.x) * (V0.y - V1.y) - (_1.y - V1.y) * (V0.x - V1.x) < 0.0;
		bool flag2 = (_1.x - V2.x) * (V1.y - V2.y) - (_1.y - V2.y) * (V1.x - V2.x) < 0.0;
		if (flag != flag2)
		{
			return false;
		}
		bool flag3 = (_1.x - V0.x) * (V2.y - V0.y) - (_1.y - V0.y) * (V2.x - V0.x) < 0.0;
		return flag2 == flag3;
	}

	public bool Contains(Vector2D _1)
	{
		return Contains(ref _1);
	}

	public bool ContainsCCW(ref Vector2D _1)
	{
		if ((_1.x - V0.x) * (V1.y - V0.y) - (_1.y - V0.y) * (V1.x - V0.x) > 0.0)
		{
			return false;
		}
		if ((_1.x - V1.x) * (V2.y - V1.y) - (_1.y - V1.y) * (V2.x - V1.x) > 0.0)
		{
			return false;
		}
		if ((_1.x - V2.x) * (V0.y - V2.y) - (_1.y - V2.y) * (V0.x - V2.x) > 0.0)
		{
			return false;
		}
		return true;
	}

	public bool ContainsCCW(Vector2D _1)
	{
		return ContainsCCW(ref _1);
	}

	public bool ContainsCW(ref Vector2D _1)
	{
		if ((_1.x - V0.x) * (V1.y - V0.y) - (_1.y - V0.y) * (V1.x - V0.x) < 0.0)
		{
			return false;
		}
		if ((_1.x - V1.x) * (V2.y - V1.y) - (_1.y - V1.y) * (V2.x - V1.x) < 0.0)
		{
			return false;
		}
		if ((_1.x - V2.x) * (V0.y - V2.y) - (_1.y - V2.y) * (V0.x - V2.x) < 0.0)
		{
			return false;
		}
		return true;
	}

	public bool ContainsCW(Vector2D _1)
	{
		return ContainsCW(ref _1);
	}

	public override string ToString()
	{
		return $"[V0: {V0.ToStringEx()} V1: {V1.ToStringEx()} V2: {V2.ToStringEx()}]";
	}
}
