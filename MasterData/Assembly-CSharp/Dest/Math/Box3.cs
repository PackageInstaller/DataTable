using System.Collections.Generic;

namespace Dest.Math;

public struct Box3
{
	public Vector3D Center;

	public Vector3D Axis0;

	public Vector3D Axis1;

	public Vector3D Axis2;

	public Vector3D Extents;

	public Box3(ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, ref Vector3D _1)
	{
		Center = _1;
		Axis0 = _1;
		Axis1 = _1;
		Axis2 = _1;
		Extents = _1;
	}

	public Box3(Vector3D _1, Vector3D _1, Vector3D _1, Vector3D _1, Vector3D _1)
	{
		Center = _1;
		Axis0 = _1;
		Axis1 = _1;
		Axis2 = _1;
		Extents = _1;
	}

	public Box3(ref AAB3 _1)
	{
		_1.CalcCenterExtents(out Center, out Extents);
		Axis0 = Vector3Dex.UnitX;
		Axis1 = Vector3Dex.UnitY;
		Axis2 = Vector3Dex.UnitZ;
	}

	public Box3(AAB3 _1)
	{
		_1.CalcCenterExtents(out Center, out Extents);
		Axis0 = Vector3Dex.UnitX;
		Axis1 = Vector3Dex.UnitY;
		Axis2 = Vector3Dex.UnitZ;
	}

	public static Box3 CreateFromPoints(IList<Vector3D> _1)
	{
		int count = _1.Count;
		if (count == 0)
		{
			return default;
		}
		Box3 result = Approximation.GaussPointsFit3(_1);
		Vector3D vector3D = _1.get_Item(0) - result.Center;
		Vector3D vector3D2 = new Vector3D(vector3D.Dot(result.Axis0), vector3D.Dot(result.Axis1), vector3D.Dot(result.Axis2));
		Vector3D vector3D3 = vector3D2;
		for (int i = 1; i < count; i++)
		{
			vector3D = _1.get_Item(i) - result.Center;
			for (int j = 0; j < 3; j++)
			{
				double num = vector3D.Dot(result.GetAxis(j));
				if (num < vector3D2[j])
				{
					vector3D2[j] = num;
				}
				else if (num > vector3D3[j])
				{
					vector3D3[j] = num;
				}
			}
		}
		result.Center += 0.5 * (vector3D2[0] + vector3D3[0]) * result.Axis0 + 0.5 * (vector3D2[1] + vector3D3[1]) * result.Axis1 + 0.5 * (vector3D2[2] + vector3D3[2]) * result.Axis2;
		result.Extents.x = 0.5 * (vector3D3[0] - vector3D2[0]);
		result.Extents.y = 0.5 * (vector3D3[1] - vector3D2[1]);
		result.Extents.z = 0.5 * (vector3D3[2] - vector3D2[2]);
		return result;
	}

	public Vector3D GetAxis(int _1)
	{
		return _1 switch
		{
			0 => Axis0, 
			1 => Axis1, 
			2 => Axis2, 
			_ => Vector3Dex.Zero, 
		};
	}

	public void CalcVertices(out Vector3D _1, out Vector3D _1, out Vector3D _1, out Vector3D _1, out Vector3D _1, out Vector3D _1, out Vector3D _1, out Vector3D _1)
	{
		Vector3D vector3D = Extents.x * Axis0;
		Vector3D vector3D2 = Extents.y * Axis1;
		Vector3D vector3D3 = Extents.z * Axis2;
		_1 = Center - vector3D - vector3D2 - vector3D3;
		_1 = Center + vector3D - vector3D2 - vector3D3;
		_1 = Center + vector3D + vector3D2 - vector3D3;
		_1 = Center - vector3D + vector3D2 - vector3D3;
		_1 = Center - vector3D - vector3D2 + vector3D3;
		_1 = Center + vector3D - vector3D2 + vector3D3;
		_1 = Center + vector3D + vector3D2 + vector3D3;
		_1 = Center - vector3D + vector3D2 + vector3D3;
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

	public void CalcVertices(Vector3D[] _1)
	{
		Vector3D vector3D = Extents.x * Axis0;
		Vector3D vector3D2 = Extents.y * Axis1;
		Vector3D vector3D3 = Extents.z * Axis2;
		_1[0] = Center - vector3D - vector3D2 - vector3D3;
		_1[1] = Center + vector3D - vector3D2 - vector3D3;
		_1[2] = Center + vector3D + vector3D2 - vector3D3;
		_1[3] = Center - vector3D + vector3D2 - vector3D3;
		_1[4] = Center - vector3D - vector3D2 + vector3D3;
		_1[5] = Center + vector3D - vector3D2 + vector3D3;
		_1[6] = Center + vector3D + vector3D2 + vector3D3;
		_1[7] = Center - vector3D + vector3D2 + vector3D3;
	}

	public double CalcVolume()
	{
		return 8.0 * Extents.x * Extents.y * Extents.z;
	}

	public double DistanceTo(Vector3D _1)
	{
		return Distance.Point3Box3(ref _1, ref this);
	}

	public Vector3D Project(Vector3D _1)
	{
		Distance.SqrPoint3Box3(ref _1, ref this, out var _2);
		return _2;
	}

	public bool Contains(ref Vector3D _1)
	{
		Vector3D vector3D = new Vector3D
		{
			x = _1.x - Center.x,
			y = _1.y - Center.y,
			z = _1.z - Center.z
		};
		double num = vector3D.Dot(Axis0);
		if (num < 0.0 - Extents.x)
		{
			return false;
		}
		if (num > Extents.x)
		{
			return false;
		}
		num = vector3D.Dot(Axis1);
		if (num < 0.0 - Extents.y)
		{
			return false;
		}
		if (num > Extents.y)
		{
			return false;
		}
		num = vector3D.Dot(Axis2);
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

	public bool Contains(Vector3D _1)
	{
		return Contains(ref _1);
	}

	public void Include(ref Box3 _1)
	{
		Box3 box = new Box3
		{
			Center = 0.5 * (Center + _1.Center)
		};
		Matrix4X4ex.CreateRotationFromColumns(ref Axis0, ref Axis1, ref Axis2, out var _2);
		Matrix4X4ex.RotationMatrixToQuaternion(ref _2, out var _3);
		Matrix4X4ex.CreateRotationFromColumns(ref _1.Axis0, ref _1.Axis1, ref _1.Axis2, out var _4);
		Matrix4X4ex.RotationMatrixToQuaternion(ref _4, out var _5);
		if (Quaternion.Dot(_3, _5) < 0.0)
		{
			_5.x = 0.0 - _5.x;
			_5.y = 0.0 - _5.y;
			_5.z = 0.0 - _5.z;
			_5.w = 0.0 - _5.w;
		}
		Quaternion _6 = new Quaternion
		{
			x = _3.x + _5.x,
			y = _3.x + _5.y,
			z = _3.x + _5.z,
			w = _3.x + _5.w
		};
		double num = Mathex.InvSqrt(Quaternion.Dot(_6, _6));
		_6.x *= num;
		_6.y *= num;
		_6.z *= num;
		_6.w *= num;
		Matrix4X4ex.QuaternionToRotationMatrix(ref _6, out var _7);
		box.Axis0 = _7.GetColumn(0);
		box.Axis1 = _7.GetColumn(1);
		box.Axis2 = _7.GetColumn(2);
		Vector3D zero = Vector3Dex.Zero;
		Vector3D zero2 = Vector3Dex.Zero;
		Vector3D[] array = CalcVertices();
		for (int i = 0; i < 8; i++)
		{
			Vector3D vector3D = array[i] - box.Center;
			for (int j = 0; j < 3; j++)
			{
				double num2 = vector3D.Dot(box.GetAxis(j));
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
		_1.CalcVertices(out array[0], out array[1], out array[2], out array[3], out array[4], out array[5], out array[6], out array[7]);
		for (int i = 0; i < 8; i++)
		{
			Vector3D vector3D = array[i] - box.Center;
			for (int j = 0; j < 3; j++)
			{
				double num2 = vector3D.Dot(box.GetAxis(j));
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

	public void Include(Box3 _1)
	{
		Include(ref _1);
	}

	public override string ToString()
	{
		return $"[Center: {Center.ToStringEx()} Axis0: {Axis0.ToStringEx()} Axis1: {Axis1.ToStringEx()} Axis2: {Axis2.ToStringEx()} Extents: {Extents.ToStringEx()}]";
	}
}
