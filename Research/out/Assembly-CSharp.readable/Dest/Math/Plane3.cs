using System;

namespace Dest.Math;

public struct Plane3
{
	public Vector3D Normal;

	public double Constant;

	public Plane3(ref Vector3D p1, double p2)
	{
		Normal = p1;
		Constant = p2;
	}

	public Plane3(Vector3D p1, double p2)
	{
		Normal = p1;
		Constant = p2;
	}

	public Plane3(ref Vector3D p1, ref Vector3D p2)
	{
		Normal = p1;
		Constant = p1.Dot(p2);
	}

	public Plane3(Vector3D p1, Vector3D p2)
	{
		Normal = p1;
		Constant = p1.Dot(p2);
	}

	public Plane3(ref Vector3D p1, ref Vector3D p2, ref Vector3D p3)
	{
		Vector3D p4 = p2 - p1;
		Vector3D p5 = p3 - p1;
		Normal = p4.UnitCross(p5);
		Constant = Normal.Dot(p1);
	}

	public Plane3(Vector3D p1, Vector3D p2, Vector3D p3)
	{
		Vector3D p4 = p2 - p1;
		Vector3D p5 = p3 - p1;
		Normal = p4.UnitCross(p5);
		Constant = Normal.Dot(p1);
	}

	public Vector3D CalcOrigin()
	{
		return Normal * Constant;
	}

	public void CreateOrthonormalBasis(out Vector3D p1, out Vector3D p2, out Vector3D p3)
	{
		p3 = Normal;
		p1 = default;
		if (System.Math.Abs(p3.x) >= System.Math.Abs(p3.y))
		{
			double num = Mathex.InvSqrt(p3.x * p3.x + p3.z * p3.z);
			p1.x = p3.z * num;
			p1.y = 0.0;
			p1.z = (0.0 - p3.x) * num;
		}
		else
		{
			double num2 = Mathex.InvSqrt(p3.y * p3.y + p3.z * p3.z);
			p1.x = 0.0;
			p1.y = p3.z * num2;
			p1.z = (0.0 - p3.y) * num2;
		}
		p2 = Vector3D.Cross(p3, p1);
	}

	internal double SignedDistanceTo(ref Vector3D p1)
	{
		return Normal.Dot(p1) - Constant;
	}

	public double SignedDistanceTo(Vector3D p1)
	{
		return Normal.Dot(p1) - Constant;
	}

	public double DistanceTo(Vector3D p1)
	{
		return System.Math.Abs(Normal.Dot(p1) - Constant);
	}

	public int QuerySide(Vector3D p1, double p2 = 1E-05)
	{
		double num = Normal.Dot(p1) - Constant;
		if (num < 0.0 - p2)
		{
			return -1;
		}
		if (num > p2)
		{
			return 1;
		}
		return 0;
	}

	public bool QuerySideNegative(Vector3D p1, double p2 = 1E-05)
	{
		return Normal.Dot(p1) - Constant <= p2;
	}

	public bool QuerySidePositive(Vector3D p1, double p2 = 1E-05)
	{
		return Normal.Dot(p1) - Constant >= 0.0 - p2;
	}

	public int QuerySide(ref Box3 p1, double p2 = 1E-05)
	{
		double value = p1.Extents.x * Normal.Dot(p1.Axis0);
		double value2 = p1.Extents.y * Normal.Dot(p1.Axis1);
		double value3 = p1.Extents.z * Normal.Dot(p1.Axis2);
		double num = System.Math.Abs(value) + System.Math.Abs(value2) + System.Math.Abs(value3);
		double num2 = Normal.Dot(p1.Center) - Constant;
		if (!(num2 < 0.0 - num + p2))
		{
			if (!(num2 > num - p2))
			{
				return 0;
			}
			return 1;
		}
		return -1;
	}

	public bool QuerySideNegative(ref Box3 p1, double p2 = 1E-05)
	{
		double value = p1.Extents.x * Normal.Dot(p1.Axis0);
		double value2 = p1.Extents.y * Normal.Dot(p1.Axis1);
		double value3 = p1.Extents.z * Normal.Dot(p1.Axis2);
		double num = System.Math.Abs(value) + System.Math.Abs(value2) + System.Math.Abs(value3);
		return Normal.Dot(p1.Center) - Constant <= 0.0 - num + p2;
	}

	public bool QuerySidePositive(ref Box3 p1, double p2 = 1E-05)
	{
		double value = p1.Extents.x * Normal.Dot(p1.Axis0);
		double value2 = p1.Extents.y * Normal.Dot(p1.Axis1);
		double value3 = p1.Extents.z * Normal.Dot(p1.Axis2);
		double num = System.Math.Abs(value) + System.Math.Abs(value2) + System.Math.Abs(value3);
		return Normal.Dot(p1.Center) - Constant >= num - p2;
	}

	public int QuerySide(ref AAB3 p1, double p2 = 1E-05)
	{
		Vector3D p3 = default;
		Vector3D p4 = default;
		if (Normal.x >= 0.0)
		{
			p3.x = p1.Min.x;
			p4.x = p1.Max.x;
		}
		else
		{
			p3.x = p1.Max.x;
			p4.x = p1.Min.x;
		}
		if (Normal.y >= 0.0)
		{
			p3.y = p1.Min.y;
			p4.y = p1.Max.y;
		}
		else
		{
			p3.y = p1.Max.y;
			p4.y = p1.Min.y;
		}
		if (Normal.z >= 0.0)
		{
			p3.z = p1.Min.z;
			p4.z = p1.Max.z;
		}
		else
		{
			p3.z = p1.Max.z;
			p4.z = p1.Min.z;
		}
		if (Normal.Dot(p3) - Constant > 0.0 - p2)
		{
			return 1;
		}
		if (Normal.Dot(p4) - Constant < p2)
		{
			return -1;
		}
		return 0;
	}

	public bool QuerySideNegative(ref AAB3 p1, double p2 = 1E-05)
	{
		Vector3D p3 = default;
		if (Normal.x >= 0.0)
		{
			p3.x = p1.Max.x;
		}
		else
		{
			p3.x = p1.Min.x;
		}
		if (Normal.y >= 0.0)
		{
			p3.y = p1.Max.y;
		}
		else
		{
			p3.y = p1.Min.y;
		}
		if (Normal.z >= 0.0)
		{
			p3.z = p1.Max.z;
		}
		else
		{
			p3.z = p1.Min.z;
		}
		return Normal.Dot(p3) - Constant <= p2;
	}

	public bool QuerySidePositive(ref AAB3 p1, double p2 = 1E-05)
	{
		Vector3D p3 = default;
		if (Normal.x >= 0.0)
		{
			p3.x = p1.Min.x;
		}
		else
		{
			p3.x = p1.Max.x;
		}
		if (Normal.y >= 0.0)
		{
			p3.y = p1.Min.y;
		}
		else
		{
			p3.y = p1.Max.y;
		}
		if (Normal.z >= 0.0)
		{
			p3.z = p1.Min.z;
		}
		else
		{
			p3.z = p1.Max.z;
		}
		return Normal.Dot(p3) - Constant >= 0.0 - p2;
	}

	public int QuerySide(ref Sphere3 p1, double p2 = 1E-05)
	{
		double num = Normal.Dot(p1.Center) - Constant;
		if (!(num > p1.Radius - p2))
		{
			if (!(num < 0.0 - p1.Radius + p2))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public bool QuerySideNegative(ref Sphere3 p1, double p2 = 1E-05)
	{
		return Normal.Dot(p1.Center) - Constant <= 0.0 - p1.Radius + p2;
	}

	public bool QuerySidePositive(ref Sphere3 p1, double p2 = 1E-05)
	{
		return Normal.Dot(p1.Center) - Constant >= p1.Radius - p2;
	}

	public Vector3D Project(Vector3D p1)
	{
		Distance.SqrPoint3Plane3(ref p1, ref this, out var p2);
		return p2;
	}

	public Vector3D ProjectVector(Vector3D p1)
	{
		return p1 - Normal.Dot(p1) * Normal;
	}

	public double AngleBetweenPlaneNormalAndLine(Line3 p1)
	{
		double num = Normal.Dot(p1.Direction);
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

	public double AngleBetweenPlaneNormalAndLine(Vector3D p1)
	{
		Vector3Dex.Normalize(ref p1);
		double num = Normal.Dot(p1);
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

	public double AngleBetweenPlaneAndLine(Line3 p1)
	{
		double num = Normal.Dot(p1.Direction);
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

	public double AngleBetweenPlaneAndLine(Vector3D p1)
	{
		Vector3Dex.Normalize(ref p1);
		double num = Normal.Dot(p1);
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

	public double AngleBetweenTwoPlanes(Plane3 p1)
	{
		double num = Normal.Dot(p1.Normal);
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
