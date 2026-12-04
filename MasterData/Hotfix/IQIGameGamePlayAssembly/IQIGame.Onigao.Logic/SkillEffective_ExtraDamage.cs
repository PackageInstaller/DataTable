using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_ExtraDamage : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_ExtraDamage_ConfigData skillEffective_ExtraDamage_ConfigData && context.param is DamageResponse damageResponse)
		{
			Unit unit = target.battle.playCtrl.unitCtrl.GetUnit(damageResponse.attacker);
			EDamageFrom damageFrom = EDamageFrom.Skill;
			EDamageType damageType = (EDamageType)(1 << context.skill.config.ElementType);
			DamageDynamicInfo damageAdditionInfo = DamageController.GetDamageAdditionInfo(unit, target, EDamageFrom.Skill, context.damageType, context.correct.tempDamageModify, context.correct.tempDamageReduction);
			int num = Formula.CalculateDamage<LFloat, int, int>(skillEffective_ExtraDamage_ConfigData.damageFormula, unit, target, context.skill, damageAdditionInfo, damageResponse.finalDamage, 0).ToInt();
			return DamageController.TakeDamageWithoutFormula(unit, target, damageFrom, hit: true, crit: false, num, damageType, context.skill.skillID, isSkill: true, skillEffective_ExtraDamage_ConfigData.checkDead);
		}
		return null;
	}
}
