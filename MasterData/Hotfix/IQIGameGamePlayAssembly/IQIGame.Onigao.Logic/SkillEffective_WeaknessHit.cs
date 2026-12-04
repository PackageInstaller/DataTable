using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_WeaknessHit : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		Execute(target, context);
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		int extraCount = 0;
		if (action.customConfig is SkillEffectiveAction_WeaknessHit_ConfigData skillEffectiveAction_WeaknessHit_ConfigData)
		{
			Unit executor = context.skill.executor;
			extraCount = skillEffectiveAction_WeaknessHit_ConfigData.extraWeakness?.GetValue(executor, target, context) ?? ((LFloat)0);
		}
		Execute(target, context, extraCount);
		return null;
	}

	private void Execute(Unit rTarget, SkillEffectiveContext rContext, int extraCount = 0)
	{
		Unit executor = rContext.skill.executor;
		Skill skill = rContext.skill;
		EDamageType damageType = (EDamageType)(1 << skill.config.ElementType);
		DamageController.TakeWeaknessHit(executor, rTarget, damageType, skill.config.WeaknessHit + extraCount);
	}
}
