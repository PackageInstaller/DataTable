using CSnap.Math;

namespace CustomGamePlay;

public struct ObstacleItemCreateNetInfo
{
	public float3 SpawnPosition;

	public quaternion SpawnRotation;

	public uint CasterEntityId;

	public uint OwnerEntityId;

	public int ObstacleItemId;

	public float3 ForwardVector;

	public float DelayCreateTime;
}
