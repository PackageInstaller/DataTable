using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public static class CalcPlayerScoutUtil
{
	private const float MAX_VIEW_ANGLE = 90f;

	public static Dictionary<uint, BlipRayData> CachedBlipDatas = new Dictionary<uint, BlipRayData>();

	public static void ClearCachedBlipRayData()
	{
		CachedBlipDatas.Clear();
	}

	public static BlipRayData GetBlipData(Entity entity, bool useCache = false)
	{
		if (useCache && CachedBlipDatas.TryGetValue(entity.ID, out var value))
		{
			return value;
		}
		float3 eyeHeightPoint = AIViewUtility.GetEyeHeightPoint(entity);
		float3 aimDirection = math.mul(CameraUtil.GetStartRotationAimingRayForFiringTraceQua(entity), float3.forward);
		BlipRayData blipRayData = new BlipRayData(eyeHeightPoint, aimDirection);
		if (useCache)
		{
			CachedBlipDatas[entity.ID] = blipRayData;
		}
		return blipRayData;
	}

	public static bool CalcBlipView(World world, Entity startEntity, Entity targetEntity, List<ImpactInfo> _cacheImpactInfoList, BlipType spottedType = BlipType.None, bool useCache = false)
	{
		if (!PawnUtil.IsAlive(startEntity))
		{
			return false;
		}
		float3 zero = float3.zero;
		float num = 0f;
		BlipRayData blipData = GetBlipData(startEntity, useCache);
		BlipRayData blipData2 = GetBlipData(targetEntity, useCache);
		ETeam teamGroupId = (ETeam)TeamUtils.GetTeamGroupId(world, startEntity);
		zero = math.normalize(blipData2.Position - blipData.Position);
		num = math.distance(blipData.Position, blipData2.Position);
		if (math.dot(blipData.AimDirection, zero) < 0f)
		{
			return false;
		}
		if (math.AngleBetween(blipData.AimDirection, zero) > 90.0)
		{
			return false;
		}
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		if (num > 0f)
		{
			int enemyDetectionCheckAllFlag = PhysicsLayerDefine.GetEnemyDetectionCheckAllFlag(teamGroupId);
			int num2 = service.SingleLineCheckNonAllocWithIgnore(world, blipData.Position, zero, num, enemyDetectionCheckAllFlag, ref _cacheImpactInfoList, 3, null);
			for (int i = 0; i < num2; i++)
			{
				ImpactInfo impactInfo = _cacheImpactInfoList[i];
				if (impactInfo.ActorLayer != LayerType.kTypeObstacleItem || impactInfo.ObstacleOcclusionType != EObstacleItemOcclusionType.Transparent)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}
}
