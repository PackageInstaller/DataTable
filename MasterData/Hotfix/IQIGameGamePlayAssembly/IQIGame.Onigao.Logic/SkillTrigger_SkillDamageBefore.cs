using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_SkillDamageBefore : SkillTrigger
{
	private ETargetRelation _attackerRelation;

	private EWorldDirection _attackerDirection;

	private ETargetRelation _defenderRelation;

	private EWorldDirection _defenderDirection;

	private ESkillType _skillType;

	private EDamageType _damageType;

	private EDamageFrom _damageFrom;

	private int _skillTag;

	private bool _selectDefender;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.SkillDamageBefore;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_SkillDamageBefore_ConfigData skillTrigger_SkillDamageBefore_ConfigData)
		{
			_attackerRelation = (ETargetRelation)skillTrigger_SkillDamageBefore_ConfigData.attackerRelation;
			_attackerDirection = skillTrigger_SkillDamageBefore_ConfigData.attackerDirection;
			_defenderRelation = (ETargetRelation)skillTrigger_SkillDamageBefore_ConfigData.defenderRelation;
			_defenderDirection = skillTrigger_SkillDamageBefore_ConfigData.defenderDirection;
			_skillType = (ESkillType)skillTrigger_SkillDamageBefore_ConfigData.skillType;
			_damageType = (EDamageType)skillTrigger_SkillDamageBefore_ConfigData.damageType;
			_damageFrom = (EDamageFrom)skillTrigger_SkillDamageBefore_ConfigData.damageFrom;
			_skillTag = skillTrigger_SkillDamageBefore_ConfigData.skillTag;
			_selectDefender = skillTrigger_SkillDamageBefore_ConfigData.selectDefender;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<SkillEffectiveContext, Unit, EDamageFrom>(EBattleTriggerType.Battle_SkillDamageBefore, OnEvent);
	}

	private void OnEvent(SkillEffectiveContext context, Unit target, EDamageFrom damageFrom)
	{
		if (context.part.guid == triggerPart || (_damageFrom != EDamageFrom.None && (damageFrom & _damageFrom) == 0))
		{
			return;
		}
		Unit attacker = context.correct.attacker;
		if (attacker != null)
		{
			if (_attackerRelation != ETargetRelation.None && (BattleUtil.CheckRelation(executor, attacker) & _attackerRelation) == 0)
			{
				return;
			}
			if (_attackerDirection != EWorldDirection.None)
			{
				WorldDirectionComponent component = attacker.GetComponent<WorldDirectionComponent>(ETComponentType.WorldDirectionComponent);
				if (target == null || !component.CheckDirection(_attackerDirection, target.pos))
				{
					return;
				}
			}
		}
		if (target != null)
		{
			if (_defenderRelation != ETargetRelation.None && (BattleUtil.CheckRelation(executor, target) & _defenderRelation) == 0)
			{
				return;
			}
			if (_defenderDirection != EWorldDirection.None)
			{
				WorldDirectionComponent component2 = target.GetComponent<WorldDirectionComponent>(ETComponentType.WorldDirectionComponent);
				if (attacker == null || !component2.CheckDirection(_defenderDirection, attacker.pos))
				{
					return;
				}
			}
		}
		Skill skill = context.skill;
		if ((_skillType == ESkillType.None || (skill.skillType & _skillType) != 0) && (_damageType == EDamageType.None || ((uint)(1 << skill.config.ElementType) & (uint)_damageType) != 0) && (_skillTag == 0 || skill.config.SkillTag.Contains(_skillTag)))
		{
			SelectParam selectParam = ClassPool.Get<SelectParam>();
			selectParam.unit = (_selectDefender ? target : context.skill.executor);
			selectParam.pos = selectParam.unit.pos;
			OnTrigger(selectParam, context.correct);
			ClassPool.Put(selectParam);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_attackerRelation = ETargetRelation.None;
		_attackerDirection = EWorldDirection.None;
		_defenderRelation = ETargetRelation.None;
		_defenderDirection = EWorldDirection.None;
		_skillType = ESkillType.None;
		_damageType = EDamageType.None;
		_damageFrom = EDamageFrom.None;
		_skillTag = 0;
		_selectDefender = false;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
