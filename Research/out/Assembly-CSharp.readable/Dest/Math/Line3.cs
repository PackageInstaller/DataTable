using System;

namespace Dest.Math;

public struct Line3
{
	public Vector3D Center;

	public Vector3D Direction;

	public Line3(ref Vector3D p1, ref Vector3D p2)
	{
		Center = p1;
		Direction = p2;
	}

	public Line3(Vector3D p1, Vector3D p2)
	{
		Center = p1;
		Direction = p2;
	}

	public static Line3 CreateFromTwoPoints(ref Vector3D p1, ref Vector3D p2)
	{
		Line3 result = default;
		result.Center = p1;
		result.Direction = (p2 - p1).normalized;
		return result;
	}

	public static Line3 CreateFromTwoPoints(Vector3D p1, Vector3D p2)
	{
		Line3 result = default;
		result.Center = p1;
		result.Direction = (p2 - p1).normalized;
		return result;
	}

	public Vector3D Eval(double p1)
	{
		return Center + Direction * p1;
	}

	public double DistanceTo(Vector3D p1)
	{
		return Distance.Point3Line3(ref p1, ref this);
	}

	public Vector3D Project(Vector3D p1)
	{
		Distance.SqrPoint3Line3(ref p1, ref this, out var p2);
		return p2;
	}

	public double AngleBetweenTwoLines(Line3 p1, bool p2 = false)
	{
		double num = System.Math.Acos(Direction.Dot(p1.Direction));
		if (p2 && num > System.Math.PI / 2.0)
		{
			return System.Math.PI - num;
		}
		return num;
	}

	public override string ToString()
	{
		return $"[Origin: {Center.ToStringEx()} Direction: {Direction.ToStringEx()}]";
	}
}
