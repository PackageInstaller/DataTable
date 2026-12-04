using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.RefreshPassiveDuration)]
public class RefreshPassiveDurationAction : SkillActionBase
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
					RealRefreshPassiveSkillDuration(ownerWorld, list[i].ID, entityId, actionParamA, byIndex);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealRefreshPassiveSkillDuration(ownerWorld, num, entityId, actionParamA, byIndex);
		}
	}

	public void RealRefreshPassiveSkillDuration(World world, uint targetEntityID, uint casterEntityId, List<int> tags, int matchType)
	{
		Entity entity = world.GetEntity(targetEntityID);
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
				passiveSkillBase.RefreshLifeTime();
			}
		}
	}
}
