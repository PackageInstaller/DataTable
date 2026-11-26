namespace SamDriver.Decal;

internal struct DirectionToVertex
{
	public readonly Vertex start;

	public readonly Vertex target;

	public readonly Float3 direction;

	public readonly float distancetoTarget;

	public DirectionToVertex(Vertex start_, Vertex target_)
	{
		start = start_;
		target = target_;
		Float3 @float = target_.Position - start_.Position;
		distancetoTarget = @float.Magnitude;
		direction = @float / distancetoTarget;
	}

	public bool RoughlyParallel(DirectionToVertex other, float fuzziness = 0.001f)
	{
		if (!direction.IsNearlyEqual(other.direction, fuzziness))
		{
			return direction.IsNearlyEqual(other.direction * -1f, fuzziness);
		}
		return true;
	}

	public bool RoughlyEqualDirection(DirectionToVertex other, float fuzziness = 0.001f)
	{
		return direction.IsNearlyEqual(other.direction, fuzziness);
	}
}
