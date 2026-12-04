using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Damage : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		Unit executor = context.skill.executor;
		if (data.effectiveConfig.customConfig is SkillEffective_Damage_ConfigData skillEffective_Damage_ConfigData)
		{
			target.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_SkillDamageBefore, context, target, skillEffective_Damage_ConfigData.damageFrom);
			Skill skill = context.skill;
			EDamageType damageType = (EDamageType)(1 << skill.config.ElementType);
			DamageController.TakeWeaknessHit(executor, target, damageType, skill.config.WeaknessHit);
			EDamageFrom damageFrom = skillEffective_Damage_ConfigData.damageFrom;
			DamageResponse damageResponse = DamageController.TakeDamageBySkill(executor, target, context.skill, context.correct, skillEffective_Damage_ConfigData.hitFormula, skillEffective_Damage_ConfigData.critFormula, skillEffective_Damage_ConfigData.damageFormula, skillEffective_Damage_ConfigData.checkDead, damageFrom);
			target.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent).SetProperty(ECustomProperty.LastHitSelf, executor.guid, ETAnyType.Int32);
			executor.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent).SetProperty(ECustomProperty.LastHitTarget, target.guid, ETAnyType.Int32);
			executor.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_SkillDamage, damageResponse, context, target);
			return damageResponse;
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		Unit executor = context.skill.executor;
		if (action.customConfig is SkillEffectiveAction_Damage_ConfigData skillEffectiveAction_Damage_ConfigData)
		{
			target.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_SkillDamageBefore, context, target, skillEffectiveAction_Damage_ConfigData.damageFrom);
			Skill skill = context.skill;
			context.damageType = (EDamageType)(1 << skill.config.ElementType);
			bool hit = skillEffectiveAction_Damage_ConfigData.hit?.GetValue(executor, target, context) ?? true;
			bool crit = skillEffectiveAction_Damage_ConfigData.crit?.GetValue(executor, target, context) ?? false;
			LFloat value = skillEffectiveAction_Damage_ConfigData.damage.GetValue(executor, target, context);
			EDamageFrom damageFrom = skillEffectiveAction_Damage_ConfigData.damageFrom;
			EBackstabType backstab = target.CheckBackstab(executor.pos - target.pos);
			DamageResponse damageResponse = DamageController.TakeDamageWithoutFormula(executor, target, damageFrom, hit, crit, value, context.damageType, skill.skillID, isSkill: true, skillEffectiveAction_Damage_ConfigData.checkDead, backstab);
			context.AddRuntimeData(target, action.guid, 2, damageResponse.finalDamage.ToLFloat());
			context.AddRuntimeData(target, action.guid, 3, damageResponse.crit);
			target.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent).SetProperty(ECustomProperty.LastHitSelf, executor.guid, ETAnyType.Int32);
			executor.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent).SetProperty(ECustomProperty.LastHitTarget, target.guid, ETAnyType.Int32);
			executor.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_SkillDamage, damageResponse, context, target);
			return damageResponse;
		}
		return null;
	}
}
