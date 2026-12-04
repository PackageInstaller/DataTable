using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_TurnStart : SkillTrigger
{
	private ETargetRelation _relation;

	private int _buffTag;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.TurnStart;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_Turn_ConfigData skillTrigger_Turn_ConfigData)
		{
			_relation = skillTrigger_Turn_ConfigData.relation;
			_buffTag = skillTrigger_Turn_ConfigData.buffTag;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<Unit>(EBattleTriggerType.Battle_TurnStart, OnEvent);
	}

	private void OnEvent(Unit unit)
	{
		if (_relation != ETargetRelation.None)
		{
			ETargetRelation eTargetRelation = BattleUtil.CheckRelation(executor, unit);
			if ((_relation & eTargetRelation) == 0)
			{
				return;
			}
		}
		if (_buffTag <= 0 || unit.GetComponent<BuffComponent>(ETComponentType.BuffComponent).ContainsTag(_buffTag))
		{
			SelectParam selectParam = ClassPool.Get<SelectParam>();
			selectParam.unit = unit;
			selectParam.pos = selectParam.unit.pos;
			OnTrigger(selectParam);
			ClassPool.Put(selectParam);
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}

	public override void OnReset()
	{
		base.OnReset();
		_relation = ETargetRelation.None;
		_buffTag = 0;
	}
}
