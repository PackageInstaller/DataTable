using System;
using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

[Serializable]
public struct InstanceRayQuery(float3 origin, float3 direction, float maxDistance, int layerMask)
{
	public float3 Origin = origin;

	public float3 Direction = direction;

	public float MaxDistance = maxDistance;

	public int LayerMask = layerMask;
}
