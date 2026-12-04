using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

internal struct InstanceAabb
{
	public float3 Min;

	public float3 Max;

	public float3 Center => (Min + Max) * 0.5f;

	public float3 Extents => (Max - Min) * 0.5f;

	public static InstanceAabb FromCenterExtents(float3 center, float3 extents)
	{
		extents = math.abs(extents);
		return new InstanceAabb
		{
			Min = center - extents,
			Max = center + extents
		};
	}

	public void Encapsulate(in InstanceAabb other)
	{
		Min = math.min(Min, other.Min);
		Max = math.max(Max, other.Max);
	}
}
