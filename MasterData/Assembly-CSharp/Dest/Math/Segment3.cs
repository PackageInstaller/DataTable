namespace Dest.Math;

public struct Segment3
{
	public Vector3D P0;

	public Vector3D P1;

	public Vector3D Center;

	public Vector3D Direction;

	public double Extent;

	public Segment3(ref Vector3D p1, ref Vector3D p2)
	{
		P0 = p1;
		P1 = p2;
		Center = (Direction = Vector3D.zero);
		Extent = 0.0;
		CalcCenterDirectionExtent();
	}

	public Segment3(Vector3D p1, Vector3D p2)
	{
		P0 = p1;
		P1 = p2;
		Center = (Direction = Vector3D.zero);
		Extent = 0.0;
		CalcCenterDirectionExtent();
	}

	public Segment3(ref Vector3D p1, ref Vector3D p2, double p3)
	{
		Center = p1;
		Direction = p2;
		Extent = p3;
		P0 = (P1 = Vector3D.zero);
		CalcEndPoints();
	}

	public Segment3(Vector3D p1, Vector3D p2, double p3)
	{
		Center = p1;
		Direction = p2;
		Extent = p3;
		P0 = (P1 = Vector3D.zero);
		CalcEndPoints();
	}

	public void SetEndpoints(Vector3D p1, Vector3D p2)
	{
		P0 = p1;
		P1 = p2;
		CalcCenterDirectionExtent();
	}

	public void SetCenterDirectionExtent(Vector3D p1, Vector3D p2, double p3)
	{
		Center = p1;
		Direction = p2;
		Extent = p3;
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

	public Vector3D Eval(double p1)
	{
		return (1.0 - p1) * P0 + p1 * P1;
	}

	public double DistanceTo(Vector3D p1)
	{
		return Distance.Point3Segment3(ref p1, ref this);
	}

	public Vector3D Project(Vector3D p1)
	{
		Distance.SqrPoint3Segment3(ref p1, ref this, out var p2);
		return p2;
	}

	public override string ToString()
	{
		return $"[P0: {P0.ToStringEx()} P1: {P1.ToStringEx()} Center: {Center.ToStringEx()} Direction: {Direction.ToStringEx()} Extent: {Extent.ToString()}]";
	}
}
