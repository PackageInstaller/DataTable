#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ChangePassiveTriggerRate)]
public class ChangePassiveTriggerRateAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (OwnerWorld.IsRunningClient() && !OwnerWorld.IsStandalone)
		{
			return;
		}
		List<int> actionParamA = Config.ActionParamA;
		int byIndex = Config.ActionParamC.GetByIndex(0);
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		World ownerWorld = OwnerWorld;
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
					RealChangePassiveTriggerRate(ownerWorld, list[i].ID, actionParamA, byIndex, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealChangePassiveTriggerRate(ownerWorld, num, actionParamA, byIndex, Config);
		}
	}

	private void RealChangePassiveTriggerRate(World world, uint targetId, List<int> tags, int matchType, SkillActionConfig Config)
	{
		int num = 0;
		float num2 = 0f;
		if (Config.ActionParamD.Count > 1)
		{
			num = Config.ActionParamD.GetByIndex(0);
			num2 = (float)Config.ActionParamD.GetByIndex(1) * 0.001f;
			Entity entity = world.GetEntity(targetId);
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
					passiveSkillBase.ChangeTriggerRate(num2, num);
				}
			}
		}
		else
		{
			Log.Error($"[SkillAction]skillAction{Config.Id},ParamD is Wrong,Please Check!");
		}
	}
}
