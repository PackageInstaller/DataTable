using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ApplyHealAction)]
public class ApplyHealAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (OwnerWorld.IsRunningClient() && !OwnerWorld.IsStandalone)
		{
			return;
		}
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
					RealApplyHealEffect(OwnerWorld, list[i].ID, entityId, senderId, casterId, Config, executeParam);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealApplyHealEffect(OwnerWorld, num, entityId, senderId, casterId, Config, executeParam);
		}
	}

	private void RealApplyHealEffect(World world, uint targetEntityId, uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		float num = (float)Config.ActionParamA.GetByIndex(0) * 0.001f;
		float num2 = (float)Config.ActionParamA.GetByIndex(1) * 0.001f;
		bool isOverHealToArmor = Config.ActionParamA.GetByIndex(2) > 0;
		bool flag = Config.ActionParamA.GetByIndex(3) > 0;
		uint entityId2 = ((Config.ActionParamA.GetByIndex(4) == 0) ? entityId : targetEntityId);
		float old = num;
		float old2 = num2;
		if (flag)
		{
			old = GamePlayStaticUtils.GetFinalPropertyValue(world, entityId2, EPropertyEnum.MaxHealth) * num;
			old2 = GamePlayStaticUtils.GetFinalPropertyValue(world, entityId2, EPropertyEnum.MaxArmor) * num2;
		}
		old = executeParam.RankFactor.Modify(old);
		old2 = executeParam.RankFactor.Modify(old2);
		ApplyHealInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyHealInfo>();
		oneObject.HealNum.HealthNum = old;
		oneObject.HealNum.ArmorNum = old2;
		oneObject.TargetEntityId = targetEntityId;
		oneObject.CasterEntityId = casterId;
		oneObject.OriginalSenderId = senderId;
		oneObject.HealWay = EHealWay.PassiveSkill;
		oneObject.IsOverHealToArmor = isOverHealToArmor;
		oneObject.BDSource = executeParam.BDSource;
		if (executeParam.SkillActionExecuteWay == ESkillActionExecuteWay.Ability)
		{
			oneObject.HealWay = EHealWay.Ability;
		}
		oneObject.SetGamePlayTagContainer(world, Config.ActionParamC);
		GamePlayStaticUtils.ApplyHealEffectTo(world, oneObject);
	}
}
