using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_HpToShield : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_HpToShield_ConfigData { hpFormula: var hpFormula } skillEffective_HpToShield_ConfigData)
		{
			LFloat lFloat = new LFloat(isUseRawVal: true, skillEffective_HpToShield_ConfigData.shieldRate);
			AttributeComponent component = target.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
			component.Get(EAttributeType.MaxHp);
			int num = LMath.Clamp(max: component.Get(EAttributeType.Hp) - 1, a: Formula.Calculate<LFloat>(hpFormula, context.skill.executor, target), min: LFloat.zero).ToInt();
			DamageController.RemoveHpWithoutDamage(target, num);
			BuffComponent component2 = target.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
			int param = (num * lFloat).ToInt();
			BuffHandler buffHandler = BuffController.Add(context.skill.executor.GetComponent<BuffComponent>(ETComponentType.BuffComponent), component2, skillEffective_HpToShield_ConfigData.shieldBuffID, 1, param);
			if (buffHandler != null)
			{
				return BuffData.Create(buffHandler);
			}
		}
		return null;
	}
}
