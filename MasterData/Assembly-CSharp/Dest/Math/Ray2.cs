namespace Dest.Math;

public struct Ray2
{
	public Vector2D Center;

	public Vector2D Direction;

	public Ray2(ref Vector2D p1, ref Vector2D p2)
	{
		Center = p1;
		Direction = p2;
	}

	public Ray2(Vector2D p1, Vector2D p2)
	{
		Center = p1;
		Direction = p2;
	}

	public Vector2D Eval(double p1)
	{
		return Center + Direction * p1;
	}

	public double DistanceTo(Vector2D p1)
	{
		return Distance.Point2Ray2(ref p1, ref this);
	}

	public Vector2D Project(Vector2D p1)
	{
		Distance.SqrPoint2Ray2(ref p1, ref this, out var p2);
		return p2;
	}

	public override string ToString()
	{
		return $"[Origin: {Center.ToStringEx()} Direction: {Direction.ToStringEx()}]";
	}
}
