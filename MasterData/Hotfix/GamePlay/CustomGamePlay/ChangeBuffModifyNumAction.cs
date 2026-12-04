using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ChangeBuffModifyNum)]
public class ChangeBuffModifyNumAction : SkillActionBase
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
					ChangeBuffModifyNum(OwnerWorld, list[i].ID, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			ChangeBuffModifyNum(OwnerWorld, num, Config);
		}
	}

	private void ChangeBuffModifyNum(World world, uint targetEntityId, SkillActionConfig Config)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		BuffComponent component = entity.GetComponent<BuffComponent, Game>();
		if (component == null)
		{
			return;
		}
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.Initialize(Config.ActionParamA.Count);
		obj.AddTagListToContainer(OwnerWorld, Config.ActionParamA);
		EGamePlayTagMatchType byIndex = (EGamePlayTagMatchType)Config.ActionParamC.GetByIndex(0);
		EModifyType byIndex2 = (EModifyType)Config.ActionParamD.GetByIndex(0);
		float changeNum = (float)Config.ActionParamD.GetByIndex(1) * 0.001f;
		GamePlayTagContainerCfg obj2 = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		for (int i = 0; i < component.AppendBuffData.buffInstanceList.Count; i++)
		{
			if (component.AppendBuffData.buffInstanceList[i] is PropertyChangeBuff propertyChangeBuff)
			{
				obj2.Reset();
				obj2.AddTagListToContainer(world, propertyChangeBuff.buffModel.buffCfg.GamePlayTags);
				if (obj2.HasTagByMatchType(world, obj, byIndex))
				{
					propertyChangeBuff.ChangeModifierNum(world, byIndex2, changeNum);
				}
			}
		}
		CommonObjectPool.Instance().RecycleToPool(ref obj2);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
	}
}
