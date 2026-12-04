using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_SelfAttacked : SkillTrigger
{
	private bool triggerBySelf;

	private EDamageType damageType;

	private EDamageFrom damagefrom;

	private int desType;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.SelfAttacked;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_SelfAttacked_ConfigData skillTrigger_SelfAttacked_ConfigData)
		{
			damageType = (EDamageType)skillTrigger_SelfAttacked_ConfigData.damageType;
			desType = skillTrigger_SelfAttacked_ConfigData.desType;
			damagefrom = (EDamageFrom)skillTrigger_SelfAttacked_ConfigData.damageFrom;
			triggerBySelf = skillTrigger_SelfAttacked_ConfigData.triggerBySelf;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<DamageResponse, SkillEffectiveContext, Unit>(EBattleTriggerType.Battle_SkillDamage, OnEvent);
	}

	private void OnEvent(DamageResponse rResp, SkillEffectiveContext context, Unit target)
	{
		if (rResp == null || base.skill?.executor == null)
		{
			return;
		}
		Skill skill = context.skill;
		if (rResp.defender == base.skill.executor.guid && (triggerBySelf || base.skill != skill) && (damageType == EDamageType.None || (rResp.damageType & damageType) != 0) && (damagefrom == EDamageFrom.None || (rResp.damageFrom & damagefrom) != 0))
		{
			Unit unit = base.skill.executor.battle.playCtrl.unitCtrl.GetUnit(rResp.attacker);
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
		triggerBySelf = false;
		damageType = EDamageType.None;
		damagefrom = EDamageFrom.None;
		desType = 0;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
