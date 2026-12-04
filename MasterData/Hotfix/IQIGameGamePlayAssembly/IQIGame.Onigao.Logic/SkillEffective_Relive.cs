using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Relive : SkillEffective
{
	protected override bool attackDead => true;

	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		Unit executor = context.skill.executor;
		if (data.effectiveConfig.customConfig is SkillEffective_Relive_ConfigData skillEffective_Relive_ConfigData)
		{
			DeadComponent component = target.GetComponent<DeadComponent>(ETComponentType.DeadComponent);
			if (component != null && component.fakeDead)
			{
				component.Relive();
				target.DeleteComponent(ETComponentType.DeadComponent);
				target.battle?.playCtrl?.haloCtrl.SetDirty();
				return DamageController.TakeCureWithSkill(executor, target, skillEffective_Relive_ConfigData.cureFormula, 0, context.skill);
			}
		}
		return null;
	}
}
