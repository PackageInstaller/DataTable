using CSnap.Math;

namespace CustomGamePlay;

public struct EntityDeathBroadData
{
	public uint DeadEntityId;

	public uint KillerEntityId;

	public EntityDeathType DeathType;

	public bool withoutDrop;

	public bool withoutProgress;

	public EHitGroup HitGroup;

	public float3 HitFromDir;

	public float DamageValue;
}
