using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_RoundStart : SkillTrigger
{
	protected override ESkillTriggerType triggerType => ESkillTriggerType.RoundStart;

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener(EBattleTriggerType.Battle_RoundStart, OnEvent);
	}

	private void OnEvent()
	{
		SelectParam selectParam = ClassPool.Get<SelectParam>();
		selectParam.unit = skill.executor;
		selectParam.pos = selectParam.unit.pos;
		OnTrigger(selectParam);
		ClassPool.Put(selectParam);
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
