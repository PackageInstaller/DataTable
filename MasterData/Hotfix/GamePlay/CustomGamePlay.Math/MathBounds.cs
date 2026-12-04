using CSnap.Math;

namespace CustomGamePlay.Math;

public struct MathBounds(float3 center, float3 size)
{
	public float3 center = center;

	public float3 extents = size * 0.5f;
}
