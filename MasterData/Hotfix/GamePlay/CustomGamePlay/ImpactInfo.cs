using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public struct ImpactInfo
{
	public EntityIdentity HitEntityId = 0u;

	public float3 HitObjPosition = default;

	public float3 HitLocation = default;

	public float3 HitNormal = default;

	public float3 RayDir = default;

	public float3 StartPosition = default;

	public float Damage = 0f;

	public float Distance = 0f;

	public uint materialId = 0u;

	public uint ImpactTag = 0u;

	public int ThroughWallCount = 0;

	public int ThroughPlayerCount = 0;

	public int InstanceId = 0;

	public int HitTypeMask = 0;

	public int HitBodyPartID = 0;

	public int BulletId = 0;

	public LayerType ActorLayer = LayerType.kDefault;

	public EHitGroup HitGroup = EHitGroup.Default;

	public bool bPeneOut = false;

	public bool bAlreadyPenetrated = false;

	public EObstacleItemOcclusionType ObstacleOcclusionType = EObstacleItemOcclusionType.Opaque;

	public const uint AutoAimCollider = 0u;

	public const uint AutoFireCollider = 1u;

	public uint HitRoleEntityId => HitEntityId;

	public uint HitPawnEntityId => PawnUtil.IsEntityRoleMonster(HitEntityId) ? HitEntityId : ((EntityIdentity)0u);

	public ImpactInfo()
	{
	}

	public bool Reset()
	{
		Damage = 0f;
		HitEntityId = 0u;
		HitObjPosition = default;
		HitLocation = default;
		HitNormal = default;
		RayDir = default;
		StartPosition = default;
		Distance = 0f;
		ActorLayer = LayerType.kDefault;
		ThroughWallCount = 0;
		ThroughPlayerCount = 0;
		HitGroup = EHitGroup.Default;
		InstanceId = 0;
		materialId = 0u;
		bPeneOut = false;
		HitTypeMask = 0;
		HitBodyPartID = 0;
		ImpactTag = 0u;
		bAlreadyPenetrated = false;
		BulletId = 0;
		ObstacleOcclusionType = EObstacleItemOcclusionType.Opaque;
		return true;
	}

	public static void Copy(ImpactInfo source, ref ImpactInfo target)
	{
		target.HitEntityId = source.HitEntityId;
		target.Damage = source.Damage;
		target.HitObjPosition = source.HitObjPosition;
		target.HitLocation = source.HitLocation;
		target.HitNormal = source.HitNormal;
		target.RayDir = source.RayDir;
		target.StartPosition = source.StartPosition;
		target.Distance = source.Distance;
		target.ActorLayer = source.ActorLayer;
		target.ThroughWallCount = source.ThroughWallCount;
		target.ThroughPlayerCount = source.ThroughPlayerCount;
		target.HitGroup = source.HitGroup;
		target.InstanceId = source.InstanceId;
		target.materialId = source.materialId;
		target.bPeneOut = source.bPeneOut;
		target.HitTypeMask = source.HitTypeMask;
		target.ImpactTag = source.ImpactTag;
		target.HitBodyPartID = source.HitBodyPartID;
		target.bAlreadyPenetrated = source.bAlreadyPenetrated;
		target.BulletId = source.BulletId;
	}

	public static void SetAlreadyPenetrated(bool value, ref ImpactInfo impactInfo)
	{
		impactInfo.bAlreadyPenetrated = value;
	}

	public static void SetBulletId(int value, ref ImpactInfo impactInfo)
	{
		impactInfo.BulletId = value;
	}
}
