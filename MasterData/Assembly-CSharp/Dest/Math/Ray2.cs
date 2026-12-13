namespace Dest.Math;

public struct Ray2
{
	public Vector2D Center;

	public Vector2D Direction;

	public Ray2(ref Vector2D _1, ref Vector2D _1)
	{
		Center = _1;
		Direction = _1;
	}

	public Ray2(Vector2D _1, Vector2D _1)
	{
		Center = _1;
		Direction = _1;
	}

	public Vector2D Eval(double _1)
	{
		return Center + Direction * _1;
	}

	public double DistanceTo(Vector2D _1)
	{
		return Distance.Point2Ray2(ref _1, ref this);
	}

	public Vector2D Project(Vector2D _1)
	{
		Distance.SqrPoint2Ray2(ref _1, ref this, out var _2);
		return _2;
	}

	public override string ToString()
	{
		return $"[Origin: {Center.ToStringEx()} Direction: {Direction.ToStringEx()}]";
	}
}
