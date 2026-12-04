using FluxEnum;
using UnityEngine;

namespace Flux;

[FEvent("Battle/CreateCreatureV2", typeof(FCreatureTrackV2))]
public class FCreatureEventV2 : FContextEvent
{
	public ECreatureType CreatureType;

	public ESpawnPositionType SpawnPositionType;

	public ESpawnRotationType SpawnRotationType;

	public ETargetPositionType TargetPositionType;

	public string FirePointName = string.Empty;

	public Vector3 Location = Vector3.zero;

	public Vector3 TargetLocation = Vector3.zero;

	public Vector3 Rotation = Vector3.zero;

	public Vector3 TargetRotationEuler = Vector3.zero;

	public Vector3 Scale = Vector3.one;

	public int BulletTypeId;

	public float AngleOffset;

	public float OverridePitch;

	public bool UseProjectile;

	public float ProjectilePitchAngle;

	public float ProjectileGravity = 9.81f;

	public int AOEId;

	public int MonsterInstanceId;

	public int PatrolSplineIndex = -1;

	public bool DerivedCombat;

	public int PointDistributionId;

	public int SpawnSelectPoint;

	public int TargetPointDistributionId;

	public int TargetSelectPoint;

	public int SummonedInstanceId;
}
