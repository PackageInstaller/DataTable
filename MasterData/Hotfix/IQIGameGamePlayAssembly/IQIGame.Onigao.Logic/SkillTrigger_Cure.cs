using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_Cure : SkillTrigger
{
	private ESkillType _skillType;

	private int _skillTag;

	private ETargetRelation _attackerRelation;

	private int _attackerBuffTag;

	private ETargetRelation _defenderRelation;

	private int _defenderBuffTag;

	private bool _selectDefender;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.Cure;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_Cure_ConfigData skillTrigger_Cure_ConfigData)
		{
			_skillType = (ESkillType)skillTrigger_Cure_ConfigData.skillType;
			_skillTag = skillTrigger_Cure_ConfigData.skillTag;
			_attackerBuffTag = skillTrigger_Cure_ConfigData.attackerBuffDesc;
			_attackerRelation = (ETargetRelation)skillTrigger_Cure_ConfigData.attackerRelation;
			_defenderBuffTag = skillTrigger_Cure_ConfigData.defenderBuffDesc;
			_defenderRelation = (ETargetRelation)skillTrigger_Cure_ConfigData.defenderRelation;
			_selectDefender = skillTrigger_Cure_ConfigData.selectDefender;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<CureResponse, Skill>(EBattleTriggerType.Battle_SkillCure, OnEvent);
	}

	private void OnEvent(CureResponse resp, Skill cureSkill)
	{
		Unit unit = executor.battle.playCtrl.unitCtrl.GetUnit(resp.defender);
		Unit unit2 = executor.battle.playCtrl.unitCtrl.GetUnit(resp.attacker);
		if (unit == null || unit2 == null || (cureSkill != null && ((_skillType != ESkillType.None && (cureSkill.skillType & _skillType) == 0) || (_skillTag > 0 && !cureSkill.config.SkillTag.Contains(_skillTag)))))
		{
			return;
		}
		if (_attackerRelation != ETargetRelation.None)
		{
			ETargetRelation eTargetRelation = BattleUtil.CheckRelation(executor, unit2);
			if ((_attackerRelation & eTargetRelation) == 0)
			{
				return;
			}
		}
		if (_defenderRelation != ETargetRelation.None)
		{
			ETargetRelation eTargetRelation2 = BattleUtil.CheckRelation(executor, unit);
			if ((_defenderRelation & eTargetRelation2) == 0)
			{
				return;
			}
		}
		if ((_attackerBuffTag <= 0 || unit2.GetComponent<BuffComponent>(ETComponentType.BuffComponent).ContainsTag(_attackerBuffTag)) && (_defenderBuffTag <= 0 || unit.GetComponent<BuffComponent>(ETComponentType.BuffComponent).ContainsTag(_defenderBuffTag)))
		{
			SelectParam selectParam = ClassPool.Get<SelectParam>();
			selectParam.unit = (_selectDefender ? unit : unit2);
			selectParam.pos = selectParam.unit.pos;
			OnTrigger(selectParam, resp);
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
		_skillType = ESkillType.None;
		_attackerRelation = ETargetRelation.None;
		_attackerBuffTag = 0;
		_defenderRelation = ETargetRelation.None;
		_defenderBuffTag = 0;
		_selectDefender = false;
		_skillTag = 0;
	}
}
