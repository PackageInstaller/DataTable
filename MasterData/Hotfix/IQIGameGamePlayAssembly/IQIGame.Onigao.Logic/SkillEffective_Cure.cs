using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Cure : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		Unit executor = context.skill.executor;
		if (data.effectiveConfig.customConfig is SkillEffective_Cure_ConfigData skillEffective_Cure_ConfigData)
		{
			CureResponse cureResponse = DamageController.TakeCureWithSkill(executor, target, skillEffective_Cure_ConfigData.cureFormula, skillEffective_Cure_ConfigData.critFormula, context.skill);
			executor.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_SkillCure, cureResponse, context.skill);
			return cureResponse;
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		Unit executor = context.skill.executor;
		if (action.customConfig is SkillEffectiveAction_Cure_ConfigData skillEffectiveAction_Cure_ConfigData)
		{
			LFloat value = skillEffectiveAction_Cure_ConfigData.cure.GetValue(executor, target, context);
			bool value2 = skillEffectiveAction_Cure_ConfigData.crit.GetValue(executor, target, context);
			CureResponse cureResponse = DamageController.TakeCureWithoutFormula(executor, target, value, value2, context.skill.skillID);
			executor.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_SkillCure, cureResponse, context.skill);
			context.AddRuntimeData(target, action.guid, 0, cureResponse.realCure.ToLFloat());
			int v = 0;
			if (cureResponse.realCure < cureResponse.finalCure)
			{
				v = cureResponse.finalCure - cureResponse.realCure;
			}
			context.AddRuntimeData(target, action.guid, 1, v.ToLFloat());
			return cureResponse;
		}
		return null;
	}
}
