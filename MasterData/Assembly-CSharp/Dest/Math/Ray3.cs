namespace Dest.Math;

public struct Ray3
{
	public Vector3D Center;

	public Vector3D Direction;

	public Ray3(ref Vector3D _1, ref Vector3D _1)
	{
		Center = _1;
		Direction = _1;
	}

	public Ray3(Vector3D _1, Vector3D _1)
	{
		Center = _1;
		Direction = _1;
	}

	public Vector3D Eval(double _1)
	{
		return Center + Direction * _1;
	}

	public double DistanceTo(Vector3D _1)
	{
		return Distance.Point3Ray3(ref _1, ref this);
	}

	public Vector3D Project(Vector3D _1)
	{
		Distance.SqrPoint3Ray3(ref _1, ref this, out var _2);
		return _2;
	}

	public override string ToString()
	{
		return $"[Origin: {Center.ToStringEx()} Direction: {Direction.ToStringEx()}]";
	}
}
