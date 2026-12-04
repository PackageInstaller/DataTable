using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public static class ChainLightningFuncLibrary
{
	public static Dictionary<int, ChainLightningSearchNextTarget> SearchNextTargetFunc = new Dictionary<int, ChainLightningSearchNextTarget> { { 1, NormalSearch } };

	public static Dictionary<int, ChainLightningApplyEffectToCurrentEntity> ApplyEffectToEntityFunc = new Dictionary<int, ChainLightningApplyEffectToCurrentEntity>
	{
		{ 1, ApplyDamageToEntity },
		{ 2, ApplyHealToEntity }
	};

	public static Dictionary<int, ChainLightningCheckNeedRecycle> CheckRecycleFunc = new Dictionary<int, ChainLightningCheckNeedRecycle> { { 1, NormalCheckRecycle } };

	private static void NormalSearch(ChainLightning chainLightning)
	{
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		TargetFilterUtils.GetEntityWithFilterPrefab(targetFilterContext: new TargetFilterContext(chainLightning.OwnerWorld, chainLightning.CurrentStayEntityId, chainLightning.OwnerEntityId), world: chainLightning.OwnerWorld, filterId: chainLightning.ChainLightningModel.JumpSearchFuncID, resultList: list);
		if (chainLightning.ChainLightningModel.JumpSearchSortType == 1)
		{
			list.Sort((Entity x, Entity y) =>
			{
				if (x == null)
				{
					return 1;
				}
				if (y == null)
				{
					return -1;
				}
				float3 logicPos = x.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
				float3 logicPos2 = y.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
				float3 currentStayPosition = chainLightning.CurrentStayPosition;
				return math.distance(logicPos, currentStayPosition).CompareTo(math.distance(logicPos2, currentStayPosition));
			});
		}
		else if (chainLightning.ChainLightningModel.JumpSearchSortType == 2)
		{
			list.Sort((Entity x, Entity y) =>
			{
				if (x == null)
				{
					return 1;
				}
				if (y == null)
				{
					return -1;
				}
				float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(chainLightning.OwnerWorld, x.ID, EPropertyEnum.Health);
				float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(chainLightning.OwnerWorld, y.ID, EPropertyEnum.Health);
				return finalPropertyValue.CompareTo(finalPropertyValue2);
			});
		}
		if (list.Count <= 0)
		{
			return;
		}
		uint num = 0u;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (list[num2].ID != chainLightning.CurrentStayEntityId && (!chainLightning.OwnerWorld.GetEntity(list[num2].ID).HasTag(1001) || chainLightning.OwnerWorld.GetEntity(list[num2].ID).HasTag(46)) && !chainLightning.AlreadyJumpEntityList.Contains(list[num2].ID))
			{
				num = list[num2].ID;
				chainLightning.AlreadyJumpEntityList.Add(num);
				break;
			}
		}
		chainLightning.LastStayEntityId = chainLightning.CurrentStayEntityId;
		chainLightning.CurrentStayEntityId = num;
		chainLightning.CurrentStayPosition = chainLightning.OwnerWorld.GetEntity(chainLightning.CurrentStayEntityId).GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
	}

	private static void ApplyDamageToEntity(ChainLightning chainLightning)
	{
		float damageNum = ((chainLightning.EffectParamA.Count > 0) ? ((float)chainLightning.EffectParamA[0] / 1000f) : 0f);
		EDamageWay damageWay = EDamageWay.ChainLightning;
		int teamGroupId = (int)TeamUtils.GetTeamGroupId(chainLightning.OwnerWorld, chainLightning.OwnerEntityId);
		ApplyDamageInfo takeDamageInfo = ApplyDamageInfo.SpawnNew_ApplyDamageInfo(chainLightning.CurrentStayEntityId, chainLightning.OwnerEntityId, damageNum, -1, damageWay, 0u, 0, teamGroupId, EDamageAttributeMarkers.Normal, EDamageType.Direct, chainLightning.EffectParamB);
		GamePlayStaticUtils.ApplyDamageTo(chainLightning.OwnerWorld, takeDamageInfo);
	}

	private static void ApplyHealToEntity(ChainLightning chainLightning)
	{
		float num = ((chainLightning.EffectParamA.Count > 0) ? ((float)chainLightning.EffectParamA[0] / 1000f) : 0f);
		float num2 = ((chainLightning.EffectParamA.Count > 1) ? ((float)chainLightning.EffectParamA[1] / 1000f) : 0f);
		ApplyHealInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyHealInfo>();
		oneObject.HealNum.ArmorNum = num2;
		oneObject.HealNum.HealthNum = num;
		oneObject.TargetEntityId = chainLightning.CurrentStayEntityId;
		oneObject.CasterEntityId = chainLightning.CasterEntityId;
		oneObject.OriginalSenderId = chainLightning.CasterEntityId;
		oneObject.HealWay = EHealWay.ChainLightning;
		oneObject.SetGamePlayTagContainer(chainLightning.OwnerWorld, chainLightning.EffectParamB);
		GamePlayStaticUtils.ApplyHealEffectTo(chainLightning.OwnerWorld, oneObject);
	}

	private static bool NormalCheckRecycle(ChainLightning chainLightning)
	{
		return chainLightning.ResidueJumpTimes <= 0;
	}
}
