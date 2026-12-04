using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

internal struct DirectInstanceData
{
	public float4x4 ObjectToWorld;

	public float SelectionIntensity;

	public float InvalidIntensity;
}
