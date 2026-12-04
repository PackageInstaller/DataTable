using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ChangePassiveTickTime)]
public class ChangePassiveTickTimeAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		World ownerWorld = OwnerWorld;
		List<int> actionParamA = Config.ActionParamA;
		int byIndex = Config.ActionParamC.GetByIndex(0);
		if (Config.ActionParamB.Count > 1)
		{
			int byIndex2 = Config.ActionParamB.GetByIndex(1);
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex2, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					RealChangePassiveTickTime(ownerWorld, list[i].ID, actionParamA, byIndex, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealChangePassiveTickTime(ownerWorld, num, actionParamA, byIndex, Config);
		}
	}

	private void RealChangePassiveTickTime(World world, uint targetEntityId, List<int> tags, int matchType, SkillActionConfig Config)
	{
		float tickTimeRate = (float)Config.ActionParamD.GetByIndex(0) * 0.001f;
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent>();
		if (component == null)
		{
			return;
		}
		for (int i = 0; i < component.PassiveSkillComp.AllSkillList.Count; i++)
		{
			PassiveSkillBase passiveSkillBase = component.PassiveSkillComp.AllSkillList[i];
			if (passiveSkillBase.GetSkillCfg().PassiveGamePlayTagContainer.HasTagByMatchType(OwnerWorld, tags, (EGamePlayTagMatchType)matchType))
			{
				passiveSkillBase.ChangeTickTime(tickTimeRate);
			}
		}
	}
}
