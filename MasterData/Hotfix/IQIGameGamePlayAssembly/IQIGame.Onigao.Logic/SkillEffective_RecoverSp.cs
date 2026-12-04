using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_RecoverSp : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_RecoverSp_ConfigData { sp: var nValue } skillEffective_RecoverSp_ConfigData)
		{
			if (skillEffective_RecoverSp_ConfigData.isFormula)
			{
				nValue = Formula.Calculate<LFloat>(skillEffective_RecoverSp_ConfigData.sp, context.skill.executor, target, context.skill).ToInt();
			}
			target.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).RecoverSP(nValue);
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		if (action.customConfig is SkillEffectiveAction_RecoverSp_ConfigData skillEffectiveAction_RecoverSp_ConfigData)
		{
			LFloat value = skillEffectiveAction_RecoverSp_ConfigData.sp.GetValue(context.skill.executor, target, context);
			target.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).RecoverSP(value);
		}
		return null;
	}
}
