using System.Collections.Generic;

namespace Dest.Math;

public struct Box3
{
	public Vector3D Center;

	public Vector3D Axis0;

	public Vector3D Axis1;

	public Vector3D Axis2;

	public Vector3D Extents;

	public Box3(ref Vector3D p1, ref Vector3D p2, ref Vector3D p3, ref Vector3D p4, ref Vector3D p5)
	{
		Center = p1;
		Axis0 = p2;
		Axis1 = p3;
		Axis2 = p4;
		Extents = p5;
	}

	public Box3(Vector3D p1, Vector3D p2, Vector3D p3, Vector3D p4, Vector3D p5)
	{
		Center = p1;
		Axis0 = p2;
		Axis1 = p3;
		Axis2 = p4;
		Extents = p5;
	}

	public Box3(ref AAB3 p1)
	{
		p1.CalcCenterExtents(out Center, out Extents);
		Axis0 = Vector3Dex.UnitX;
		Axis1 = Vector3Dex.UnitY;
		Axis2 = Vector3Dex.UnitZ;
	}

	public Box3(AAB3 p1)
	{
		p1.CalcCenterExtents(out Center, out Extents);
		Axis0 = Vector3Dex.UnitX;
		Axis1 = Vector3Dex.UnitY;
		Axis2 = Vector3Dex.UnitZ;
	}

	public static Box3 CreateFromPoints(IList<Vector3D> p1)
	{
		int count = p1.Count;
		if (count == 0)
		{
			return default;
		}
		Box3 result = Approximation.GaussPointsFit3(p1);
		Vector3D p2 = p1.get_Item(0) - result.Center;
		Vector3D vector3D = new Vector3D(p2.Dot(result.Axis0), p2.Dot(result.Axis1), p2.Dot(result.Axis2));
		Vector3D vector3D2 = vector3D;
		for (int i = 1; i < count; i++)
		{
			p2 = p1.get_Item(i) - result.Center;
			for (int j = 0; j < 3; j++)
			{
				double num = p2.Dot(result.GetAxis(j));
				if (num < vector3D[j])
				{
					vector3D[j] = num;
				}
				else if (num > vector3D2[j])
				{
					vector3D2[j] = num;
				}
			}
		}
		result.Center += 0.5 * (vector3D[0] + vector3D2[0]) * result.Axis0 + 0.5 * (vector3D[1] + vector3D2[1]) * result.Axis1 + 0.5 * (vector3D[2] + vector3D2[2]) * result.Axis2;
		result.Extents.x = 0.5 * (vector3D2[0] - vector3D[0]);
		result.Extents.y = 0.5 * (vector3D2[1] - vector3D[1]);
		result.Extents.z = 0.5 * (vector3D2[2] - vector3D[2]);
		return result;
	}

	public Vector3D GetAxis(int p1)
	{
		return p1 switch
		{
			0 => Axis0, 
			1 => Axis1, 
			2 => Axis2, 
			_ => Vector3Dex.Zero, 
		};
	}

	public void CalcVertices(out Vector3D p1, out Vector3D p2, out Vector3D p3, out Vector3D p4, out Vector3D p5, out Vector3D p6, out Vector3D p7, out Vector3D p8)
	{
		Vector3D vector3D = Extents.x * Axis0;
		Vector3D vector3D2 = Extents.y * Axis1;
		Vector3D vector3D3 = Extents.z * Axis2;
		p1 = Center - vector3D - vector3D2 - vector3D3;
		p2 = Center + vector3D - vector3D2 - vector3D3;
		p3 = Center + vector3D + vector3D2 - vector3D3;
		p4 = Center - vector3D + vector3D2 - vector3D3;
		p5 = Center - vector3D - vector3D2 + vector3D3;
		p6 = Center + vector3D - vector3D2 + vector3D3;
		p7 = Center + vector3D + vector3D2 + vector3D3;
		p8 = Center - vector3D + vector3D2 + vector3D3;
	}

	public Vector3D[] CalcVertices()
	{
		Vector3D vector3D = Extents.x * Axis0;
		Vector3D vector3D2 = Extents.y * Axis1;
		Vector3D vector3D3 = Extents.z * Axis2;
		return new Vector3D[8]
		{
			Center - vector3D - vector3D2 - vector3D3,
			Center + vector3D - vector3D2 - vector3D3,
			Center + vector3D + vector3D2 - vector3D3,
			Center - vector3D + vector3D2 - vector3D3,
			Center - vector3D - vector3D2 + vector3D3,
			Center + vector3D - vector3D2 + vector3D3,
			Center + vector3D + vector3D2 + vector3D3,
			Center - vector3D + vector3D2 + vector3D3
		};
	}

	public void CalcVertices(Vector3D[] p1)
	{
		Vector3D vector3D = Extents.x * Axis0;
		Vector3D vector3D2 = Extents.y * Axis1;
		Vector3D vector3D3 = Extents.z * Axis2;
		p1[0] = Center - vector3D - vector3D2 - vector3D3;
		p1[1] = Center + vector3D - vector3D2 - vector3D3;
		p1[2] = Center + vector3D + vector3D2 - vector3D3;
		p1[3] = Center - vector3D + vector3D2 - vector3D3;
		p1[4] = Center - vector3D - vector3D2 + vector3D3;
		p1[5] = Center + vector3D - vector3D2 + vector3D3;
		p1[6] = Center + vector3D + vector3D2 + vector3D3;
		p1[7] = Center - vector3D + vector3D2 + vector3D3;
	}

	public double CalcVolume()
	{
		return 8.0 * Extents.x * Extents.y * Extents.z;
	}

	public double DistanceTo(Vector3D p1)
	{
		return Distance.Point3Box3(ref p1, ref this);
	}

	public Vector3D Project(Vector3D p1)
	{
		Distance.SqrPoint3Box3(ref p1, ref this, out var p2);
		return p2;
	}

	public bool Contains(ref Vector3D p1)
	{
		Vector3D p2 = new Vector3D
		{
			x = p1.x - Center.x,
			y = p1.y - Center.y,
			z = p1.z - Center.z
		};
		double num = p2.Dot(Axis0);
		if (num < 0.0 - Extents.x)
		{
			return false;
		}
		if (num > Extents.x)
		{
			return false;
		}
		num = p2.Dot(Axis1);
		if (num < 0.0 - Extents.y)
		{
			return false;
		}
		if (num > Extents.y)
		{
			return false;
		}
		num = p2.Dot(Axis2);
		if (num < 0.0 - Extents.z)
		{
			return false;
		}
		if (num > Extents.z)
		{
			return false;
		}
		return true;
	}

	public bool Contains(Vector3D p1)
	{
		return Contains(ref p1);
	}

	public void Include(ref Box3 p1)
	{
		Box3 box = new Box3
		{
			Center = 0.5 * (Center + p1.Center)
		};
		Matrix4X4ex.CreateRotationFromColumns(ref Axis0, ref Axis1, ref Axis2, out var p2);
		Matrix4X4ex.RotationMatrixToQuaternion(ref p2, out var p3);
		Matrix4X4ex.CreateRotationFromColumns(ref p1.Axis0, ref p1.Axis1, ref p1.Axis2, out var p4);
		Matrix4X4ex.RotationMatrixToQuaternion(ref p4, out var p5);
		if (Quaternion.Dot(p3, p5) < 0.0)
		{
			p5.x = 0.0 - p5.x;
			p5.y = 0.0 - p5.y;
			p5.z = 0.0 - p5.z;
			p5.w = 0.0 - p5.w;
		}
		Quaternion p6 = new Quaternion
		{
			x = p3.x + p5.x,
			y = p3.x + p5.y,
			z = p3.x + p5.z,
			w = p3.x + p5.w
		};
		double num = Mathex.InvSqrt(Quaternion.Dot(p6, p6));
		p6.x *= num;
		p6.y *= num;
		p6.z *= num;
		p6.w *= num;
		Matrix4X4ex.QuaternionToRotationMatrix(ref p6, out var p7);
		box.Axis0 = p7.GetColumn(0);
		box.Axis1 = p7.GetColumn(1);
		box.Axis2 = p7.GetColumn(2);
		Vector3D zero = Vector3Dex.Zero;
		Vector3D zero2 = Vector3Dex.Zero;
		Vector3D[] array = CalcVertices();
		for (int i = 0; i < 8; i++)
		{
			Vector3D p8 = array[i] - box.Center;
			for (int j = 0; j < 3; j++)
			{
				double num2 = p8.Dot(box.GetAxis(j));
				if (num2 > zero2[j])
				{
					zero2[j] = num2;
				}
				else if (num2 < zero[j])
				{
					zero[j] = num2;
				}
			}
		}
		p1.CalcVertices(out array[0], out array[1], out array[2], out array[3], out array[4], out array[5], out array[6], out array[7]);
		for (int i = 0; i < 8; i++)
		{
			Vector3D p8 = array[i] - box.Center;
			for (int j = 0; j < 3; j++)
			{
				double num2 = p8.Dot(box.GetAxis(j));
				if (num2 > zero2[j])
				{
					zero2[j] = num2;
				}
				else if (num2 < zero[j])
				{
					zero[j] = num2;
				}
			}
		}
		for (int j = 0; j < 3; j++)
		{
			box.Center += 0.5 * (zero2[j] + zero[j]) * box.GetAxis(j);
			box.Extents[j] = 0.5 * (zero2[j] - zero[j]);
		}
		this = box;
	}

	public void Include(Box3 p1)
	{
		Include(ref p1);
	}

	public override string ToString()
	{
		return $"[Center: {Center.ToStringEx()} Axis0: {Axis0.ToStringEx()} Axis1: {Axis1.ToStringEx()} Axis2: {Axis2.ToStringEx()} Extents: {Extents.ToStringEx()}]";
	}
}
