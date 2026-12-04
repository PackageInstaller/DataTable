using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

internal struct InstanceCutoutRuntimeDefinition
{
	public float3 LocalCenter;

	public float3 LocalAxisX;

	public float3 LocalAxisY;

	public float3 LocalNormal;

	public float2 Size;

	public float HalfDepth;

	public float MaskThreshold;

	public int MaskIndex;

	public byte UsesWorldSpaceNormalRange;
}
