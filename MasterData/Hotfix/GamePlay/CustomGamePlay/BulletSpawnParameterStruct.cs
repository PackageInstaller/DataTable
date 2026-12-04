using System;
using CSnap.Math;

namespace CustomGamePlay;

[Serializable]
public struct BulletSpawnParameterStruct
{
	public float3 SpawnPosition;

	public float3 SpawnRotation;

	public uint CasterEntityId;

	public uint OwnerEntityId;

	public int BulletId;

	public float3 ForwardVector;

	public uint NetOwnerId;

	public FBulletDynamicParam DynamicParam;

	public void OnReset()
	{
		SpawnPosition = float3.zero;
		SpawnRotation = float3.zero;
		CasterEntityId = 0u;
		OwnerEntityId = 0u;
		BulletId = 0;
		ForwardVector = float3.zero;
		NetOwnerId = 0u;
		DynamicParam = default;
	}

	public void CopyFrom(BulletFromParams bulletFromParams, uint netOwnerID)
	{
		SpawnPosition = bulletFromParams.spawnPosition;
		SpawnRotation = bulletFromParams.spawnRotation;
		CasterEntityId = bulletFromParams.casterId;
		OwnerEntityId = bulletFromParams.ownerId;
		BulletId = bulletFromParams.bulletId;
		ForwardVector = bulletFromParams.forwardVector;
		NetOwnerId = netOwnerID;
		DynamicParam = bulletFromParams.dynamicParam;
	}
}
