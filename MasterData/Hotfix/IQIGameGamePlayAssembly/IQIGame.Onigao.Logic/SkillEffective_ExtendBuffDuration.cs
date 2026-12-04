using System;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_ExtendBuffDuration : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_ExtendBuffDuration_ConfigData { buffID: var buffID } skillEffective_ExtendBuffDuration_ConfigData)
		{
			Unit executor = context.skill.executor;
			int valueToInt = buffID.GetValueToInt(executor, target, LFloat.zero);
			int valueToInt2 = skillEffective_ExtendBuffDuration_ConfigData.extend.GetValueToInt(executor, target, LFloat.zero);
			Extend(executor, target, valueToInt, valueToInt2);
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		if (action.customConfig is SkillEffectiveAction_ExtendBuffDuration_ConfigData skillEffectiveAction_ExtendBuffDuration_ConfigData)
		{
			Unit executor = context.skill.executor;
			int nBuffID = skillEffectiveAction_ExtendBuffDuration_ConfigData.buffID.GetValue(executor, target, context).ToInt();
			int nExtend = skillEffectiveAction_ExtendBuffDuration_ConfigData.extend.GetValue(executor, target, context).ToInt();
			Extend(executor, target, nBuffID, nExtend);
		}
		return null;
	}

	private void Extend(Unit rAttacker, Unit rTarget, int nBuffID, int nExtend)
	{
		foreach (BuffHandler buff in rTarget.GetComponent<BuffComponent>(ETComponentType.BuffComponent).buffList)
		{
			if (buff.guid != 0 && buff.buffID == nBuffID && buff.timeDuration > 0)
			{
				buff.timeDuration = Math.Max(buff.timeDuration + nExtend, 0);
			}
		}
	}
}
