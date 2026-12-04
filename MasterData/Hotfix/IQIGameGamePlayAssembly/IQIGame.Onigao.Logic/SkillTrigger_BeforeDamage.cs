using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_BeforeDamage : SkillTrigger
{
	private EDamageType _damageType;

	private EDamageFrom _damageFrom;

	private ESkillType _skillType;

	private int _skillTag;

	private ETargetRelation _attackerRelation;

	private int _attackerBuffTag;

	private ETargetRelation _defenderRelation;

	private int _defenderBuffTag;

	private bool _selectDefender;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.BeforeDamage;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_BeforeDamage_ConfigData skillTrigger_BeforeDamage_ConfigData)
		{
			_damageType = skillTrigger_BeforeDamage_ConfigData.damageType;
			_damageFrom = skillTrigger_BeforeDamage_ConfigData.damageFrom;
			_skillType = skillTrigger_BeforeDamage_ConfigData.skillType;
			_skillTag = skillTrigger_BeforeDamage_ConfigData.skillTag;
			_attackerBuffTag = skillTrigger_BeforeDamage_ConfigData.attackerBuffDesc;
			_attackerRelation = (ETargetRelation)skillTrigger_BeforeDamage_ConfigData.attackerRelation;
			_defenderBuffTag = skillTrigger_BeforeDamage_ConfigData.defenderBuffDesc;
			_defenderRelation = (ETargetRelation)skillTrigger_BeforeDamage_ConfigData.defenderRelation;
			_selectDefender = skillTrigger_BeforeDamage_ConfigData.selectDefender;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<DamageResponse>(EBattleTriggerType.Battle_BeforeDamage, OnEvent);
	}

	private void OnEvent(DamageResponse rResp)
	{
		Unit unit = executor.battle.playCtrl.unitCtrl.GetUnit(rResp.defender);
		Unit unit2 = executor.battle.playCtrl.unitCtrl.GetUnit(rResp.attacker);
		if (unit == null || unit2 == null || (_damageType != EDamageType.None && (rResp.damageType & _damageType) == 0) || (_damageFrom != EDamageFrom.None && (rResp.damageFrom & _damageFrom) == 0) || (rResp.isSkill && unit2.GetComponent<SkillComponent>(ETComponentType.SkillComponent).TryGetSkill(rResp.configID, out var skill) && ((_skillType != ESkillType.None && (skill.skillType & _skillType) == 0) || (_skillTag > 0 && !skill.config.SkillTag.Contains(_skillTag)))))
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
			OnTrigger(selectParam, rResp);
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
		_damageType = EDamageType.None;
		_damageFrom = EDamageFrom.None;
		_skillType = ESkillType.None;
		_attackerRelation = ETargetRelation.None;
		_attackerBuffTag = 0;
		_defenderRelation = ETargetRelation.None;
		_defenderBuffTag = 0;
		_selectDefender = false;
	}
}
