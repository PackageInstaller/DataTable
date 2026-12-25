using System;

namespace Dest.Math;

public struct Triangle3
{
	public Vector3D V0;

	public Vector3D V1;

	public Vector3D V2;

	public Vector3D this[int p1]
	{
		get
		{
			return p1 switch
			{
				0 => V0, 
				1 => V1, 
				2 => V2, 
				_ => Vector3D.zero, 
			};
		}
		set
		{
			switch (p1)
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

	public Triangle3(ref Vector3D p1, ref Vector3D p2, ref Vector3D p3)
	{
		V0 = p1;
		V1 = p2;
		V2 = p3;
	}

	public Triangle3(Vector3D p1, Vector3D p2, Vector3D p3)
	{
		V0 = p1;
		V1 = p2;
		V2 = p3;
	}

	public Vector3D CalcEdge(int p1)
	{
		return p1 switch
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

	public static double CalcArea(ref Vector3D p1, ref Vector3D p2, ref Vector3D p3)
	{
		return 0.5 * Vector3D.Cross(p2 - p1, p3 - p1).magnitude;
	}

	public static double CalcArea(Vector3D p1, Vector3D p2, Vector3D p3)
	{
		return 0.5 * Vector3D.Cross(p2 - p1, p3 - p1).magnitude;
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

	public static Vector3D CalcAnglesDeg(ref Vector3D p1, ref Vector3D p2, ref Vector3D p3)
	{
		double num = p3.x - p2.x;
		double num2 = p3.y - p2.y;
		double num3 = p3.z - p2.z;
		double num4 = num * num + num2 * num2 + num3 * num3;
		double num5 = p3.x - p1.x;
		num2 = p3.y - p1.y;
		num3 = p3.z - p1.z;
		double num6 = num5 * num5 + num2 * num2 + num3 * num3;
		double num7 = p2.x - p1.x;
		num2 = p2.y - p1.y;
		num3 = p2.z - p1.z;
		double num8 = num7 * num7 + num2 * num2 + num3 * num3;
		double num9 = 2.0 * System.Math.Sqrt(num8);
		Vector3D result = default;
		result.x = System.Math.Acos((num6 + num8 - num4) / (System.Math.Sqrt(num6) * num9)) * 57.295780181884766;
		result.y = System.Math.Acos((num4 + num8 - num6) / (System.Math.Sqrt(num4) * num9)) * 57.295780181884766;
		result.z = 180.0 - result.x - result.y;
		return result;
	}

	public static Vector3D CalcAnglesDeg(Vector3D p1, Vector3D p2, Vector3D p3)
	{
		return CalcAnglesDeg(ref p1, ref p2, ref p3);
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

	public static Vector3D CalcAnglesRad(ref Vector3D p1, ref Vector3D p2, ref Vector3D p3)
	{
		double num = p3.x - p2.x;
		double num2 = p3.y - p2.y;
		double num3 = p3.z - p2.z;
		double num4 = num * num + num2 * num2 + num3 * num3;
		double num5 = p3.x - p1.x;
		num2 = p3.y - p1.y;
		num3 = p3.z - p1.z;
		double num6 = num5 * num5 + num2 * num2 + num3 * num3;
		double num7 = p2.x - p1.x;
		num2 = p2.y - p1.y;
		num3 = p2.z - p1.z;
		double num8 = num7 * num7 + num2 * num2 + num3 * num3;
		double num9 = 2.0 * System.Math.Sqrt(num8);
		Vector3D result = default;
		result.x = System.Math.Acos((num6 + num8 - num4) / (System.Math.Sqrt(num6) * num9));
		result.y = System.Math.Acos((num4 + num8 - num6) / (System.Math.Sqrt(num4) * num9));
		result.z = System.Math.PI - result.x - result.y;
		return result;
	}

	public static Vector3D CalcAnglesRad(Vector3D p1, Vector3D p2, Vector3D p3)
	{
		return CalcAnglesRad(ref p1, ref p2, ref p3);
	}

	public Vector3D EvalBarycentric(double p1, double p2)
	{
		double num = 1.0 - p1 - p2;
		return p1 * V0 + p2 * V1 + num * V2;
	}

	public Vector3D EvalBarycentric(ref Vector3D p1)
	{
		return p1.x * V0 + p1.y * V1 + p1.z * V2;
	}

	public Vector3D EvalBarycentric(Vector3D p1)
	{
		return p1.x * V0 + p1.y * V1 + p1.z * V2;
	}

	public static void CalcBarycentricCoords(ref Vector3D p1, ref Vector3D p2, ref Vector3D p3, ref Vector3D p4, out Vector3D p5)
	{
		Vector3D p6 = p3 - p2;
		Vector3D p7 = p4 - p2;
		Vector3D p8 = p1 - p2;
		double num = Vector3Dex.Dot(ref p6, ref p6);
		double num2 = Vector3Dex.Dot(ref p6, ref p7);
		double num3 = Vector3Dex.Dot(ref p7, ref p7);
		double num4 = Vector3Dex.Dot(ref p8, ref p6);
		double num5 = Vector3Dex.Dot(ref p8, ref p7);
		double num6 = 1.0 / (num * num3 - num2 * num2);
		p5 = default;
		p5.y = (num3 * num4 - num2 * num5) * num6;
		p5.z = (num * num5 - num2 * num4) * num6;
		p5.x = 1.0 - p5.y - p5.z;
	}

	public Vector3D CalcBarycentricCoords(ref Vector3D p1)
	{
		CalcBarycentricCoords(ref p1, ref V0, ref V1, ref V2, out var p2);
		return p2;
	}

	public Vector3D CalcBarycentricCoords(Vector3D p1)
	{
		CalcBarycentricCoords(ref p1, ref V0, ref V1, ref V2, out var p2);
		return p2;
	}

	public override string ToString()
	{
		return $"[V0: {V0.ToStringEx()} V1: {V1.ToStringEx()} V2: {V2.ToStringEx()}]";
	}
}
