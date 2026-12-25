namespace Dest.Math;

public struct Ray3
{
	public Vector3D Center;

	public Vector3D Direction;

	public Ray3(ref Vector3D p1, ref Vector3D p2)
	{
		Center = p1;
		Direction = p2;
	}

	public Ray3(Vector3D p1, Vector3D p2)
	{
		Center = p1;
		Direction = p2;
	}

	public Vector3D Eval(double p1)
	{
		return Center + Direction * p1;
	}

	public double DistanceTo(Vector3D p1)
	{
		return Distance.Point3Ray3(ref p1, ref this);
	}

	public Vector3D Project(Vector3D p1)
	{
		Distance.SqrPoint3Ray3(ref p1, ref this, out var p2);
		return p2;
	}

	public override string ToString()
	{
		return $"[Origin: {Center.ToStringEx()} Direction: {Direction.ToStringEx()}]";
	}
}
