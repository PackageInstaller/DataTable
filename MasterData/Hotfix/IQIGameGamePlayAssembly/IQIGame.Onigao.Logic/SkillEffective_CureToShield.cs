using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_CureToShield : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		Unit executor = context.skill.executor;
		if (data.effectiveConfig.customConfig is SkillEffective_CureToShield_ConfigData { cureFormula: var cureFormula } skillEffective_CureToShield_ConfigData)
		{
			LFloat lFloat = new LFloat(isUseRawVal: true, skillEffective_CureToShield_ConfigData.shieldRate);
			CureResponse cureResponse = DamageController.TakeCureWithSkill(executor, target, cureFormula, 0, context.skill);
			int num = cureResponse.finalCure - cureResponse.realCure;
			BuffComponent component = target.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
			int nShield = (num * lFloat).ToInt();
			component.shield.AddShield(nShield, null);
			return cureResponse;
		}
		return null;
	}
}
