using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_ReplaceSkillType : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_RepalceSkillType_ConfigData skillEffective_RepalceSkillType_ConfigData && context.param is SkillPart { skill: var skill })
		{
			skill.tempType |= (ESkillType)skillEffective_RepalceSkillType_ConfigData.skillType;
		}
		return null;
	}
}
