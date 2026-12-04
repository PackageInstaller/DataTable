using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_InsertSkill : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_InsertSkill_ConfigData { skillID: var skillID } skillEffective_InsertSkill_ConfigData)
		{
			InsertSkill(skillID, skillEffective_InsertSkill_ConfigData.skillType, skillEffective_InsertSkill_ConfigData.skipWithoutTarget, target, context);
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		if (action.customConfig is SkillEffectiveAction_InsertSkill_ConfigData skillEffectiveAction_InsertSkill_ConfigData)
		{
			Unit executor = context.skill.executor;
			LFloat value = skillEffectiveAction_InsertSkill_ConfigData.skillID.GetValue(executor, target, context);
			InsertSkill(value, skillEffectiveAction_InsertSkill_ConfigData.skillType, skillEffectiveAction_InsertSkill_ConfigData.skipWithoutTarget, target, context);
		}
		return null;
	}

	private void InsertSkill(int skillID, ESkillType skillType, bool skipWithoutTarget, Unit rTarget, SkillEffectiveContext context)
	{
		SkillComponent component = rTarget.GetComponent<SkillComponent>(ETComponentType.SkillComponent);
		Skill skill;
		switch (skillID)
		{
		case 0:
			skill = component.skills.Find((Skill x) => (x.skillType & skillType) > ESkillType.None);
			break;
		case -1:
			skill = context.skill;
			break;
		default:
			component.TryGetSkill(skillID, out skill);
			break;
		}
		if (skill != null)
		{
			rTarget.battle.playCtrl.turnCtrl.InsertSkill(skill, skipWithoutTarget);
		}
		else
		{
			LogicLog.LogError($"[{rTarget.guid}]尝试插入了未拥有的技能{skillID}或技能类型{skillType}");
		}
	}
}
