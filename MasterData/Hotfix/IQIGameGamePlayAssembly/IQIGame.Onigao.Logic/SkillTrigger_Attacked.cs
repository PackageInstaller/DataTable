using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_Attacked : SkillTrigger
{
	private EDamageType _damageType;

	private EDamageFrom _damageFrom;

	private ESkillType _skillType;

	private int _skillTag;

	private ETargetRelation _attackerRelation;

	private int _attackerBuffTag;

	private int _attackerBuffId;

	private EWorldDirection _attackerDirection;

	private ETargetRelation _defenderRelation;

	private int _defenderBuffTag;

	private int _defenderBuffId;

	private EWorldDirection _defenderDirection;

	private bool _selectDefender;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.Attacked;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_Attacked_ConfigData skillTrigger_Attacked_ConfigData)
		{
			_damageType = (EDamageType)skillTrigger_Attacked_ConfigData.damageType;
			_damageFrom = (EDamageFrom)skillTrigger_Attacked_ConfigData.damageFrom;
			_skillType = (ESkillType)skillTrigger_Attacked_ConfigData.skillType;
			_skillTag = skillTrigger_Attacked_ConfigData.skillTag;
			_attackerBuffTag = skillTrigger_Attacked_ConfigData.attackerBuffDesc;
			_attackerRelation = (ETargetRelation)skillTrigger_Attacked_ConfigData.attackerRelation;
			_attackerBuffId = skillTrigger_Attacked_ConfigData.attackerBuff;
			_attackerDirection = skillTrigger_Attacked_ConfigData.attackerDirection;
			_defenderBuffTag = skillTrigger_Attacked_ConfigData.defenderBuffDesc;
			_defenderRelation = (ETargetRelation)skillTrigger_Attacked_ConfigData.defenderRelation;
			_defenderBuffId = skillTrigger_Attacked_ConfigData.defenderBuff;
			_defenderDirection = skillTrigger_Attacked_ConfigData.defenderDirection;
			_selectDefender = skillTrigger_Attacked_ConfigData.selectDefender;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<DamageResponse, SkillEffectiveContext, Unit>(EBattleTriggerType.Battle_SkillDamage, OnSkillDamage);
		AddListener<DamageResponse, BuffHandler>(EBattleTriggerType.Battle_BuffDamage, OnBuffDamage);
	}

	private void OnSkillDamage(DamageResponse damage, SkillEffectiveContext context, Unit target)
	{
		if (_damageFrom != EDamageFrom.Buff)
		{
			Skill skill = context.skill;
			if (skill != base.skill && (_skillType == ESkillType.None || (skill.skillType & _skillType) != 0) && (_skillTag <= 0 || skill.config.SkillTag.Contains(_skillTag)))
			{
				OnEvent(damage);
			}
		}
	}

	private void OnBuffDamage(DamageResponse damage, BuffHandler buff)
	{
		OnEvent(damage);
	}

	private void OnEvent(DamageResponse rResp)
	{
		Unit unit = executor.battle.playCtrl.unitCtrl.GetUnit(rResp.defender);
		Unit unit2 = executor.battle.playCtrl.unitCtrl.GetUnit(rResp.attacker);
		if (unit == null || unit2 == null || (_damageType != EDamageType.None && (rResp.damageType & _damageType) == 0) || (_damageFrom != EDamageFrom.None && (rResp.damageFrom & _damageFrom) == 0))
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
		BuffComponent component = unit2.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		if ((_attackerBuffTag > 0 && !component.ContainsTag(_attackerBuffTag)) || (_attackerBuffId > 0 && !component.Contains(_attackerBuffId)) || (_attackerDirection != EWorldDirection.None && !unit2.GetComponent<WorldDirectionComponent>(ETComponentType.WorldDirectionComponent).CheckDirection(_attackerDirection, unit.pos)))
		{
			return;
		}
		if (_defenderRelation != ETargetRelation.None)
		{
			ETargetRelation eTargetRelation2 = BattleUtil.CheckRelation(executor, unit);
			if ((_defenderRelation & eTargetRelation2) == 0)
			{
				return;
			}
		}
		BuffComponent component2 = unit.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		if ((_defenderBuffTag <= 0 || component2.ContainsTag(_defenderBuffTag)) && (_defenderBuffId <= 0 || component2.Contains(_defenderBuffId)) && (_defenderDirection == EWorldDirection.None || unit.GetComponent<WorldDirectionComponent>(ETComponentType.WorldDirectionComponent).CheckDirection(_defenderDirection, unit2.pos)))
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
		_skillTag = 0;
	}
}
