using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class Skilleffective_ReplaceBuffMaker : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		Replace(target, ref context);
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		Replace(target, ref context);
		return null;
	}

	private void Replace(Unit rTarget, ref SkillEffectiveContext rContext)
	{
		if (!(rContext.param is (int, int) tuple))
		{
			return;
		}
		Unit unit = rContext.skill.executor.battle.playCtrl.unitCtrl.GetUnit(tuple.Item1);
		BuffComponent buffComponent = unit?.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		if (buffComponent == null || !buffComponent.TryGet(tuple.Item2, out var buff))
		{
			return;
		}
		BuffComponent component = rTarget.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		if (buff.maker != component)
		{
			buff.SetMaker(component);
			if (buff.stack > 0)
			{
				unit.battle.playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateBuffChange(buff, 2, unit.guid));
			}
		}
	}
}
