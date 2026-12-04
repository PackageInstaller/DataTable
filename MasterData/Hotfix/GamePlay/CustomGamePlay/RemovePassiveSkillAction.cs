#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.RemovePassiveSkill)]
public class RemovePassiveSkillAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (!OwnerWorld.IsRunningDedicatedServer() && !OwnerWorld.IsStandalone)
		{
			return;
		}
		if (Config.ActionParamA.Count < 1 || Config.ActionParamB.Count < 1)
		{
			Log.Error($"[PassiveSkill]SkillAction Config is Wrong,SkillID{Config.Id}");
			return;
		}
		int byIndex = Config.ActionParamA.GetByIndex(0);
		int byIndex2 = Config.ActionParamC.GetByIndex(0);
		bool isKeepOneStack = Config.ActionParamC.GetByIndex(1) > 0;
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		World ownerWorld = OwnerWorld;
		if (Config.ActionParamB.Count > 1)
		{
			int byIndex3 = Config.ActionParamB.GetByIndex(1);
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex3, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					HandleRemovePassive(ownerWorld, list[i].ID, senderId, byIndex, byIndex2, isKeepOneStack, ref executeParam);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			HandleRemovePassive(ownerWorld, num, senderId, byIndex, byIndex2, isKeepOneStack, ref executeParam);
		}
	}

	private void HandleRemovePassive(World world, uint carrierID, uint fromId, int passiveId, int removeStack, bool isKeepOneStack, ref FSkillActionExecuteParam executeParam)
	{
		if (removeStack == 0)
		{
			PassiveSkillUtils.RemovePassiveSKill(world, carrierID, fromId, passiveId, 0, executeParam.BDSource);
			return;
		}
		Entity entity = world.GetEntity(carrierID);
		if (entity == null)
		{
			return;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
		if (component == null || !component.PassiveSkillComp.AllSkillDic.TryGetValue(passiveId, out PassiveSkillBase value))
		{
			return;
		}
		if (value.GetStack() <= removeStack && !isKeepOneStack)
		{
			PassiveSkillUtils.RemovePassiveSKill(world, carrierID, fromId, passiveId, 0, executeParam.BDSource);
			return;
		}
		if ((value.GetStack() - removeStack < 1) & isKeepOneStack)
		{
			if (value.GetStack() == 1)
			{
				return;
			}
			removeStack = value.GetStack() - 1;
		}
		PassiveSkillUtils.RemovePassiveSKill(world, carrierID, fromId, passiveId, removeStack, executeParam.BDSource);
	}
}
