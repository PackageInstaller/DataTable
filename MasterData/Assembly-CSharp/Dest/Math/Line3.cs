using System;

namespace Dest.Math;

public struct Line3
{
	public Vector3D Center;

	public Vector3D Direction;

	public Line3(ref Vector3D _1, ref Vector3D _1)
	{
		Center = _1;
		Direction = _1;
	}

	public Line3(Vector3D _1, Vector3D _1)
	{
		Center = _1;
		Direction = _1;
	}

	public static Line3 CreateFromTwoPoints(ref Vector3D _1, ref Vector3D _1)
	{
		Line3 result = default;
		result.Center = _1;
		result.Direction = (_1 - _1).normalized;
		return result;
	}

	public static Line3 CreateFromTwoPoints(Vector3D _1, Vector3D _1)
	{
		Line3 result = default;
		result.Center = _1;
		result.Direction = (_1 - _1).normalized;
		return result;
	}

	public Vector3D Eval(double _1)
	{
		return Center + Direction * _1;
	}

	public double DistanceTo(Vector3D _1)
	{
		return Distance.Point3Line3(ref _1, ref this);
	}

	public Vector3D Project(Vector3D _1)
	{
		Distance.SqrPoint3Line3(ref _1, ref this, out var _2);
		return _2;
	}

	public double AngleBetweenTwoLines(Line3 _1, bool _1 = false)
	{
		double num = System.Math.Acos(Direction.Dot(_1.Direction));
		if (_1 && num > System.Math.PI / 2.0)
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
