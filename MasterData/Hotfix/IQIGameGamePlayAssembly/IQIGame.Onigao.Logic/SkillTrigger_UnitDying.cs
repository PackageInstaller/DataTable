using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_UnitDying : SkillTrigger
{
	private ETargetRelation _relation;

	private int _buffTag;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.UnitDying;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_UnitDying_ConfigData skillTrigger_UnitDying_ConfigData)
		{
			_relation = (ETargetRelation)skillTrigger_UnitDying_ConfigData.relation;
			_buffTag = skillTrigger_UnitDying_ConfigData.buffTag;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<Unit, Unit>(EBattleTriggerType.Battle_UnitDying, OnEvent);
	}

	private void OnEvent(Unit dieUnit, Unit attacker)
	{
		if ((_relation == ETargetRelation.None || (_relation & BattleUtil.CheckRelation(executor, dieUnit)) != 0) && (_buffTag == 0 || dieUnit.GetComponent<BuffComponent>(ETComponentType.BuffComponent).ContainsTag(_buffTag)))
		{
			SelectParam selectParam = ClassPool.Get<SelectParam>();
			selectParam.unit = dieUnit;
			selectParam.pos = selectParam.unit.pos;
			OnTrigger(selectParam);
			ClassPool.Put(selectParam);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_relation = ETargetRelation.None;
		_buffTag = 0;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
