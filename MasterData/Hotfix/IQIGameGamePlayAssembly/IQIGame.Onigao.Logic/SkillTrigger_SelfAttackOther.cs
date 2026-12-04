using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_SelfAttackOther : SkillTrigger
{
	private bool triggerBySelfSkill;

	private EDamageType damageType;

	private EDamageFrom damagefrom;

	private int desType;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.SelfAttackOther;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_SelfAttackOther_ConfigData skillTrigger_SelfAttackOther_ConfigData)
		{
			damageType = (EDamageType)skillTrigger_SelfAttackOther_ConfigData.damageType;
			desType = skillTrigger_SelfAttackOther_ConfigData.desType;
			damagefrom = (EDamageFrom)skillTrigger_SelfAttackOther_ConfigData.damageFrom;
			triggerBySelfSkill = skillTrigger_SelfAttackOther_ConfigData.triggerBySelf;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<DamageResponse, SkillEffectiveContext, Unit>(EBattleTriggerType.Battle_SkillDamage, OnEvent);
	}

	private void OnEvent(DamageResponse rResp, SkillEffectiveContext context, Unit target)
	{
		Skill skill = context.skill;
		if (rResp.attacker == base.skill.executor.guid && (triggerBySelfSkill || base.skill != skill) && (damageType == EDamageType.None || (rResp.damageType & damageType) != 0) && (damagefrom == EDamageFrom.None || (rResp.damageFrom & damagefrom) != 0))
		{
			Unit unit = base.skill.executor.battle.playCtrl.unitCtrl.GetUnit(rResp.defender);
			if (desType <= 0 || unit.GetComponent<BuffComponent>(ETComponentType.BuffComponent).ContainsTag(desType))
			{
				SelectParam selectParam = ClassPool.Get<SelectParam>();
				selectParam.unit = unit;
				selectParam.pos = selectParam.unit.pos;
				OnTrigger(selectParam, rResp);
				ClassPool.Put(selectParam);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		triggerBySelfSkill = false;
		damageType = EDamageType.None;
		damagefrom = EDamageFrom.None;
		desType = 0;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
