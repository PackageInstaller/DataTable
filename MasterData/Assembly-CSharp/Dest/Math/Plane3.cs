using System;

namespace Dest.Math;

public struct Plane3
{
	public Vector3D Normal;

	public double Constant;

	public Plane3(ref Vector3D _1, double _1)
	{
		Normal = _1;
		Constant = _1;
	}

	public Plane3(Vector3D _1, double _1)
	{
		Normal = _1;
		Constant = _1;
	}

	public Plane3(ref Vector3D _1, ref Vector3D _1)
	{
		Normal = _1;
		Constant = _1.Dot(_1);
	}

	public Plane3(Vector3D _1, Vector3D _1)
	{
		Normal = _1;
		Constant = _1.Dot(_1);
	}

	public Plane3(ref Vector3D _1, ref Vector3D _1, ref Vector3D _1)
	{
		Vector3D vector3D = _1 - _1;
		Vector3D vector3D2 = _1 - _1;
		Normal = vector3D.UnitCross(vector3D2);
		Constant = Normal.Dot(_1);
	}

	public Plane3(Vector3D _1, Vector3D _1, Vector3D _1)
	{
		Vector3D vector3D = _1 - _1;
		Vector3D vector3D2 = _1 - _1;
		Normal = vector3D.UnitCross(vector3D2);
		Constant = Normal.Dot(_1);
	}

	public Vector3D CalcOrigin()
	{
		return Normal * Constant;
	}

	public void CreateOrthonormalBasis(out Vector3D _1, out Vector3D _1, out Vector3D _1)
	{
		_1 = Normal;
		_1 = default;
		if (System.Math.Abs(_1.x) >= System.Math.Abs(_1.y))
		{
			double num = Mathex.InvSqrt(_1.x * _1.x + _1.z * _1.z);
			_1.x = _1.z * num;
			_1.y = 0.0;
			_1.z = (0.0 - _1.x) * num;
		}
		else
		{
			double num2 = Mathex.InvSqrt(_1.y * _1.y + _1.z * _1.z);
			_1.x = 0.0;
			_1.y = _1.z * num2;
			_1.z = (0.0 - _1.y) * num2;
		}
		_1 = Vector3D.Cross(_1, _1);
	}

	internal double SignedDistanceTo(ref Vector3D _1)
	{
		return Normal.Dot(_1) - Constant;
	}

	public double SignedDistanceTo(Vector3D _1)
	{
		return Normal.Dot(_1) - Constant;
	}

	public double DistanceTo(Vector3D _1)
	{
		return System.Math.Abs(Normal.Dot(_1) - Constant);
	}

	public int QuerySide(Vector3D _1, double _1 = 1E-05)
	{
		double num = Normal.Dot(_1) - Constant;
		if (num < 0.0 - _1)
		{
			return -1;
		}
		if (num > _1)
		{
			return 1;
		}
		return 0;
	}

	public bool QuerySideNegative(Vector3D _1, double _1 = 1E-05)
	{
		return Normal.Dot(_1) - Constant <= _1;
	}

	public bool QuerySidePositive(Vector3D _1, double _1 = 1E-05)
	{
		return Normal.Dot(_1) - Constant >= 0.0 - _1;
	}

	public int QuerySide(ref Box3 _1, double _1 = 1E-05)
	{
		double value = _1.Extents.x * Normal.Dot(_1.Axis0);
		double value2 = _1.Extents.y * Normal.Dot(_1.Axis1);
		double value3 = _1.Extents.z * Normal.Dot(_1.Axis2);
		double num = System.Math.Abs(value) + System.Math.Abs(value2) + System.Math.Abs(value3);
		double num2 = Normal.Dot(_1.Center) - Constant;
		if (!(num2 < 0.0 - num + _1))
		{
			if (!(num2 > num - _1))
			{
				return 0;
			}
			return 1;
		}
		return -1;
	}

	public bool QuerySideNegative(ref Box3 _1, double _1 = 1E-05)
	{
		double value = _1.Extents.x * Normal.Dot(_1.Axis0);
		double value2 = _1.Extents.y * Normal.Dot(_1.Axis1);
		double value3 = _1.Extents.z * Normal.Dot(_1.Axis2);
		double num = System.Math.Abs(value) + System.Math.Abs(value2) + System.Math.Abs(value3);
		return Normal.Dot(_1.Center) - Constant <= 0.0 - num + _1;
	}

	public bool QuerySidePositive(ref Box3 _1, double _1 = 1E-05)
	{
		double value = _1.Extents.x * Normal.Dot(_1.Axis0);
		double value2 = _1.Extents.y * Normal.Dot(_1.Axis1);
		double value3 = _1.Extents.z * Normal.Dot(_1.Axis2);
		double num = System.Math.Abs(value) + System.Math.Abs(value2) + System.Math.Abs(value3);
		return Normal.Dot(_1.Center) - Constant >= num - _1;
	}

	public int QuerySide(ref AAB3 _1, double _1 = 1E-05)
	{
		Vector3D vector3D = default;
		Vector3D vector3D2 = default;
		if (Normal.x >= 0.0)
		{
			vector3D.x = _1.Min.x;
			vector3D2.x = _1.Max.x;
		}
		else
		{
			vector3D.x = _1.Max.x;
			vector3D2.x = _1.Min.x;
		}
		if (Normal.y >= 0.0)
		{
			vector3D.y = _1.Min.y;
			vector3D2.y = _1.Max.y;
		}
		else
		{
			vector3D.y = _1.Max.y;
			vector3D2.y = _1.Min.y;
		}
		if (Normal.z >= 0.0)
		{
			vector3D.z = _1.Min.z;
			vector3D2.z = _1.Max.z;
		}
		else
		{
			vector3D.z = _1.Max.z;
			vector3D2.z = _1.Min.z;
		}
		if (Normal.Dot(vector3D) - Constant > 0.0 - _1)
		{
			return 1;
		}
		if (Normal.Dot(vector3D2) - Constant < _1)
		{
			return -1;
		}
		return 0;
	}

	public bool QuerySideNegative(ref AAB3 _1, double _1 = 1E-05)
	{
		Vector3D vector3D = default;
		if (Normal.x >= 0.0)
		{
			vector3D.x = _1.Max.x;
		}
		else
		{
			vector3D.x = _1.Min.x;
		}
		if (Normal.y >= 0.0)
		{
			vector3D.y = _1.Max.y;
		}
		else
		{
			vector3D.y = _1.Min.y;
		}
		if (Normal.z >= 0.0)
		{
			vector3D.z = _1.Max.z;
		}
		else
		{
			vector3D.z = _1.Min.z;
		}
		return Normal.Dot(vector3D) - Constant <= _1;
	}

	public bool QuerySidePositive(ref AAB3 _1, double _1 = 1E-05)
	{
		Vector3D vector3D = default;
		if (Normal.x >= 0.0)
		{
			vector3D.x = _1.Min.x;
		}
		else
		{
			vector3D.x = _1.Max.x;
		}
		if (Normal.y >= 0.0)
		{
			vector3D.y = _1.Min.y;
		}
		else
		{
			vector3D.y = _1.Max.y;
		}
		if (Normal.z >= 0.0)
		{
			vector3D.z = _1.Min.z;
		}
		else
		{
			vector3D.z = _1.Max.z;
		}
		return Normal.Dot(vector3D) - Constant >= 0.0 - _1;
	}

	public int QuerySide(ref Sphere3 _1, double _1 = 1E-05)
	{
		double num = Normal.Dot(_1.Center) - Constant;
		if (!(num > _1.Radius - _1))
		{
			if (!(num < 0.0 - _1.Radius + _1))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public bool QuerySideNegative(ref Sphere3 _1, double _1 = 1E-05)
	{
		return Normal.Dot(_1.Center) - Constant <= 0.0 - _1.Radius + _1;
	}

	public bool QuerySidePositive(ref Sphere3 _1, double _1 = 1E-05)
	{
		return Normal.Dot(_1.Center) - Constant >= _1.Radius - _1;
	}

	public Vector3D Project(Vector3D _1)
	{
		Distance.SqrPoint3Plane3(ref _1, ref this, out var _2);
		return _2;
	}

	public Vector3D ProjectVector(Vector3D _1)
	{
		return _1 - Normal.Dot(_1) * Normal;
	}

	public double AngleBetweenPlaneNormalAndLine(Line3 _1)
	{
		double num = Normal.Dot(_1.Direction);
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

	public double AngleBetweenPlaneNormalAndLine(Vector3D _1)
	{
		Vector3Dex.Normalize(ref _1);
		double num = Normal.Dot(_1);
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

	public double AngleBetweenPlaneAndLine(Line3 _1)
	{
		double num = Normal.Dot(_1.Direction);
		if (num > 1.0)
		{
			num = 1.0;
		}
		else if (num < -1.0)
		{
			num = -1.0;
		}
		return System.Math.PI / 2.0 - System.Math.Acos(num);
	}

	public double AngleBetweenPlaneAndLine(Vector3D _1)
	{
		Vector3Dex.Normalize(ref _1);
		double num = Normal.Dot(_1);
		if (num > 1.0)
		{
			num = 1.0;
		}
		else if (num < -1.0)
		{
			num = -1.0;
		}
		return System.Math.PI / 2.0 - System.Math.Acos(num);
	}

	public double AngleBetweenTwoPlanes(Plane3 _1)
	{
		double num = Normal.Dot(_1.Normal);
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

	public override string ToString()
	{
		return $"[Normal: {Normal.ToStringEx()} Constant: {Constant.ToString()}]";
	}
}
