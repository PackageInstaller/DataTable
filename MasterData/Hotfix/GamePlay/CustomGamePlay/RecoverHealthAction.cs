using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.RecoverHealth)]
public class RecoverHealthAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		bool isFixedValue = Config.ActionParamA.GetByIndex(0) == 0;
		uint num = DecideTarget(Config.ActionParamA.GetByIndex(1), entityId, senderId, casterId);
		World ownerWorld = OwnerWorld;
		if (Config.ActionParamA.Count > 2)
		{
			int byIndex = Config.ActionParamA.GetByIndex(2);
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					RealAddHealth(ownerWorld, list[i].ID, casterId, isFixedValue, Config, executeParam);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealAddHealth(ownerWorld, num, casterId, isFixedValue, Config, executeParam);
		}
	}

	private void RealAddHealth(World world, uint targetId, uint casterId, bool isFixedValue, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.MaxHealth);
		float num = 0f;
		num = ((!isFixedValue) ? ((float)Config.ActionParamB.GetByIndex(0) * 0.001f * finalPropertyValue) : ((float)Config.ActionParamB.GetByIndex(0)));
		ApplyHealInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyHealInfo>();
		oneObject.HealNum.ArmorNum = 0f;
		oneObject.HealNum.HealthNum = num;
		oneObject.HealWay = EHealWay.PassiveSkill;
		if (executeParam.SkillActionExecuteWay == ESkillActionExecuteWay.Ability)
		{
			oneObject.HealWay = EHealWay.Ability;
		}
		oneObject.TargetEntityId = targetId;
		oneObject.CasterEntityId = casterId;
		oneObject.BDSource = executeParam.BDSource;
		GamePlayStaticUtils.ApplyHealEffectTo(world, oneObject);
	}
}
