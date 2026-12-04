using CSnap.Math;

namespace CustomGamePlay;

public struct AoeCreateNetInfo
{
	public float3 SpawnPosition;

	public quaternion SpawnRotation;

	public uint CasterEntityId;

	public uint OwnerEntityId;

	public uint ReferEntityId;

	public int AoeId;

	public float3 ForwardVector;

	public float DelayCreateTime;
}
