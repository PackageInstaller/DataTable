using Unity.Mathematics;

namespace IQIGame.Collections;

public struct NativeAABB
{
	public float3 min;

	public float3 max;

	public float3 Size => max - min;

	public float3 HalfSize => Size * 0.5f;

	public float3 Center => min + HalfSize;
}
