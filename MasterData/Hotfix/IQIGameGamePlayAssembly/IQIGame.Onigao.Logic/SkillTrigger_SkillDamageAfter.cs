using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_SkillDamageAfter : SkillTrigger
{
	private ETargetRelation _attackerRelation;

	private ETargetRelation _defenderRelation;

	private ESkillType _skillType;

	private EDamageType _damageType;

	private EDamageFrom _damageFrom;

	private int _skillTag;

	private bool _selectDefender;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.SkillDamageAfter;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_SkillDamageAfter_ConfigData skillTrigger_SkillDamageAfter_ConfigData)
		{
			_attackerRelation = (ETargetRelation)skillTrigger_SkillDamageAfter_ConfigData.attackerRelation;
			_defenderRelation = (ETargetRelation)skillTrigger_SkillDamageAfter_ConfigData.defenderRelation;
			_skillType = (ESkillType)skillTrigger_SkillDamageAfter_ConfigData.skillType;
			_damageType = (EDamageType)skillTrigger_SkillDamageAfter_ConfigData.damageType;
			_damageFrom = (EDamageFrom)skillTrigger_SkillDamageAfter_ConfigData.damageFrom;
			_skillTag = skillTrigger_SkillDamageAfter_ConfigData.skillTag;
			_selectDefender = skillTrigger_SkillDamageAfter_ConfigData.selectDefender;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<DamageResponse, SkillEffectiveContext, Unit>(EBattleTriggerType.Battle_SkillDamage, OnEvent);
	}

	private void OnEvent(DamageResponse damageResponse, SkillEffectiveContext context, Unit target)
	{
		if (context.part.guid != triggerPart && (_damageFrom == EDamageFrom.None || (damageResponse.damageFrom & _damageFrom) != 0) && (_attackerRelation == ETargetRelation.None || context.correct.attacker == null || (BattleUtil.CheckRelation(executor, context.correct.attacker) & _attackerRelation) != 0) && (_defenderRelation == ETargetRelation.None || target == null || (BattleUtil.CheckRelation(executor, target) & _defenderRelation) != 0))
		{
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
	}

	public override void OnReset()
	{
		base.OnReset();
		_attackerRelation = ETargetRelation.None;
		_defenderRelation = ETargetRelation.None;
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
