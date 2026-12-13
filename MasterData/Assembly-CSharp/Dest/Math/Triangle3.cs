using System;

namespace Dest.Math;

public struct Triangle3
{
	public Vector3D V0;

	public Vector3D V1;

	public Vector3D V2;

	public Vector3D this[int _1]
	{
		get
		{
			return _1 switch
			{
				0 => V0, 
				1 => V1, 
				2 => V2, 
				_ => Vector3D.zero, 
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

	public Triangle3(ref Vector3D _1, ref Vector3D _1, ref Vector3D _1)
	{
		V0 = _1;
		V1 = _1;
		V2 = _1;
	}

	public Triangle3(Vector3D _1, Vector3D _1, Vector3D _1)
	{
		V0 = _1;
		V1 = _1;
		V2 = _1;
	}

	public Vector3D CalcEdge(int _1)
	{
		return _1 switch
		{
			0 => V1 - V0, 
			1 => V2 - V1, 
			2 => V0 - V2, 
			_ => (Vector3D)Vector2D.zero, 
		};
	}

	public Vector3D CalcNormal()
	{
		return Vector3D.Cross(V1 - V0, V2 - V0);
	}

	public double CalcArea()
	{
		return 0.5 * Vector3D.Cross(V1 - V0, V2 - V0).magnitude;
	}

	public static double CalcArea(ref Vector3D _1, ref Vector3D _1, ref Vector3D _1)
	{
		return 0.5 * Vector3D.Cross(_1 - _1, _1 - _1).magnitude;
	}

	public static double CalcArea(Vector3D _1, Vector3D _1, Vector3D _1)
	{
		return 0.5 * Vector3D.Cross(_1 - _1, _1 - _1).magnitude;
	}

	public Vector3D CalcAnglesDeg()
	{
		double num = V2.x - V1.x;
		double num2 = V2.y - V1.y;
		double num3 = V2.z - V1.z;
		double num4 = num * num + num2 * num2 + num3 * num3;
		double num5 = V2.x - V0.x;
		num2 = V2.y - V0.y;
		num3 = V2.z - V0.z;
		double num6 = num5 * num5 + num2 * num2 + num3 * num3;
		double num7 = V1.x - V0.x;
		num2 = V1.y - V0.y;
		num3 = V1.z - V0.z;
		double num8 = num7 * num7 + num2 * num2 + num3 * num3;
		double num9 = 2.0 * System.Math.Sqrt(num8);
		Vector3D result = default;
		result.x = System.Math.Acos((num6 + num8 - num4) / (System.Math.Sqrt(num6) * num9)) * 57.295780181884766;
		result.y = System.Math.Acos((num4 + num8 - num6) / (System.Math.Sqrt(num4) * num9)) * 57.295780181884766;
		result.z = 180.0 - result.x - result.y;
		return result;
	}

	public static Vector3D CalcAnglesDeg(ref Vector3D _1, ref Vector3D _1, ref Vector3D _1)
	{
		double num = _1.x - _1.x;
		double num2 = _1.y - _1.y;
		double num3 = _1.z - _1.z;
		double num4 = num * num + num2 * num2 + num3 * num3;
		double num5 = _1.x - _1.x;
		num2 = _1.y - _1.y;
		num3 = _1.z - _1.z;
		double num6 = num5 * num5 + num2 * num2 + num3 * num3;
		double num7 = _1.x - _1.x;
		num2 = _1.y - _1.y;
		num3 = _1.z - _1.z;
		double num8 = num7 * num7 + num2 * num2 + num3 * num3;
		double num9 = 2.0 * System.Math.Sqrt(num8);
		Vector3D result = default;
		result.x = System.Math.Acos((num6 + num8 - num4) / (System.Math.Sqrt(num6) * num9)) * 57.295780181884766;
		result.y = System.Math.Acos((num4 + num8 - num6) / (System.Math.Sqrt(num4) * num9)) * 57.295780181884766;
		result.z = 180.0 - result.x - result.y;
		return result;
	}

	public static Vector3D CalcAnglesDeg(Vector3D _1, Vector3D _1, Vector3D _1)
	{
		return CalcAnglesDeg(ref _1, ref _1, ref _1);
	}

	public Vector3D CalcAnglesRad()
	{
		double num = V2.x - V1.x;
		double num2 = V2.y - V1.y;
		double num3 = V2.z - V1.z;
		double num4 = num * num + num2 * num2 + num3 * num3;
		double num5 = V2.x - V0.x;
		num2 = V2.y - V0.y;
		num3 = V2.z - V0.z;
		double num6 = num5 * num5 + num2 * num2 + num3 * num3;
		double num7 = V1.x - V0.x;
		num2 = V1.y - V0.y;
		num3 = V1.z - V0.z;
		double num8 = num7 * num7 + num2 * num2 + num3 * num3;
		double num9 = 2.0 * System.Math.Sqrt(num8);
		Vector3D result = default;
		result.x = System.Math.Acos((num6 + num8 - num4) / (System.Math.Sqrt(num6) * num9));
		result.y = System.Math.Acos((num4 + num8 - num6) / (System.Math.Sqrt(num4) * num9));
		result.z = System.Math.PI - result.x - result.y;
		return result;
	}

	public static Vector3D CalcAnglesRad(ref Vector3D _1, ref Vector3D _1, ref Vector3D _1)
	{
		double num = _1.x - _1.x;
		double num2 = _1.y - _1.y;
		double num3 = _1.z - _1.z;
		double num4 = num * num + num2 * num2 + num3 * num3;
		double num5 = _1.x - _1.x;
		num2 = _1.y - _1.y;
		num3 = _1.z - _1.z;
		double num6 = num5 * num5 + num2 * num2 + num3 * num3;
		double num7 = _1.x - _1.x;
		num2 = _1.y - _1.y;
		num3 = _1.z - _1.z;
		double num8 = num7 * num7 + num2 * num2 + num3 * num3;
		double num9 = 2.0 * System.Math.Sqrt(num8);
		Vector3D result = default;
		result.x = System.Math.Acos((num6 + num8 - num4) / (System.Math.Sqrt(num6) * num9));
		result.y = System.Math.Acos((num4 + num8 - num6) / (System.Math.Sqrt(num4) * num9));
		result.z = System.Math.PI - result.x - result.y;
		return result;
	}

	public static Vector3D CalcAnglesRad(Vector3D _1, Vector3D _1, Vector3D _1)
	{
		return CalcAnglesRad(ref _1, ref _1, ref _1);
	}

	public Vector3D EvalBarycentric(double _1, double _1)
	{
		double num = 1.0 - _1 - _1;
		return _1 * V0 + _1 * V1 + num * V2;
	}

	public Vector3D EvalBarycentric(ref Vector3D _1)
	{
		return _1.x * V0 + _1.y * V1 + _1.z * V2;
	}

	public Vector3D EvalBarycentric(Vector3D _1)
	{
		return _1.x * V0 + _1.y * V1 + _1.z * V2;
	}

	public static void CalcBarycentricCoords(ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, out Vector3D _1)
	{
		Vector3D _2 = _1 - _1;
		Vector3D _3 = _1 - _1;
		Vector3D _4 = _1 - _1;
		double num = Vector3Dex.Dot(ref _2, ref _2);
		double num2 = Vector3Dex.Dot(ref _2, ref _3);
		double num3 = Vector3Dex.Dot(ref _3, ref _3);
		double num4 = Vector3Dex.Dot(ref _4, ref _2);
		double num5 = Vector3Dex.Dot(ref _4, ref _3);
		double num6 = 1.0 / (num * num3 - num2 * num2);
		_1 = default;
		_1.y = (num3 * num4 - num2 * num5) * num6;
		_1.z = (num * num5 - num2 * num4) * num6;
		_1.x = 1.0 - _1.y - _1.z;
	}

	public Vector3D CalcBarycentricCoords(ref Vector3D _1)
	{
		CalcBarycentricCoords(ref _1, ref V0, ref V1, ref V2, out var _2);
		return _2;
	}

	public Vector3D CalcBarycentricCoords(Vector3D _1)
	{
		CalcBarycentricCoords(ref _1, ref V0, ref V1, ref V2, out var _2);
		return _2;
	}

	public override string ToString()
	{
		return $"[V0: {V0.ToStringEx()} V1: {V1.ToStringEx()} V2: {V2.ToStringEx()}]";
	}
}
