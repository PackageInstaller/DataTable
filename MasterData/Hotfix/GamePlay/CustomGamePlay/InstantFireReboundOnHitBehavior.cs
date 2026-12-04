using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[InstantFireBehaviorType(EInstantFireBehaviorType.EInstantBulletOnHit, 4)]
public class InstantFireReboundOnHitBehavior : InstantFireOnHitBehaviorBase
{
	public int LeftReboundTimes;

	public float ReboundCheckEnemyRange;

	public float ReboundCheckAngle;

	public bool IsRepeatTrack;

	protected override void OnReset()
	{
	}

	public override void AnalysisParam(InstantFireBullet instantFireBullet, List<int> paramA, List<int> paramB, ref FInstantFireBulletModel fInstantFireBulletModel)
	{
		LeftReboundTimes = paramA[0];
		if (paramB.Count >= 2)
		{
			ReboundCheckEnemyRange = (float)paramB[0] * 0.001f;
		}
		else
		{
			ReboundCheckEnemyRange = 0.5f;
		}
		if (paramB.Count >= 3)
		{
			ReboundCheckAngle = (float)paramB[2] * 0.001f;
		}
		else
		{
			ReboundCheckAngle = 360f;
		}
		if (paramA.Count >= 2 && paramA[1] == 1)
		{
			ReboundCheckEnemyRange = 0f;
		}
		uint ownerEntityId = Bullet.OwnerEntityId;
		LeftReboundTimes = (int)((1f + GamePlayStaticUtils.GetFinalPropertyValue(World, ownerEntityId, EPropertyEnum.BulletExtraReboundTimesRaisePercent)) * (float)LeftReboundTimes) + (int)GamePlayStaticUtils.GetFinalPropertyValue(World, ownerEntityId, EPropertyEnum.BulletExtraReboundTimes);
		ReboundCheckEnemyRange = (1f + GamePlayStaticUtils.GetFinalPropertyValue(World, ownerEntityId, EPropertyEnum.BulletExtraAutoAimDistanceRaisePercent)) * ReboundCheckEnemyRange + GamePlayStaticUtils.GetFinalPropertyValue(World, ownerEntityId, EPropertyEnum.BulletExtraAutoAimDistance);
		if (GamePlayStaticUtils.GetFinalPropertyValue(World, ownerEntityId, EPropertyEnum.BulletExtraAutoAimRepeat) <= 1E-05f)
		{
			IsRepeatTrack = false;
		}
		else
		{
			IsRepeatTrack = true;
		}
		ReboundCheckAngle = (1f + GamePlayStaticUtils.GetFinalPropertyValue(World, ownerEntityId, EPropertyEnum.BulletExtraAutoAimAngleRaisePercent)) * ReboundCheckAngle + GamePlayStaticUtils.GetFinalPropertyValue(World, ownerEntityId, EPropertyEnum.BulletExtraAutoAimAngle);
	}

	public override FInstantFireOnHitResult DoHit()
	{
		int leftReboundTimes = LeftReboundTimes;
		if (leftReboundTimes <= 0)
		{
			return new FInstantFireOnHitResult
			{
				bIsInterruptOnHit = false,
				bIsNeedDestroyThisHit = true
			};
		}
		Entity entity = null;
		IPhysicsService service = World.GetService<IPhysicsService>(EServiceType.PhysicsService);
		List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		ImpactInfo impactInfo = Bullet.HitResults[0];
		int num = service.OverlapSphereNonAlloc(traceFlag: PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)TeamUtils.GetTeamGroupId(World, Bullet.OwnerEntityId)), world: World, startPos: impactInfo.HitLocation, radius: ReboundCheckEnemyRange, impactList: ref impactList, maxCount: 20);
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		for (int i = 0; i < num; i++)
		{
			if (World.GetEntity(impactList[i].HitEntityId.ID) != null && (!list.Contains(impactList[i].HitEntityId.ID) || IsRepeatTrack) && impactInfo.HitEntityId.ID != impactList[i].HitEntityId.ID && PawnUtil.IsAlive(World.GetEntity(impactList[i].HitEntityId.ID)))
			{
				list.Add(impactList[i].HitEntityId.ID);
			}
		}
		float num2 = ReboundCheckEnemyRange;
		for (int j = 0; j < impactList.Count; j++)
		{
			if (World.GetEntity(impactList[j].HitEntityId.ID) != null && impactList[j].HitEntityId.ID != impactInfo.HitEntityId.ID && impactInfo.HitEntityId.ID != Bullet.OwnerEntityId)
			{
				float num3 = math.distance(impactList[j].HitObjPosition, impactInfo.HitObjPosition);
				if (num3 < num2)
				{
					entity = World.GetEntity(impactList[j].HitEntityId.ID);
					num2 = num3;
				}
			}
		}
		float3 traceDirection = ((entity == null) ? math.reflect(Bullet.TraceDirection, impactInfo.HitNormal) : math.normalize(AIViewUtility.GetCenter(entity) - Bullet.TraceOrigin));
		Bullet.TraceDirection = traceDirection;
		leftReboundTimes--;
		LeftReboundTimes = leftReboundTimes;
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
		CollectionPool<List<uint>, uint>.Release(list);
		return new FInstantFireOnHitResult
		{
			bIsInterruptOnHit = false,
			bIsNeedDestroyThisHit = false
		};
	}
}
