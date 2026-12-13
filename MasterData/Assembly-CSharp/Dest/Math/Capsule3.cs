namespace Dest.Math;

public struct Capsule3
{
	public Segment3 Segment;

	public double Radius;

	public Capsule3(ref Segment3 _1, double _1)
	{
		Segment = _1;
		Radius = _1;
	}

	public Capsule3(Segment3 _1, double _1)
	{
		Segment = _1;
		Radius = _1;
	}
}
