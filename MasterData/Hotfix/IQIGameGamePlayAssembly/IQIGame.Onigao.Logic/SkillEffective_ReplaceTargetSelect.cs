using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_ReplaceTargetSelect : SkillEffective
{
	public override void OnInitialize(SkillEffectiveData rData)
	{
		base.OnInitialize(rData);
		if (rData.effectiveConfig.customConfig is SkillEffective_ReplaceTargetSelect_ConfigData skillEffective_ReplaceTargetSelect_ConfigData)
		{
			TargetSelect runtimeData = TargetSelectFactory.CreateTargetSelectBySkill(rData.skill, skillEffective_ReplaceTargetSelect_ConfigData.select);
			rData.runtimeData = runtimeData;
		}
	}

	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_RepalceSkillType_ConfigData && context.param is SkillPart skillPart)
		{
			skillPart.tempSelect = data.runtimeData as TargetSelect;
		}
		return null;
	}
}
