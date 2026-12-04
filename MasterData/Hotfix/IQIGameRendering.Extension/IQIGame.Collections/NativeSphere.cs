using Unity.Mathematics;

namespace IQIGame.Collections;

public struct NativeSphere
{
	public float3 point;

	public float radius;

	public float4 value => new float4(point, radius);
}
