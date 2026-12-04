using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_ExtraSkillCd : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_ExtraSkillCd_ConfigData skillEffective_ExtraSkillCd_ConfigData)
		{
			return Execute(target, skillEffective_ExtraSkillCd_ConfigData.skillId, skillEffective_ExtraSkillCd_ConfigData.skillType, skillEffective_ExtraSkillCd_ConfigData.extraCd);
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		if (action.customConfig is SkillEffectiveAction_ExtraSkillCd_ConfigData skillEffectiveAction_ExtraSkillCd_ConfigData)
		{
			Unit executor = context.skill.executor;
			int skillID = skillEffectiveAction_ExtraSkillCd_ConfigData.skillId?.GetValue(executor, target, context).ToInt() ?? 0;
			int subCd = skillEffectiveAction_ExtraSkillCd_ConfigData.extraCd?.GetValue(executor, target, context).ToInt() ?? 0;
			return Execute(target, skillID, skillEffectiveAction_ExtraSkillCd_ConfigData.skillType, subCd);
		}
		return null;
	}

	private SkillCdResponse Execute(Unit target, int skillID, ESkillType skillType, int subCd)
	{
		SkillComponent component = target.GetComponent<SkillComponent>(ETComponentType.SkillComponent);
		Skill skill = null;
		if (skillID == 0)
		{
			List<Skill> skills = component.skills;
			for (int i = 0; i < skills.Count; i++)
			{
				Skill skill2 = skills.get_Item(i);
				if ((skill2.skillType & skillType) > ESkillType.None)
				{
					skill = skill2;
					break;
				}
			}
		}
		else
		{
			component.TryGetSkill(skillID, out skill);
		}
		if (skill != null)
		{
			skill.curCd = Math.Max(0, skill.curCd + subCd);
			SkillCdResponse skillCdResponse = ClassPool.Get<SkillCdResponse>();
			skillCdResponse.skillID = skill.skillID;
			skillCdResponse.cd = skill.curCd;
			skillCdResponse.target = target.guid;
			return skillCdResponse;
		}
		return null;
	}
}
