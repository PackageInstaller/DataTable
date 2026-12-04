using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_Kill : SkillTrigger
{
	private int _skillId;

	private ESkillType _skillType;

	private EDamageType _damageType;

	private ETargetRelation _attackerRelation;

	private ETargetRelation _defenderRelation;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.Kill;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_Kill_ConfigData skillTrigger_Kill_ConfigData)
		{
			_skillId = skillTrigger_Kill_ConfigData.skillId;
			_skillType = skillTrigger_Kill_ConfigData.skillType;
			_damageType = skillTrigger_Kill_ConfigData.damageType;
			_attackerRelation = skillTrigger_Kill_ConfigData.attackerRelation;
			_defenderRelation = skillTrigger_Kill_ConfigData.defenderRelation;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<Unit, Unit, DamageResponse>(EBattleTriggerType.Battle_UnitDie, OnEvent);
	}

	private void OnEvent(Unit dieUnit, Unit attacker, DamageResponse damageResp)
	{
		if (attacker != null && ((_skillId <= 0 && _skillType == ESkillType.None) || (damageResp.isSkill && (_skillId <= 0 || damageResp.configID == _skillId) && base.skill.executor.GetComponent<SkillComponent>(ETComponentType.SkillComponent).TryGetSkill(damageResp.configID, out var skill) && (_skillType & skill.skillType) != 0)) && (_damageType == EDamageType.None || (_damageType & damageResp.damageType) != 0) && (_attackerRelation == ETargetRelation.None || (BattleUtil.CheckRelation(executor, attacker) & _attackerRelation) != 0) && (_defenderRelation == ETargetRelation.None || (BattleUtil.CheckRelation(executor, dieUnit) & _defenderRelation) != 0))
		{
			SelectParam selectParam = ClassPool.Get<SelectParam>();
			selectParam.unit = attacker;
			selectParam.pos = selectParam.unit.pos;
			OnTrigger(selectParam);
			ClassPool.Put(selectParam);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_skillId = 0;
		_skillType = ESkillType.None;
		_damageType = EDamageType.None;
		_attackerRelation = ETargetRelation.None;
		_defenderRelation = ETargetRelation.None;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
