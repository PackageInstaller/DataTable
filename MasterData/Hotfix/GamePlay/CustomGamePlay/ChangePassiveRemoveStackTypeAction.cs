using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ChangePassiveRemoveStackType)]
public class ChangePassiveRemoveStackTypeAction : SkillActionBase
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
					ChangePassiveRemoveStackType(OwnerWorld, list[i].ID, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			ChangePassiveRemoveStackType(OwnerWorld, num, Config);
		}
	}

	private void ChangePassiveRemoveStackType(World world, uint targetEntityId, SkillActionConfig Config)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
		if (component == null)
		{
			return;
		}
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.Initialize(Config.ActionParamA.Count);
		obj.AddTagListToContainer(world, Config.ActionParamA);
		EGamePlayTagMatchType byIndex = (EGamePlayTagMatchType)Config.ActionParamC.GetByIndex(0);
		int byIndex2 = Config.ActionParamD.GetByIndex(0);
		for (int i = 0; i < component.PassiveSkillComp.AllSkillList.Count; i++)
		{
			PassiveSkillBase passiveSkillBase = component.PassiveSkillComp.AllSkillList[i];
			if (passiveSkillBase.GetSkillCfg().PassiveGamePlayTagContainer.HasTagByMatchType(world, obj, byIndex))
			{
				passiveSkillBase.ChangeRemoveStackType(byIndex2);
			}
		}
		CommonObjectPool.Instance().RecycleToPool(ref obj);
	}
}
