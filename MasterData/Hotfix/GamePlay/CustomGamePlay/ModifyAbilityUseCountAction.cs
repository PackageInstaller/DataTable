using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ModifyAbilityUseCountAction)]
public class ModifyAbilityUseCountAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		if (Config.ActionParamB.Count > 1)
		{
			int byIndex = Config.ActionParamB.GetByIndex(1);
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					RealModifyAbilityUseCount(OwnerWorld, list[i].ID, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealModifyAbilityUseCount(OwnerWorld, num, Config);
		}
	}

	private void RealModifyAbilityUseCount(World world, uint targetEntityId, SkillActionConfig Config)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		AbilityComponent component = entity.GetComponent<AbilityComponent>();
		if (component == null)
		{
			return;
		}
		int byIndex = Config.ActionParamA.GetByIndex(0);
		EGamePlayTagMatchType byIndex2 = (EGamePlayTagMatchType)Config.ActionParamA.GetByIndex(1);
		int byIndex3 = Config.ActionParamC.GetByIndex(0);
		switch (byIndex)
		{
		case 0:
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			for (int k = 2; k < Config.ActionParamA.Count; k++)
			{
				list.Add(Config.ActionParamA.GetByIndex(k));
			}
			for (int l = 0; l < component.AbilityCompData.AbilityBases.Count; l++)
			{
				if (component.AbilityCompData.AbilityBases[l] is AbilityBase abilityBase2)
				{
					AbilityCfg abilityCfg2 = abilityBase2.GetAbilityCfg();
					if (abilityCfg2 != null && list.Contains(abilityCfg2.AbilityID))
					{
						abilityBase2.GetCDModule().ChangeAbilityUseCount(byIndex3, isTriggerNotify: true);
					}
				}
			}
			CollectionPool<List<int>, int>.Release(list);
			break;
		}
		case 1:
		{
			GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
			obj.Initialize(Config.ActionParamA.Count - 2);
			for (int i = 2; i < Config.ActionParamA.Count; i++)
			{
				obj.AddTag(world, Config.ActionParamA.GetByIndex(i));
			}
			for (int j = 0; j < component.AbilityCompData.AbilityBases.Count; j++)
			{
				if (component.AbilityCompData.AbilityBases[j] is AbilityBase abilityBase)
				{
					AbilityCfg abilityCfg = abilityBase.GetAbilityCfg();
					if (abilityCfg != null && abilityCfg.AbilityTag.HasTagByMatchType(world, obj, byIndex2))
					{
						abilityBase.GetCDModule().ChangeAbilityUseCount(byIndex3, isTriggerNotify: true);
					}
				}
			}
			CommonObjectPool.Instance().RecycleToPool(ref obj);
			break;
		}
		}
	}
}
