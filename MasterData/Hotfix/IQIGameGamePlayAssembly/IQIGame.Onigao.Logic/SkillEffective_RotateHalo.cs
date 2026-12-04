using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_RotateHalo : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_RotateHalo_ConfigData skillEffective_RotateHalo_ConfigData)
		{
			Unit executor = context.skill.executor;
			int sourceBuffId = skillEffective_RotateHalo_ConfigData.buffID.GetValue(executor, target, LFloat.zero, context.skill).ToInt();
			LFloat value = skillEffective_RotateHalo_ConfigData.targetAngle.GetValue(executor, target, LFloat.zero, context.skill);
			target?.GetComponent<HaloComponent>(ETComponentType.HaloComponent)?.SetMainHalosAngleBySourceBuffId(sourceBuffId, value);
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		if (action.customConfig is SkillEffectiveAction_RotateHalo_ConfigData skillEffectiveAction_RotateHalo_ConfigData)
		{
			Unit executor = context.skill.executor;
			int sourceBuffId = skillEffectiveAction_RotateHalo_ConfigData.buffID?.GetValue(executor, target, context).ToInt() ?? 0;
			LFloat targetAngle = skillEffectiveAction_RotateHalo_ConfigData.targetAngle?.GetValue(executor, target, context) ?? LFloat.zero;
			target?.GetComponent<HaloComponent>(ETComponentType.HaloComponent)?.SetMainHalosAngleBySourceBuffId(sourceBuffId, targetAngle);
		}
		return null;
	}
}
