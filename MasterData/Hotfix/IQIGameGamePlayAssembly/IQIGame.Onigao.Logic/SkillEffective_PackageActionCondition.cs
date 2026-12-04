using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_PackageActionCondition : SkillEffective
{
	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		if (action.customConfig is SkillEffectiveAction_PackageActionCondition_ConfigData skillEffectiveAction_PackageActionCondition_ConfigData)
		{
			Unit executor = context.skill.executor;
			SkillEffectiveAction_ParamBool condition = skillEffectiveAction_PackageActionCondition_ConfigData.condition;
			if (condition == null || condition.GetValue(executor, target, context))
			{
				return SkillEffective_Package.PackageOnExecute(skillEffectiveAction_PackageActionCondition_ConfigData.trueActions, target, ref context, effectiveIndex);
			}
			return SkillEffective_Package.PackageOnExecute(skillEffectiveAction_PackageActionCondition_ConfigData.falseActions, target, ref context, effectiveIndex);
		}
		return null;
	}
}
