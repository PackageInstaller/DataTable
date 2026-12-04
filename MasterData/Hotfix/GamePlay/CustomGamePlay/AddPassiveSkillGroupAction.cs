#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.AddPassiveSkillGroup)]
public class AddPassiveSkillGroupAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (!OwnerWorld.IsRunningDedicatedServer() && !OwnerWorld.IsStandalone)
		{
			return;
		}
		int byIndex = Config.ActionParamA.GetByIndex(0);
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		int byIndex2 = Config.ActionParamB.GetByIndex(1);
		uint casterEntityId = DecideTarget(Config.ActionParamD.GetByIndex(0), entityId, senderId, casterId);
		World ownerWorld = OwnerWorld;
		if (byIndex2 != 0)
		{
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex2, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
					passiveGroupFromParams.CasterEntityId = casterEntityId;
					passiveGroupFromParams.TargetEntityID = list[i].ID;
					passiveGroupFromParams.PassiveGroupID = byIndex;
					passiveGroupFromParams.BDSource = executeParam.BDSource;
					PassiveGroupFromParams pParams = passiveGroupFromParams;
					PassiveSkillUtils.AddPassiveSkillGroup(ownerWorld, pParams, Config.ActionParamC);
					AddBindingPassiveSkill(pParams, executeParam);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
			passiveGroupFromParams.CasterEntityId = casterEntityId;
			passiveGroupFromParams.TargetEntityID = num;
			passiveGroupFromParams.PassiveGroupID = byIndex;
			passiveGroupFromParams.BDSource = executeParam.BDSource;
			PassiveGroupFromParams pParams2 = passiveGroupFromParams;
			PassiveSkillUtils.AddPassiveSkillGroup(ownerWorld, pParams2, Config.ActionParamC);
			AddBindingPassiveSkill(pParams2, executeParam);
		}
	}

	private void AddBindingPassiveSkill(PassiveGroupFromParams pParams, FSkillActionExecuteParam executeParam)
	{
		if (executeParam.SkillActionExecuteWay != ESkillActionExecuteWay.PassiveSkill || executeParam.PassiveSkillBase == null || pParams.CasterEntityId != pParams.TargetEntityID || OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup.Get(pParams.PassiveGroupID) == null)
		{
			return;
		}
		List<int> groupSkill = OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup.Get(pParams.PassiveGroupID).GroupSkill;
		for (int i = 0; i < groupSkill.Count; i++)
		{
			int num = groupSkill[i];
			if (num == executeParam.PassiveSkillBase?.SkillID)
			{
				Log.Error($"[AddPassiveSkillGroupAction][exception] PassiveId:{num}] repeat add self!!! checkConfig!!!");
				break;
			}
			executeParam.PassiveSkillBase?.AddBindingPassiveId(num);
		}
	}
}
