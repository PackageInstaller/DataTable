using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_RemoveHp : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		Unit executor = context.skill.executor;
		if (data.effectiveConfig.customConfig is SkillEffective_RemoveHp_ConfigData skillEffective_RemoveHp_ConfigData)
		{
			Skill skill = context.skill;
			EDamageFrom damageFrom = EDamageFrom.Skill;
			LFloat damage = Formula.Calculate<LFloat>(skillEffective_RemoveHp_ConfigData.damageFormula, executor, target, context.skill);
			DamageResponse damageResponse = DamageController.TakeDamageWithoutFormula(executor, target, damageFrom, hit: true, crit: false, damage, (EDamageType)(1 << skill.config.ElementType), skill.skillID, isSkill: true, skillEffective_RemoveHp_ConfigData.checkDead);
			damageResponse.noHit = true;
			return damageResponse;
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		Unit executor = context.skill.executor;
		if (action.customConfig is SkillEffectiveAction_RemoveHp_ConfigData skillEffectiveAction_RemoveHp_ConfigData)
		{
			LFloat value = skillEffectiveAction_RemoveHp_ConfigData.damage.GetValue(executor, target, context);
			Skill skill = context.skill;
			EDamageFrom damageFrom = EDamageFrom.Skill;
			DamageResponse damageResponse = DamageController.TakeDamageWithoutFormula(executor, target, damageFrom, hit: true, crit: false, value, (EDamageType)(1 << skill.config.ElementType), skill.skillID, isSkill: true, skillEffectiveAction_RemoveHp_ConfigData.checkDead);
			damageResponse.noHit = true;
			context.AddRuntimeData(target, action.guid, 2, damageResponse.finalDamage.ToLFloat());
			context.AddRuntimeData(target, action.guid, 3, damageResponse.crit);
			return damageResponse;
		}
		return null;
	}
}
