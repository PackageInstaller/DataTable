using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_DamageRedirection : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_DamageRedirection_ConfigData skillEffective_DamageRedirection_ConfigData && context.param is DamageResponse damageResponse)
		{
			LFloat value = skillEffective_DamageRedirection_ConfigData.redirection.GetValue(context.skill.executor, target, 0, damageResponse.finalDamage.ToLFloat(), context.skill);
			LFloat value2 = skillEffective_DamageRedirection_ConfigData.damage.GetValue(context.skill.executor, target, 0, value, context.skill);
			return Execute(context.skill.executor, target, context, value, value2, damageResponse);
		}
		return null;
	}

	private DamageResponse Execute(Unit executor, Unit target, SkillEffectiveContext context, LFloat redirection, LFloat damage, DamageResponse oldDamage)
	{
		oldDamage.finalDamage = LMath.Max(oldDamage.finalDamage - redirection, LFloat.zero);
		return DamageController.TakeDamageWithoutFormula(executor, target, EDamageFrom.Skill, hit: true, crit: false, damage, (EDamageType)(1 << context.skill.config.ElementType), context.skill.skillID, isSkill: true);
	}
}
