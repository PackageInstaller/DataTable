using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Buff : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_Buff_ConfigData { buffID: var buffID, stack: var stack } skillEffective_Buff_ConfigData)
		{
			Unit executor = context.skill.executor;
			LFloat value = buffID.GetValue(executor, target, 0, context.skill);
			LFloat value2 = stack.GetValue(executor, target, 1, context.skill);
			LFloat value3 = skillEffective_Buff_ConfigData.param.GetValue(executor, target, 0, context.skill);
			bool bAdd = !skillEffective_Buff_ConfigData.remove;
			Unit rTarget = (skillEffective_Buff_ConfigData.activeToExecutor ? executor : target);
			return Add(executor, rTarget, value, value2, bAdd, value3, context);
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		if (action.customConfig is SkillEffectiveAction_Buff_ConfigData skillEffectiveAction_Buff_ConfigData)
		{
			Unit executor = context.skill.executor;
			int nBuffID = skillEffectiveAction_Buff_ConfigData.buffID.GetValue(executor, target, context).ToInt();
			int nStack = skillEffectiveAction_Buff_ConfigData.stack?.GetValue(executor, target, context).ToInt() ?? 1;
			int nParam = skillEffectiveAction_Buff_ConfigData.param?.GetValue(executor, target, context).ToInt() ?? 0;
			bool bAdd = !skillEffectiveAction_Buff_ConfigData.remove;
			Unit rTarget = (skillEffectiveAction_Buff_ConfigData.activeToExecutor ? executor : target);
			return Add(executor, rTarget, nBuffID, nStack, bAdd, nParam, context);
		}
		return null;
	}

	private BuffData Add(Unit rAttacker, Unit rTarget, int nBuffID, int nStack, bool bAdd, int nParam, SkillEffectiveContext context)
	{
		if (rTarget == null)
		{
			return null;
		}
		BuffComponent maker = rAttacker?.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		BuffComponent component = rTarget.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		if (component == null)
		{
			return null;
		}
		if (bAdd)
		{
			return BuffData.Create(BuffController.Add(maker, component, nBuffID, nStack, nParam));
		}
		component.Remove(nBuffID, nStack);
		return null;
	}
}
