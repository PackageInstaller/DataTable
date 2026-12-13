namespace Dest.Math;

public struct Rectangle3
{
	public Vector3D Center;

	public Vector3D Axis0;

	public Vector3D Axis1;

	public Vector3D Normal;

	public Vector2D Extents;

	public Rectangle3(ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, ref Vector2D _1)
	{
		Center = _1;
		Axis0 = _1;
		Axis1 = _1;
		Normal = _1.Cross(_1);
		Extents = _1;
	}

	public Rectangle3(Vector3D _1, Vector3D _1, Vector3D _1, Vector2D _1)
	{
		Center = _1;
		Axis0 = _1;
		Axis1 = _1;
		Normal = _1.Cross(_1);
		Extents = _1;
	}

	public static Rectangle3 CreateFromCCWPoints(Vector3D _1, Vector3D _1, Vector3D _1, Vector3D _1)
	{
		Vector3D _2 = _1 - _1;
		Vector3D _3 = _1 - _1;
		return new Rectangle3
		{
			Center = (_1 + _1) * 0.5,
			Extents = 
			{
				x = Vector3Dex.Normalize(ref _2) * 0.5,
				y = Vector3Dex.Normalize(ref _3) * 0.5
			},
			Axis0 = _2,
			Axis1 = _3,
			Normal = _2.Cross(_3)
		};
	}

	public static Rectangle3 CreateFromCWPoints(Vector3D _1, Vector3D _1, Vector3D _1, Vector3D _1)
	{
		Vector3D _2 = _1 - _1;
		Vector3D _3 = _1 - _1;
		return new Rectangle3
		{
			Center = (_1 + _1) * 0.5,
			Extents = 
			{
				x = Vector3Dex.Normalize(ref _2) * 0.5,
				y = Vector3Dex.Normalize(ref _3) * 0.5
			},
			Axis0 = _2,
			Axis1 = _3,
			Normal = _2.Cross(_3)
		};
	}

	public void CalcVertices(out Vector3D _1, out Vector3D _1, out Vector3D _1, out Vector3D _1)
	{
		Vector3D vector3D = Axis0 * Extents.x;
		Vector3D vector3D2 = Axis1 * Extents.y;
		_1 = Center - vector3D - vector3D2;
		_1 = Center + vector3D - vector3D2;
		_1 = Center + vector3D + vector3D2;
		_1 = Center - vector3D + vector3D2;
	}

	public Vector3D[] CalcVertices()
	{
		Vector3D vector3D = Axis0 * Extents.x;
		Vector3D vector3D2 = Axis1 * Extents.y;
		return new Vector3D[4]
		{
			Center - vector3D - vector3D2,
			Center + vector3D - vector3D2,
			Center + vector3D + vector3D2,
			Center - vector3D + vector3D2
		};
	}

	public void CalcVertices(Vector3D[] _1)
	{
		Vector3D vector3D = Axis0 * Extents.x;
		Vector3D vector3D2 = Axis1 * Extents.y;
		_1[0] = Center - vector3D - vector3D2;
		_1[1] = Center + vector3D - vector3D2;
		_1[2] = Center + vector3D + vector3D2;
		_1[3] = Center - vector3D + vector3D2;
	}

	public double CalcArea()
	{
		return 4.0 * Extents.x * Extents.y;
	}

	public double DistanceTo(Vector3D _1)
	{
		return Distance.Point3Rectangle3(ref _1, ref this);
	}

	public Vector3D Project(Vector3D _1)
	{
		Distance.SqrPoint3Rectangle3(ref _1, ref this, out var _2);
		return _2;
	}

	public override string ToString()
	{
		return $"[Center: {Center.ToStringEx()}  Axis0: {Axis0.ToStringEx()} Axis1: {Axis1.ToStringEx()} Normal: {Normal.ToStringEx()} Extents: {Extents.ToStringEx()}]";
	}
}
