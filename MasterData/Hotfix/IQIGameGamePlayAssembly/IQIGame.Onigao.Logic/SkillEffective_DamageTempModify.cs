using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_DamageTempModify : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_DamageTempModify_ConfigData skillEffective_DamageTempModify_ConfigData && context.param is SkillCorrect skillCorrect)
		{
			Unit executor = context.skill.executor;
			skillCorrect.tempDamageModify = skillEffective_DamageTempModify_ConfigData.damageModify.GetValue(executor, target, LFloat.zero, context.skill);
			skillCorrect.tempDamageReduction = skillEffective_DamageTempModify_ConfigData.hurtModify.GetValue(executor, target, LFloat.zero, context.skill);
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		if (action.customConfig is SkillEffectiveAction_DamageTempModify_ConfigData skillEffectiveAction_DamageTempModify_ConfigData && context.param is SkillCorrect skillCorrect)
		{
			Unit executor = context.skill.executor;
			skillCorrect.tempDamageModify = skillEffectiveAction_DamageTempModify_ConfigData.damageModify?.GetValue(executor, target, context) ?? LFloat.zero;
			skillCorrect.tempDamageReduction = skillEffectiveAction_DamageTempModify_ConfigData.hurtModify?.GetValue(executor, target, context) ?? LFloat.zero;
		}
		return null;
	}
}
