using System;
using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

[Serializable]
public struct InstanceRaycastHit
{
	public InstanceHandle Handle;

	public InstanceDefinitionId DefinitionId;

	public float Distance;

	public float3 Point;

	public float3 Normal;

	public int ColliderIndex;

	public bool HasHit => Handle.IsValid;

	public static InstanceRaycastHit NoHit => new InstanceRaycastHit
	{
		Handle = new InstanceHandle(-1, 0),
		Distance = float.PositiveInfinity,
		ColliderIndex = -1
	};
}
