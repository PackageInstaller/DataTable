using CSnap.Math;

namespace CustomGamePlay;

public struct FKillNotifyInfo
{
	public uint TargetEntityID;

	public uint KillerEntityId;

	public EntityDeathType DeathType;

	public float3 HitFromDir;

	public EHitGroup HitGroup;

	public float DamageValue;
}
