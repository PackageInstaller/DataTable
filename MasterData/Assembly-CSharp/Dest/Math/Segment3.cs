namespace Dest.Math;

public struct Segment3
{
	public Vector3D P0;

	public Vector3D P1;

	public Vector3D Center;

	public Vector3D Direction;

	public double Extent;

	public Segment3(ref Vector3D _1, ref Vector3D _1)
	{
		P0 = _1;
		P1 = _1;
		Center = (Direction = Vector3D.zero);
		Extent = 0.0;
		CalcCenterDirectionExtent();
	}

	public Segment3(Vector3D _1, Vector3D _1)
	{
		P0 = _1;
		P1 = _1;
		Center = (Direction = Vector3D.zero);
		Extent = 0.0;
		CalcCenterDirectionExtent();
	}

	public Segment3(ref Vector3D _1, ref Vector3D _1, double _1)
	{
		Center = _1;
		Direction = _1;
		Extent = _1;
		P0 = (P1 = Vector3D.zero);
		CalcEndPoints();
	}

	public Segment3(Vector3D _1, Vector3D _1, double _1)
	{
		Center = _1;
		Direction = _1;
		Extent = _1;
		P0 = (P1 = Vector3D.zero);
		CalcEndPoints();
	}

	public void SetEndpoints(Vector3D _1, Vector3D _1)
	{
		P0 = _1;
		P1 = _1;
		CalcCenterDirectionExtent();
	}

	public void SetCenterDirectionExtent(Vector3D _1, Vector3D _1, double _1)
	{
		Center = _1;
		Direction = _1;
		Extent = _1;
		CalcEndPoints();
	}

	public void CalcCenterDirectionExtent()
	{
		Center = 0.5 * (P0 + P1);
		Direction = P1 - P0;
		double magnitude = Direction.magnitude;
		double num = 1.0 / magnitude;
		Direction *= num;
		Extent = 0.5 * magnitude;
	}

	public void CalcEndPoints()
	{
		P0 = Center - Extent * Direction;
		P1 = Center + Extent * Direction;
	}

	public Vector3D Eval(double _1)
	{
		return (1.0 - _1) * P0 + _1 * P1;
	}

	public double DistanceTo(Vector3D _1)
	{
		return Distance.Point3Segment3(ref _1, ref this);
	}

	public Vector3D Project(Vector3D _1)
	{
		Distance.SqrPoint3Segment3(ref _1, ref this, out var _2);
		return _2;
	}

	public override string ToString()
	{
		return $"[P0: {P0.ToStringEx()} P1: {P1.ToStringEx()} Center: {Center.ToStringEx()} Direction: {Direction.ToStringEx()} Extent: {Extent.ToString()}]";
	}
}
