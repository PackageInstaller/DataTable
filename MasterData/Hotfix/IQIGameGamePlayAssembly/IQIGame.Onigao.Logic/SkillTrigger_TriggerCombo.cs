using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_TriggerCombo : SkillTrigger
{
	protected override ESkillTriggerType triggerType => ESkillTriggerType.TriggerCombo;

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<Unit, Unit, SkillEffectiveContext>(EBattleTriggerType.Battle_TriggerCombo, OnEvent);
	}

	private void OnEvent(Unit trigger, Unit combo, SkillEffectiveContext context)
	{
		if (skill.executor.guid == combo.guid)
		{
			if ((skill.skillType & ESkillType.ComboSkill) > ESkillType.None)
			{
				skill.executor.battle.playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateTriggerCombo(trigger, combo));
			}
			SelectParam selectParam = ClassPool.Get<SelectParam>();
			selectParam.unit = context.selectParam.unit;
			selectParam.pos = context.selectParam.pos;
			OnTrigger(selectParam);
			ClassPool.Put(selectParam);
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
