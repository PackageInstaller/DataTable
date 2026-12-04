#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.AddPassiveSkill)]
public class AddPassiveSkillAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if ((!OwnerWorld.IsRunningDedicatedServer() && !OwnerWorld.IsStandalone) || Config.ActionParamA.Count < 1 || Config.ActionParamB.Count < 1)
		{
			return;
		}
		uint num = DecideTarget(Config.ActionParamB.GetByIndex(0), entityId, senderId, casterId);
		int byIndex = Config.ActionParamB.GetByIndex(1);
		uint casterEntityId = DecideTarget(Config.ActionParamD.GetByIndex(0), entityId, senderId, casterId);
		World ownerWorld = OwnerWorld;
		if (byIndex != 0)
		{
			TargetFilterContext targetFilterContext = new TargetFilterContext(ownerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					RealAddPassiveSkill(ownerWorld, Config, casterEntityId, list[i].ID, ref executeParam);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealAddPassiveSkill(ownerWorld, Config, casterEntityId, num, ref executeParam);
		}
	}

	private void RealAddPassiveSkill(World ownerWorld, SkillActionConfig Config, uint casterEntityId, uint targetEntityId, ref FSkillActionExecuteParam executeParam)
	{
		List<int> actionParamA = Config.ActionParamA;
		if (actionParamA.Count > 0 && actionParamA[0] == -1)
		{
			if (executeParam.SkillActionExecuteWay != ESkillActionExecuteWay.PassiveSkill || !(executeParam.PassiveCommandArgs is PassiveSkillAddCommandArgs { PassiveSkill: not null } passiveSkillAddCommandArgs))
			{
				return;
			}
			int skillID = passiveSkillAddCommandArgs.PassiveSkill.SkillID;
			if (skillID == executeParam.PassiveSkillBase?.SkillID)
			{
				Log.Error($"[AddPassiveSkillAction][exception] PassiveId:{skillID}] repeat add self!!! checkConfig!!!");
				return;
			}
			int stack = passiveSkillAddCommandArgs.PassiveSkill.GetStack();
			PassiveSkillFromParams fromParams = PassiveSkillFromParams.Default();
			fromParams.targetEntity = ownerWorld.GetEntity(targetEntityId);
			fromParams.casterEntity = ownerWorld.GetEntity(casterEntityId);
			fromParams.skillId = skillID;
			fromParams.BDSource = executeParam.BDSource;
			fromParams.RankFactorThousand = executeParam.RankFactor.RankFactorThousand;
			fromParams.addStack = stack;
			PassiveSkillUtils.AddPassiveSkill(ownerWorld, fromParams);
			if (executeParam.SkillActionExecuteWay == ESkillActionExecuteWay.PassiveSkill && executeParam.PassiveSkillBase != null && casterEntityId == targetEntityId)
			{
				executeParam.PassiveSkillBase.AddBindingPassiveId(skillID);
			}
			return;
		}
		for (int i = 0; i < actionParamA.Count; i++)
		{
			int num = actionParamA[i];
			if (num == executeParam.PassiveSkillBase?.SkillID)
			{
				Log.Error($"[AddPassiveSkillAction][exception] PassiveId:{num}] repeat add self!!! checkConfig!!!");
				break;
			}
			int addStack = 1;
			if (Config.ActionParamC.Count > i)
			{
				addStack = Config.ActionParamC.GetByIndex(i);
			}
			PassiveSkillFromParams fromParams2 = PassiveSkillFromParams.Default();
			fromParams2.targetEntity = ownerWorld.GetEntity(targetEntityId);
			fromParams2.casterEntity = ownerWorld.GetEntity(casterEntityId);
			fromParams2.skillId = num;
			fromParams2.BDSource = executeParam.BDSource;
			fromParams2.RankFactorThousand = executeParam.RankFactor.RankFactorThousand;
			fromParams2.addStack = addStack;
			PassiveSkillUtils.AddPassiveSkill(ownerWorld, fromParams2);
			if (executeParam.SkillActionExecuteWay == ESkillActionExecuteWay.PassiveSkill && executeParam.PassiveSkillBase != null && casterEntityId == targetEntityId)
			{
				executeParam.PassiveSkillBase.AddBindingPassiveId(actionParamA[i]);
			}
		}
	}
}
