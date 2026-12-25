namespace Dest.Math;

public struct Capsule3
{
	public Segment3 Segment;

	public double Radius;

	public Capsule3(ref Segment3 p1, double p2)
	{
		Segment = p1;
		Radius = p2;
	}

	public Capsule3(Segment3 p1, double p2)
	{
		Segment = p1;
		Radius = p2;
	}
}
