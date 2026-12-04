using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_ReplaceBuffDotType : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_RepalceBuffDotType_ConfigData skillEffective_RepalceBuffDotType_ConfigData && context.param is (int, int) tuple)
		{
			BuffComponent buffComponent = context.skill.executor.battle.playCtrl.unitCtrl.GetUnit(tuple.Item1)?.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
			if (buffComponent != null && buffComponent.TryGet(tuple.Item2, out var buff))
			{
				buff.dotType = skillEffective_RepalceBuffDotType_ConfigData.dotType;
			}
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		if (action.customConfig is SkillEffectiveAction_RepalceBuffDotType_ConfigData skillEffectiveAction_RepalceBuffDotType_ConfigData && context.param is (int, int) tuple)
		{
			BuffComponent buffComponent = context.skill.executor.battle.playCtrl.unitCtrl.GetUnit(tuple.Item1)?.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
			if (buffComponent != null && buffComponent.TryGet(tuple.Item2, out var buff))
			{
				buff.dotType = skillEffectiveAction_RepalceBuffDotType_ConfigData.dotType;
			}
		}
		return null;
	}
}
