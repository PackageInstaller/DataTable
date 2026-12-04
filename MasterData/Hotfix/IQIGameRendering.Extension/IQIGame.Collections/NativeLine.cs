using Unity.Mathematics;

namespace IQIGame.Collections;

public struct NativeLine
{
	public float3 point;

	public float3 target;

	public float3x2 value => new float3x2(point, target);
}
