using System;

namespace Dest.Math;

public struct Triangle2
{
	public Vector2D V0;

	public Vector2D V1;

	public Vector2D V2;

	public Vector2D this[int p1]
	{
		get
		{
			return p1 switch
			{
				0 => V0, 
				1 => V1, 
				2 => V2, 
				_ => Vector2D.zero, 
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

	public Triangle2(ref Vector2D p1, ref Vector2D p2, ref Vector2D p3)
	{
		V0 = p1;
		V1 = p2;
		V2 = p3;
	}

	public Triangle2(Vector2D p1, Vector2D p2, Vector2D p3)
	{
		V0 = p1;
		V1 = p2;
		V2 = p3;
	}

	public Vector2D CalcEdge(int p1)
	{
		return p1 switch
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

	public Orientations CalcOrientation(double p1 = 1E-05)
	{
		double num = CalcDeterminant();
		if (num > p1)
		{
			return Orientations.CCW;
		}
		if (num < 0.0 - p1)
		{
			return Orientations.CW;
		}
		return Orientations.None;
	}

	public double CalcArea()
	{
		return 0.5 * System.Math.Abs(CalcDeterminant());
	}

	public static double CalcArea(ref Vector2D p1, ref Vector2D p2, ref Vector2D p3)
	{
		return 0.5 * System.Math.Abs(p2.x * p3.y + p1.x * p2.y + p3.x * p1.y - p2.x * p1.y - p3.x * p2.y - p1.x * p3.y);
	}

	public static double CalcArea(Vector2D p1, Vector2D p2, Vector2D p3)
	{
		return 0.5 * System.Math.Abs(p2.x * p3.y + p1.x * p2.y + p3.x * p1.y - p2.x * p1.y - p3.x * p2.y - p1.x * p3.y);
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

	public static Vector3D CalcAnglesDeg(ref Vector2D p1, ref Vector2D p2, ref Vector2D p3)
	{
		double num = p3.x - p2.x;
		double num2 = p3.y - p2.y;
		double num3 = num * num + num2 * num2;
		double num4 = p3.x - p1.x;
		num2 = p3.y - p1.y;
		double num5 = num4 * num4 + num2 * num2;
		double num6 = p2.x - p1.x;
		num2 = p2.y - p1.y;
		double num7 = num6 * num6 + num2 * num2;
		double num8 = 2.0 * System.Math.Sqrt(num7);
		Vector3D result = default;
		result.x = System.Math.Acos((num5 + num7 - num3) / (System.Math.Sqrt(num5) * num8)) * 57.295780181884766;
		result.y = System.Math.Acos((num3 + num7 - num5) / (System.Math.Sqrt(num3) * num8)) * 57.295780181884766;
		result.z = 180.0 - result.x - result.y;
		return result;
	}

	public static Vector3D CalcAnglesDeg(Vector2D p1, Vector2D p2, Vector2D p3)
	{
		return CalcAnglesDeg(ref p1, ref p2, ref p3);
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

	public static Vector3D CalcAnglesRad(ref Vector2D p1, ref Vector2D p2, ref Vector2D p3)
	{
		double num = p3.x - p2.x;
		double num2 = p3.y - p2.y;
		double num3 = num * num + num2 * num2;
		double num4 = p3.x - p1.x;
		num2 = p3.y - p1.y;
		double num5 = num4 * num4 + num2 * num2;
		double num6 = p2.x - p1.x;
		num2 = p2.y - p1.y;
		double num7 = num6 * num6 + num2 * num2;
		double num8 = 2.0 * System.Math.Sqrt(num7);
		Vector3D result = default;
		result.x = System.Math.Acos((num5 + num7 - num3) / (System.Math.Sqrt(num5) * num8));
		result.y = System.Math.Acos((num3 + num7 - num5) / (System.Math.Sqrt(num3) * num8));
		result.z = System.Math.PI - result.x - result.y;
		return result;
	}

	public static Vector3D CalcAnglesRad(Vector2D p1, Vector2D p2, Vector2D p3)
	{
		return CalcAnglesRad(ref p1, ref p2, ref p3);
	}

	public Vector2D EvalBarycentric(double p1, double p2)
	{
		double num = 1.0 - p1 - p2;
		return p1 * V0 + p2 * V1 + num * V2;
	}

	public Vector2D EvalBarycentric(ref Vector3D p1)
	{
		return p1.x * V0 + p1.y * V1 + p1.z * V2;
	}

	public Vector2D EvalBarycentric(Vector3D p1)
	{
		return p1.x * V0 + p1.y * V1 + p1.z * V2;
	}

	public static void CalcBarycentricCoords(ref Vector2D p1, ref Vector2D p2, ref Vector2D p3, ref Vector2D p4, out Vector3D p5)
	{
		Vector2D p6 = p3 - p2;
		Vector2D p7 = p4 - p2;
		Vector2D p8 = p1 - p2;
		double num = Vector2Dex.Dot(ref p6, ref p6);
		double num2 = Vector2Dex.Dot(ref p6, ref p7);
		double num3 = Vector2Dex.Dot(ref p7, ref p7);
		double num4 = Vector2Dex.Dot(ref p8, ref p6);
		double num5 = Vector2Dex.Dot(ref p8, ref p7);
		double num6 = 1.0 / (num * num3 - num2 * num2);
		p5 = default;
		p5.y = (num3 * num4 - num2 * num5) * num6;
		p5.z = (num * num5 - num2 * num4) * num6;
		p5.x = 1.0 - p5.y - p5.z;
	}

	public Vector3D CalcBarycentricCoords(ref Vector2D p1)
	{
		CalcBarycentricCoords(ref p1, ref V0, ref V1, ref V2, out var p2);
		return p2;
	}

	public Vector3D CalcBarycentricCoords(Vector2D p1)
	{
		CalcBarycentricCoords(ref p1, ref V0, ref V1, ref V2, out var p2);
		return p2;
	}

	public double DistanceTo(Vector2D p1)
	{
		return Distance.Point2Triangle2(ref p1, ref this);
	}

	public int QuerySideCCW(Vector2D p1, double p2 = 1E-05)
	{
		double num = (p1.x - V0.x) * (V1.y - V0.y) - (p1.y - V0.y) * (V1.x - V0.x);
		if (num > p2)
		{
			return 1;
		}
		double num2 = (p1.x - V1.x) * (V2.y - V1.y) - (p1.y - V1.y) * (V2.x - V1.x);
		if (num2 > p2)
		{
			return 1;
		}
		double num3 = (p1.x - V2.x) * (V0.y - V2.y) - (p1.y - V2.y) * (V0.x - V2.x);
		if (num3 > p2)
		{
			return 1;
		}
		double num4 = 0.0 - p2;
		if (!(num < num4) || !(num2 < num4) || !(num3 < num4))
		{
			return 0;
		}
		return -1;
	}

	public int QuerySideCW(Vector2D p1, double p2 = 1E-05)
	{
		double num = 0.0 - p2;
		double num2 = (p1.x - V0.x) * (V1.y - V0.y) - (p1.y - V0.y) * (V1.x - V0.x);
		if (num2 < num)
		{
			return 1;
		}
		double num3 = (p1.x - V1.x) * (V2.y - V1.y) - (p1.y - V1.y) * (V2.x - V1.x);
		if (num3 < num)
		{
			return 1;
		}
		double num4 = (p1.x - V2.x) * (V0.y - V2.y) - (p1.y - V2.y) * (V0.x - V2.x);
		if (num4 < num)
		{
			return 1;
		}
		if (!(num2 > p2) || !(num3 > p2) || !(num4 > p2))
		{
			return 0;
		}
		return -1;
	}

	public Vector2D Project(Vector2D p1)
	{
		Distance.SqrPoint2Triangle2(ref p1, ref this, out var p2);
		return p2;
	}

	public bool Contains(ref Vector2D p1)
	{
		bool flag = (p1.x - V1.x) * (V0.y - V1.y) - (p1.y - V1.y) * (V0.x - V1.x) < 0.0;
		bool flag2 = (p1.x - V2.x) * (V1.y - V2.y) - (p1.y - V2.y) * (V1.x - V2.x) < 0.0;
		if (flag != flag2)
		{
			return false;
		}
		bool flag3 = (p1.x - V0.x) * (V2.y - V0.y) - (p1.y - V0.y) * (V2.x - V0.x) < 0.0;
		return flag2 == flag3;
	}

	public bool Contains(Vector2D p1)
	{
		return Contains(ref p1);
	}

	public bool ContainsCCW(ref Vector2D p1)
	{
		if ((p1.x - V0.x) * (V1.y - V0.y) - (p1.y - V0.y) * (V1.x - V0.x) > 0.0)
		{
			return false;
		}
		if ((p1.x - V1.x) * (V2.y - V1.y) - (p1.y - V1.y) * (V2.x - V1.x) > 0.0)
		{
			return false;
		}
		if ((p1.x - V2.x) * (V0.y - V2.y) - (p1.y - V2.y) * (V0.x - V2.x) > 0.0)
		{
			return false;
		}
		return true;
	}

	public bool ContainsCCW(Vector2D p1)
	{
		return ContainsCCW(ref p1);
	}

	public bool ContainsCW(ref Vector2D p1)
	{
		if ((p1.x - V0.x) * (V1.y - V0.y) - (p1.y - V0.y) * (V1.x - V0.x) < 0.0)
		{
			return false;
		}
		if ((p1.x - V1.x) * (V2.y - V1.y) - (p1.y - V1.y) * (V2.x - V1.x) < 0.0)
		{
			return false;
		}
		if ((p1.x - V2.x) * (V0.y - V2.y) - (p1.y - V2.y) * (V0.x - V2.x) < 0.0)
		{
			return false;
		}
		return true;
	}

	public bool ContainsCW(Vector2D p1)
	{
		return ContainsCW(ref p1);
	}

	public override string ToString()
	{
		return $"[V0: {V0.ToStringEx()} V1: {V1.ToStringEx()} V2: {V2.ToStringEx()}]";
	}
}
