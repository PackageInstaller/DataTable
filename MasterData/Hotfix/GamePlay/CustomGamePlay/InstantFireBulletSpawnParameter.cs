using CSnap.Math;

namespace CustomGamePlay;

public struct InstantFireBulletSpawnParameter
{
	public float3 SpawnPosition;

	public float3 SpawnDirection;

	public uint CasterEntityId;

	public uint OwnerEntityId;

	public int BulletId;

	public uint WeaponId;

	public ETeam TeamGroupID;
}
