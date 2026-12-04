using CSnap.Math;

namespace CustomGamePlay;

public struct BulletFromParams
{
	public float3 spawnPosition;

	public float3 spawnRotation;

	public float3 forwardVector;

	public uint casterId;

	public uint ownerId;

	public int bulletId;

	public bool bIsClientEntity;

	public FBulletDynamicParam dynamicParam;

	public bool isAiSpawnClientOnlyBullet;
}
