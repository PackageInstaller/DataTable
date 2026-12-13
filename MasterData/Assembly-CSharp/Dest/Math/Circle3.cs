using System;

namespace Dest.Math;

public struct Circle3
{
	public Vector3D Center;

	public Vector3D Axis0;

	public Vector3D Axis1;

	public Vector3D Normal;

	public double Radius;

	public Circle3(ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, double _1)
	{
		Center = _1;
		Axis0 = _1;
		Axis1 = _1;
		Normal = _1.Cross(_1);
		Radius = _1;
	}

	public Circle3(Vector3D _1, Vector3D _1, Vector3D _1, double _1)
	{
		Center = _1;
		Axis0 = _1;
		Axis1 = _1;
		Normal = _1.Cross(_1);
		Radius = _1;
	}

	public Circle3(ref Vector3D _1, ref Vector3D _1, double _1)
	{
		Center = _1;
		Normal = _1;
		Vector3Dex.CreateOrthonormalBasis(out Axis0, out Axis1, ref Normal);
		Radius = _1;
	}

	public Circle3(Vector3D _1, Vector3D _1, double _1)
	{
		Center = _1;
		Normal = _1;
		Vector3Dex.CreateOrthonormalBasis(out Axis0, out Axis1, ref Normal);
		Radius = _1;
	}

	public static bool CreateCircumscribed(Vector3D _1, Vector3D _1, Vector3D _1, out Circle3 _1)
	{
		Vector3D vector3D = _1 - _1;
		Vector3D vector3D2 = _1 - _1;
		double num = vector3D.Dot(vector3D);
		double num2 = vector3D.Dot(vector3D2);
		double num3 = vector3D2.Dot(vector3D2);
		double num4 = num * num3 - num2 * num2;
		_1 = default;
		if (System.Math.Abs(num4) < 1E-05)
		{
			return false;
		}
		double num5 = 0.5 / num4;
		double num6 = num5 * num3 * (num - num2);
		double num7 = num5 * num * (num3 - num2);
		Vector3D vector3D3 = num6 * vector3D + num7 * vector3D2;
		_1.Center = _1 + vector3D3;
		_1.Radius = vector3D3.magnitude;
		_1.Normal = vector3D.UnitCross(vector3D2);
		if (System.Math.Abs(_1.Normal.x) >= System.Math.Abs(_1.Normal.y) && System.Math.Abs(_1.Normal.x) >= System.Math.Abs(_1.Normal.z))
		{
			_1.Axis0.x = 0.0 - _1.Normal.y;
			_1.Axis0.y = _1.Normal.x;
			_1.Axis0.z = 0.0;
		}
		else
		{
			_1.Axis0.x = 0.0;
			_1.Axis0.y = _1.Normal.z;
			_1.Axis0.z = 0.0 - _1.Normal.y;
		}
		_1.Axis0.Normalize();
		_1.Axis1 = _1.Normal.Cross(_1.Axis0);
		return true;
	}

	public static bool CreateInscribed(Vector3D _1, Vector3D _1, Vector3D _1, out Circle3 _1)
	{
		Vector3D vector3D = _1 - _1;
		Vector3D vector3D2 = _1 - _1;
		Vector3D vector3D3 = _1 - _1;
		_1.Normal = vector3D2.Cross(vector3D);
		Vector3D vector3D4 = _1.Normal.UnitCross(vector3D);
		Vector3D vector3D5 = _1.Normal.UnitCross(vector3D2);
		Vector3D vector3D6 = _1.Normal.UnitCross(vector3D3);
		double num = vector3D5.Dot(vector3D);
		if (System.Math.Abs(num) < 1E-05)
		{
			_1 = default;
			return false;
		}
		double num2 = vector3D6.Dot(vector3D2);
		if (System.Math.Abs(num2) < 1E-05)
		{
			_1 = default;
			return false;
		}
		double num3 = vector3D4.Dot(vector3D3);
		if (System.Math.Abs(num3) < 1E-05)
		{
			_1 = default;
			return false;
		}
		double num4 = 1.0 / num;
		double num5 = 1.0 / num2;
		double num6 = 1.0 / num3;
		_1.Radius = 1.0 / (num4 + num5 + num6);
		_1.Center = _1.Radius * (num4 * _1 + num5 * _1 + num6 * _1);
		_1.Normal.Normalize();
		_1.Axis0 = vector3D4;
		_1.Axis1 = _1.Normal.Cross(_1.Axis0);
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

	public Vector3D Eval(double _1)
	{
		return Center + Radius * (System.Math.Cos(_1) * Axis0 + System.Math.Sin(_1) * Axis1);
	}

	public Vector3D Eval(double _1, double _1)
	{
		return Center + _1 * (System.Math.Cos(_1) * Axis0 + System.Math.Sin(_1) * Axis1);
	}

	public double DistanceTo(Vector3D _1, bool _1 = true)
	{
		return Distance.Point3Circle3(ref _1, ref this, _1);
	}

	public Vector3D Project(Vector3D _1, bool _1 = true)
	{
		Distance.SqrPoint3Circle3(ref _1, ref this, out var _2, _1);
		return _2;
	}

	public override string ToString()
	{
		return $"[Center: {Center.ToStringEx()} Axis0: {Axis0.ToStringEx()} Axis1: {Axis1.ToStringEx()} Normal: {Normal.ToStringEx()} Radius: {Radius.ToString()}]";
	}
}
