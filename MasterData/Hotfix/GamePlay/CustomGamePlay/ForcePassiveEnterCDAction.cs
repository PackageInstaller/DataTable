using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ForcePassiveEnterCD)]
public class ForcePassiveEnterCDAction : SkillActionBase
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
					ForcePassiveEnterCD(ownerWorld, list[i].ID, entityId, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			ForcePassiveEnterCD(ownerWorld, num, entityId, Config);
		}
	}

	private void ForcePassiveEnterCD(World world, uint targetEntityId, uint ownerEntityId, SkillActionConfig Config)
	{
		if (Config.ActionParamC.GetByIndex(0) > 0)
		{
			ForcePassiveEnterCDByTag(world, targetEntityId, Config);
		}
		else
		{
			ForcePassiveEnterCDByID(world, targetEntityId, Config);
		}
	}

	private void ForcePassiveEnterCDByTag(World world, uint targetEntityId, SkillActionConfig Config)
	{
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
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.AddTagListToContainer(world, Config.ActionParamA);
		EGamePlayTagMatchType byIndex = (EGamePlayTagMatchType)Config.ActionParamC.GetByIndex(1);
		float oneTimeCDTime = (float)Config.ActionParamD.GetByIndex(0) * 0.001f;
		for (int i = 0; i < component.PassiveSkillComp.AllSkillList.Count; i++)
		{
			PassiveSkillBase passiveSkillBase = component.PassiveSkillComp.AllSkillList[i];
			if (passiveSkillBase.GetSkillCfg().PassiveGamePlayTagContainer.HasTagByMatchType(world, obj, byIndex))
			{
				passiveSkillBase.ForceEnterCD(oneTimeCDTime);
			}
		}
		CommonObjectPool.Instance().RecycleToPool(ref obj);
	}

	private void ForcePassiveEnterCDByID(World world, uint targetEntityId, SkillActionConfig Config)
	{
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
		List<int> actionParamA = Config.ActionParamA;
		float oneTimeCDTime = (float)Config.ActionParamD.GetByIndex(0) * 0.001f;
		for (int i = 0; i < component.PassiveSkillComp.AllSkillList.Count; i++)
		{
			PassiveSkillBase passiveSkillBase = component.PassiveSkillComp.AllSkillList[i];
			if (actionParamA.Contains(passiveSkillBase.SkillID))
			{
				passiveSkillBase.ForceEnterCD(oneTimeCDTime);
			}
		}
	}
}
