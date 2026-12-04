using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.LoseHealthAction)]
public class LoseHealthAction : SkillActionBase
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
					RealLoseHealth(OwnerWorld, list[i].ID, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealLoseHealth(OwnerWorld, num, Config);
		}
	}

	private void RealLoseHealth(World world, uint targetEntityId, SkillActionConfig Config)
	{
		if (world.GetEntity(targetEntityId) == null)
		{
			return;
		}
		int byIndex = Config.ActionParamA.GetByIndex(2);
		EPropertyEnum propertyEnum = ((byIndex == 0) ? EPropertyEnum.Health : EPropertyEnum.Armor);
		EPropertyEnum propertyEnum2 = ((byIndex == 0) ? EPropertyEnum.MaxHealth : EPropertyEnum.MaxArmor);
		int byIndex2 = Config.ActionParamA.GetByIndex(0);
		float num = (float)Config.ActionParamA.GetByIndex(1) * 0.001f;
		if (!(GamePlayStaticUtils.GetFinalPropertyValue(world, targetEntityId, propertyEnum) <= 1f) && !world.GetEntity(targetEntityId).HasTag(17))
		{
			float num2 = 0f;
			switch (byIndex2)
			{
			case 1:
				num2 = num;
				break;
			case 0:
				num2 = GamePlayStaticUtils.GetFinalPropertyValue(world, targetEntityId, propertyEnum2) * num;
				break;
			}
			if (num2 >= GamePlayStaticUtils.GetFinalPropertyValue(world, targetEntityId, propertyEnum) - 1f)
			{
				num2 = GamePlayStaticUtils.GetFinalPropertyValue(world, targetEntityId, propertyEnum) - 1f;
			}
			GamePlayStaticUtils.ChangeProperty(world, targetEntityId, propertyEnum, -1f * num2);
		}
	}
}
