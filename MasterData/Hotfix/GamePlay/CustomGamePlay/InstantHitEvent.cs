using CSnap.Math;

namespace CustomGamePlay;

public struct InstantHitEvent
{
	public uint SourceEntityId;

	public uint ShooterEntityId;

	public float3 TraceOrigin;

	public float3 TraceDirection;

	public float3 EmissionPoint;

	public int ProjectileId;

	public uint WeaponAssetId;

	public ETeam TeamGroupId;

	public LRWeaponType LrWeaponType;

	public EWeaponUpperAdditiveStateType AdditiveType;
}
