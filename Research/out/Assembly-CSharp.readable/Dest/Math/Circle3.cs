using System;

namespace Dest.Math;

public struct Circle3
{
	public Vector3D Center;

	public Vector3D Axis0;

	public Vector3D Axis1;

	public Vector3D Normal;

	public double Radius;

	public Circle3(ref Vector3D p1, ref Vector3D p2, ref Vector3D p3, double p4)
	{
		Center = p1;
		Axis0 = p2;
		Axis1 = p3;
		Normal = p2.Cross(p3);
		Radius = p4;
	}

	public Circle3(Vector3D p1, Vector3D p2, Vector3D p3, double p4)
	{
		Center = p1;
		Axis0 = p2;
		Axis1 = p3;
		Normal = p2.Cross(p3);
		Radius = p4;
	}

	public Circle3(ref Vector3D p1, ref Vector3D p2, double p3)
	{
		Center = p1;
		Normal = p2;
		Vector3Dex.CreateOrthonormalBasis(out Axis0, out Axis1, ref Normal);
		Radius = p3;
	}

	public Circle3(Vector3D p1, Vector3D p2, double p3)
	{
		Center = p1;
		Normal = p2;
		Vector3Dex.CreateOrthonormalBasis(out Axis0, out Axis1, ref Normal);
		Radius = p3;
	}

	public static bool CreateCircumscribed(Vector3D p1, Vector3D p2, Vector3D p3, out Circle3 p4)
	{
		Vector3D vector3D = p1 - p3;
		Vector3D vector3D2 = p2 - p3;
		double num = vector3D.Dot(vector3D);
		double num2 = vector3D.Dot(vector3D2);
		double num3 = vector3D2.Dot(vector3D2);
		double num4 = num * num3 - num2 * num2;
		p4 = default;
		if (System.Math.Abs(num4) < 1E-05)
		{
			return false;
		}
		double num5 = 0.5 / num4;
		double num6 = num5 * num3 * (num - num2);
		double num7 = num5 * num * (num3 - num2);
		Vector3D vector3D3 = num6 * vector3D + num7 * vector3D2;
		p4.Center = p3 + vector3D3;
		p4.Radius = vector3D3.magnitude;
		p4.Normal = vector3D.UnitCross(vector3D2);
		if (System.Math.Abs(p4.Normal.x) >= System.Math.Abs(p4.Normal.y) && System.Math.Abs(p4.Normal.x) >= System.Math.Abs(p4.Normal.z))
		{
			p4.Axis0.x = 0.0 - p4.Normal.y;
			p4.Axis0.y = p4.Normal.x;
			p4.Axis0.z = 0.0;
		}
		else
		{
			p4.Axis0.x = 0.0;
			p4.Axis0.y = p4.Normal.z;
			p4.Axis0.z = 0.0 - p4.Normal.y;
		}
		p4.Axis0.Normalize();
		p4.Axis1 = p4.Normal.Cross(p4.Axis0);
		return true;
	}

	public static bool CreateInscribed(Vector3D p1, Vector3D p2, Vector3D p3, out Circle3 p4)
	{
		Vector3D p5 = p2 - p1;
		Vector3D vector3D = p3 - p2;
		Vector3D p6 = p1 - p3;
		p4.Normal = vector3D.Cross(p5);
		Vector3D vector3D2 = p4.Normal.UnitCross(p5);
		Vector3D p7 = p4.Normal.UnitCross(vector3D);
		Vector3D p8 = p4.Normal.UnitCross(p6);
		double num = p7.Dot(p5);
		if (System.Math.Abs(num) < 1E-05)
		{
			p4 = default;
			return false;
		}
		double num2 = p8.Dot(vector3D);
		if (System.Math.Abs(num2) < 1E-05)
		{
			p4 = default;
			return false;
		}
		double num3 = vector3D2.Dot(p6);
		if (System.Math.Abs(num3) < 1E-05)
		{
			p4 = default;
			return false;
		}
		double num4 = 1.0 / num;
		double num5 = 1.0 / num2;
		double num6 = 1.0 / num3;
		p4.Radius = 1.0 / (num4 + num5 + num6);
		p4.Center = p4.Radius * (num4 * p1 + num5 * p2 + num6 * p3);
		p4.Normal.Normalize();
		p4.Axis0 = vector3D2;
		p4.Axis1 = p4.Normal.Cross(p4.Axis0);
		return true;
	}

	public double CalcPerimeter()
	{
		return System.Math.PI * 2.0 * Radius;
	}

	public double CalcArea()
	{
		return System.Math.PI * Radius * Radius;
	}

	public Vector3D Eval(double p1)
	{
		return Center + Radius * (System.Math.Cos(p1) * Axis0 + System.Math.Sin(p1) * Axis1);
	}

	public Vector3D Eval(double p1, double p2)
	{
		return Center + p2 * (System.Math.Cos(p1) * Axis0 + System.Math.Sin(p1) * Axis1);
	}

	public double DistanceTo(Vector3D p1, bool p2 = true)
	{
		return Distance.Point3Circle3(ref p1, ref this, p2);
	}

	public Vector3D Project(Vector3D p1, bool p2 = true)
	{
		Distance.SqrPoint3Circle3(ref p1, ref this, out var p3, p2);
		return p3;
	}

	public override string ToString()
	{
		return $"[Center: {Center.ToStringEx()} Axis0: {Axis0.ToStringEx()} Axis1: {Axis1.ToStringEx()} Normal: {Normal.ToStringEx()} Radius: {Radius.ToString()}]";
	}
}
