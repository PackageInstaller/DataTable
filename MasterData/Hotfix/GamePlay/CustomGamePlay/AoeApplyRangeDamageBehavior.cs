#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBenchmarkBehaviorType(EAoeBenchMarkBehaviorType.ApplyDamageInRange)]
public class AoeApplyRangeDamageBehavior : AoeBenchMarkBehavior
{
	public float DamageNum;

	public float DamageRateToPlayer;

	public float DamageRateToMonster;

	public bool bIsCanAttackTeamMate;

	public float HeightLimit;

	public bool bIsOpenDownAxis;

	public bool IsMaxHealthDamage;

	public bool IsRealDamage;

	public List<int> DamageTag = new List<int>();

	public List<int> IgnoreTags = new List<int>();

	private float _lastExecuteTime;

	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		if (paramA.Count >= 3)
		{
			DamageNum = (float)paramA[0] / 1000f;
			DamageRateToPlayer = 1f + (float)paramA[1] / 1000f;
			DamageRateToMonster = 1f + (float)paramA[2] / 1000f;
		}
		else
		{
			Log.Error("[Aoe]造成范围伤害的行为参数EffectParamA配置有误，个数小于3:" + aoeModel.AoeId);
		}
		DamageNum = aoeModel.RankFactor.Modify(DamageNum);
		HeightLimit = ((paramA.Count >= 4) ? ((float)paramA[3] / 1000f) : 0f);
		bIsOpenDownAxis = paramA.Count >= 5 && paramA[4] != 0;
		for (int i = 0; i < paramB.Count; i++)
		{
			IgnoreTags.Add(paramB[i]);
		}
		bIsCanAttackTeamMate = paramC.Count >= 1 && paramC[0] == 1;
		IsMaxHealthDamage = paramC.Count >= 2 && paramC[1] == 1;
		IsRealDamage = paramC.Count >= 3 && paramC[2] == 1;
		for (int j = 0; j < paramD.Count; j++)
		{
			DamageTag.Add(paramD[j]);
		}
	}

	public override void OnReset()
	{
		DamageTag.Clear();
	}

	public override void DoExecute(EAoeBehaviorType executeType)
	{
		if (OwnerWorld == null)
		{
			return;
		}
		Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
		AllAoeDataComponent singletonComponent = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>();
		AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(entity.ID);
		singletonComponent.GetAoeModelInfoWithEntity(entity.ID);
		List<uint> list = aoeDataInfoWithEntity.EntityInRange;
		switch (executeType)
		{
		case EAoeBehaviorType.AoeOnEntityEnter:
			if (!EntityEnter_IsAllEntity)
			{
				list = aoeDataInfoWithEntity.EntityEnterRange;
			}
			break;
		case EAoeBehaviorType.AoeOnEntityExit:
			if (!EntityExit_IsAllEntity)
			{
				list = aoeDataInfoWithEntity.EntityExitRange;
			}
			break;
		case EAoeBehaviorType.AoeOnUpdate:
			if ((float)OwnerWorld.CommandFrame * OwnerWorld.ConstantCommandFrameInterval - _lastExecuteTime < UpdateTime)
			{
				return;
			}
			break;
		}
		RealApplyDamageInRange(list);
		foreach (uint item in list)
		{
			if (!aoeDataInfoWithEntity.EntityInFrameGetDamage.Contains(item))
			{
				aoeDataInfoWithEntity.EntityInFrameGetDamage.Add(item);
			}
		}
		_lastExecuteTime = (float)OwnerWorld.CommandFrame * OwnerWorld.ConstantCommandFrameInterval;
	}

	private void RealApplyDamageInRange(List<uint> targetEntityList)
	{
		if (OwnerWorld == null)
		{
			return;
		}
		Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
		AllAoeDataComponent singletonComponent = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>();
		AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(entity.ID);
		AoeModel aoeModelInfoWithEntity = singletonComponent.GetAoeModelInfoWithEntity(entity.ID);
		for (int i = 0; i < targetEntityList.Count; i++)
		{
			Entity entity2 = OwnerWorld.GetEntity(targetEntityList[i]);
			if (entity2 == null)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < IgnoreTags.Count; j++)
			{
				if (entity2.HasTag(IgnoreTags[j]))
				{
					flag = true;
					break;
				}
			}
			if (!bIsCanAttackTeamMate && !TeamUtils.IsHostile(OwnerWorld, aoeDataInfoWithEntity.OwnerId, entity2.ID))
			{
				flag = true;
			}
			if (flag)
			{
				continue;
			}
			if (HeightLimit >= 0.01f && entity2.GetComponent<BaseCombatActorComponent, Game>() != null && entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor != null)
			{
				float num = entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos().y - aoeDataInfoWithEntity.Position.y;
				if (bIsOpenDownAxis)
				{
					num = math.abs(num);
				}
				if (num >= HeightLimit)
				{
					continue;
				}
			}
			if (entity2 != null && entity2.HasTag(36))
			{
				float num2 = DamageNum;
				if (IsMaxHealthDamage)
				{
					num2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, entity2.ID, EPropertyEnum.MaxHealth) * (DamageNum / 1000f);
				}
				if (entity2.HasTag(3))
				{
					num2 *= DamageRateToPlayer;
				}
				else if (entity2.HasTag(1003))
				{
					num2 *= DamageRateToMonster;
				}
				EDamageAttributeMarkers damageAttributeMark = EDamageAttributeMarkers.Normal;
				if (IsRealDamage)
				{
					damageAttributeMark = EDamageAttributeMarkers.RealDamage;
				}
				AoeNetDataComponent component = entity.GetComponent<AoeNetDataComponent>();
				ApplyRadialDamageInfo takeDamageInfo = ApplyRadialDamageInfo.SpawnNew_ApplyRadialDamageInfo(entity2.ID, aoeDataInfoWithEntity.OwnerId, num2, aoeDataInfoWithEntity.Position, float3.zero, -1, aoeDataInfoWithEntity.OwnerTeamId, damageAttributeMark, EDamageType.Direct, EDamageWay.EntityAoe, DamageTag, 0, aoeDataInfoWithEntity.Position, entity.ID, aoeModelInfoWithEntity.AoeId, component?.BDSource ?? default(BDSource));
				GamePlayStaticUtils.ApplyDamageTo(OwnerWorld, takeDamageInfo);
				SpawnHitEffect(entity2, aoeModelInfoWithEntity.AoeHitEffectIndex, aoeModelInfoWithEntity.HitEffectSocketNameIndex);
			}
		}
	}

	private void SpawnHitEffect(Entity targetEntity, int effectIndex, int socketNameIndex)
	{
		if (OwnerWorld != null && effectIndex != 0)
		{
			ServerNotifyClientCreateEffect item = new ServerNotifyClientCreateEffect
			{
				TargetEntityId = targetEntity.ID,
				EffectIndex = effectIndex,
				SocketNameIndex = socketNameIndex
			};
			if (0 == 0)
			{
				ActorRemoteEvent_CreateEffectNotify oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_CreateEffectNotify>();
				oneObject.notifyList.Add(item);
				targetEntity.GetComponent<ActorEventComponent, Game>()?.AddActorRemoteEvent(OwnerWorld, targetEntity, oneObject);
			}
		}
	}
}
