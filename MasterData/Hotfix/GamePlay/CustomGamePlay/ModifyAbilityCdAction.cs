using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ModifyAbilityCdAction)]
public class ModifyAbilityCdAction : SkillActionBase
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
					RealModifyAbilityCd(OwnerWorld, list[i].ID, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealModifyAbilityCd(OwnerWorld, num, Config);
		}
	}

	private void RealModifyAbilityCd(World world, uint targetEntityId, SkillActionConfig Config)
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
		EModifyType byIndex4 = (EModifyType)Config.ActionParamC.GetByIndex(1);
		float changeNum = (float)Config.ActionParamC.GetByIndex(2) * 0.001f;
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
				if (!(component.AbilityCompData.AbilityBases[l] is AbilityBase abilityBase2))
				{
					continue;
				}
				AbilityCfg abilityCfg2 = abilityBase2.GetAbilityCfg();
				if (abilityCfg2 != null && list.Contains(abilityCfg2.AbilityID))
				{
					if (byIndex3 == 0 || byIndex3 == 1)
					{
						abilityBase2.GetCDModule().ChangeAbilityCD(changeNum, byIndex4);
					}
					if (byIndex3 == 0 || byIndex3 == 2)
					{
						abilityBase2.GetCDModule().ChangePublicCD(changeNum, byIndex4);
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
				if (!(component.AbilityCompData.AbilityBases[j] is AbilityBase abilityBase))
				{
					continue;
				}
				AbilityCfg abilityCfg = abilityBase.GetAbilityCfg();
				if (abilityCfg != null && abilityCfg.AbilityTag.HasTagByMatchType(world, obj, byIndex2))
				{
					if (byIndex3 == 0 || byIndex3 == 1)
					{
						abilityBase.GetCDModule().ChangeAbilityCD(changeNum, byIndex4);
					}
					if (byIndex3 == 0 || byIndex3 == 2)
					{
						abilityBase.GetCDModule().ChangePublicCD(changeNum, byIndex4);
					}
				}
			}
			CommonObjectPool.Instance().RecycleToPool(ref obj);
			break;
		}
		}
	}
}
