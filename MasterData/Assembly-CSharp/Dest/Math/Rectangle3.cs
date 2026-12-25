namespace Dest.Math;

public struct Rectangle3
{
	public Vector3D Center;

	public Vector3D Axis0;

	public Vector3D Axis1;

	public Vector3D Normal;

	public Vector2D Extents;

	public Rectangle3(ref Vector3D p1, ref Vector3D p2, ref Vector3D p3, ref Vector2D p4)
	{
		Center = p1;
		Axis0 = p2;
		Axis1 = p3;
		Normal = p2.Cross(p3);
		Extents = p4;
	}

	public Rectangle3(Vector3D p1, Vector3D p2, Vector3D p3, Vector2D p4)
	{
		Center = p1;
		Axis0 = p2;
		Axis1 = p3;
		Normal = p2.Cross(p3);
		Extents = p4;
	}

	public static Rectangle3 CreateFromCCWPoints(Vector3D p1, Vector3D p2, Vector3D p3, Vector3D p4)
	{
		Vector3D p5 = p2 - p1;
		Vector3D p6 = p3 - p2;
		return new Rectangle3
		{
			Center = (p1 + p3) * 0.5,
			Extents = 
			{
				x = Vector3Dex.Normalize(ref p5) * 0.5,
				y = Vector3Dex.Normalize(ref p6) * 0.5
			},
			Axis0 = p5,
			Axis1 = p6,
			Normal = p5.Cross(p6)
		};
	}

	public static Rectangle3 CreateFromCWPoints(Vector3D p1, Vector3D p2, Vector3D p3, Vector3D p4)
	{
		Vector3D p5 = p3 - p2;
		Vector3D p6 = p2 - p1;
		return new Rectangle3
		{
			Center = (p1 + p3) * 0.5,
			Extents = 
			{
				x = Vector3Dex.Normalize(ref p5) * 0.5,
				y = Vector3Dex.Normalize(ref p6) * 0.5
			},
			Axis0 = p5,
			Axis1 = p6,
			Normal = p5.Cross(p6)
		};
	}

	public void CalcVertices(out Vector3D p1, out Vector3D p2, out Vector3D p3, out Vector3D p4)
	{
		Vector3D vector3D = Axis0 * Extents.x;
		Vector3D vector3D2 = Axis1 * Extents.y;
		p1 = Center - vector3D - vector3D2;
		p2 = Center + vector3D - vector3D2;
		p3 = Center + vector3D + vector3D2;
		p4 = Center - vector3D + vector3D2;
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

	public void CalcVertices(Vector3D[] p1)
	{
		Vector3D vector3D = Axis0 * Extents.x;
		Vector3D vector3D2 = Axis1 * Extents.y;
		p1[0] = Center - vector3D - vector3D2;
		p1[1] = Center + vector3D - vector3D2;
		p1[2] = Center + vector3D + vector3D2;
		p1[3] = Center - vector3D + vector3D2;
	}

	public double CalcArea()
	{
		return 4.0 * Extents.x * Extents.y;
	}

	public double DistanceTo(Vector3D p1)
	{
		return Distance.Point3Rectangle3(ref p1, ref this);
	}

	public Vector3D Project(Vector3D p1)
	{
		Distance.SqrPoint3Rectangle3(ref p1, ref this, out var p2);
		return p2;
	}

	public override string ToString()
	{
		return $"[Center: {Center.ToStringEx()}  Axis0: {Axis0.ToStringEx()} Axis1: {Axis1.ToStringEx()} Normal: {Normal.ToStringEx()} Extents: {Extents.ToStringEx()}]";
	}
}
