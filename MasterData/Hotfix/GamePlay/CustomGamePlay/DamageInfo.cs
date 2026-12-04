using CSnap.Math;

namespace CustomGamePlay;

public struct DamageInfo
{
	public uint DamageEntityId;

	public uint DamageByEntityId;

	public int Damage;

	public float DamagerPercent;

	public int SubArmor;

	public uint WeaponID;

	public uint WeaponEntityId;

	public float3 HitPos;

	public float3 SourcePos;

	public float3 HitDir;

	public EHitGroup HitGroup;

	public int HitInstanceID;

	public int ThroughWallCount;

	public int ThroughPlayerCount;

	public byte SpecialATKType;

	public byte Combo;

	internal bool IsNotUrgentReq;

	public bool isAttackFromBack;

	public uint buffType;

	public EDamageSource DamageSource;
}
