using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.RemovePassiveSkillGroup)]
public class RemovePassiveSkillGroupAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (OwnerWorld.IsRunningClient() && !OwnerWorld.IsStandalone)
		{
			return;
		}
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		World ownerWorld = OwnerWorld;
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
					RealRemovePassiveSkillGroup(ownerWorld, list[i].ID, entityId, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealRemovePassiveSkillGroup(ownerWorld, num, entityId, Config);
		}
	}

	private void RealRemovePassiveSkillGroup(World world, uint carrierID, uint casterID, SkillActionConfig Config)
	{
		if (Config.ActionParamC.GetByIndex(0) != 1)
		{
			int byIndex = Config.ActionParamA.GetByIndex(0);
			PassiveSkillUtils.RemovePassiveSkillGroup(world, carrierID, casterID, byIndex);
			return;
		}
		EGamePlayTagMatchType byIndex2 = (EGamePlayTagMatchType)Config.ActionParamC.GetByIndex(1);
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.AddTagListToContainer(world, Config.ActionParamA);
		PassiveSkillUtils.RemovePassiveSkillByTag(world, carrierID, casterID, obj, byIndex2);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
	}
}
