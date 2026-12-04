using System;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_RecoverWeakness : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_RecoverWeakness_ConfigData skillEffective_RecoverWeakness_ConfigData)
		{
			Unit executor = context.skill.executor;
			int recover = skillEffective_RecoverWeakness_ConfigData.recover.GetValue(executor, target, 0, context.skill).ToInt();
			RecoverWeakness(target, recover);
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		if (action.customConfig is SkillEffectiveAction_RecoverWeakness_ConfigData skillEffectiveAction_RecoverWeakness_ConfigData)
		{
			Unit executor = context.skill.executor;
			int recover = skillEffectiveAction_RecoverWeakness_ConfigData.recover.GetValue(executor, target, context).ToInt();
			RecoverWeakness(target, recover);
		}
		return null;
	}

	private void RecoverWeakness(Unit target, int recover)
	{
		if (!target.InWeaknessBreak())
		{
			int val = target.weaknessPoint + recover;
			target.weaknessPoint = Math.Min(val, target.maxWeaknessPoint);
		}
	}
}
