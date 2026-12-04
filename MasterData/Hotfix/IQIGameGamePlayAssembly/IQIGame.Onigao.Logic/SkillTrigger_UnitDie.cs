using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_UnitDie : SkillTrigger
{
	private ETargetRelation relation;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.UnitDie;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_UnitDie_ConfigData skillTrigger_UnitDie_ConfigData)
		{
			relation = (ETargetRelation)skillTrigger_UnitDie_ConfigData.relation;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<Unit, Unit, DamageResponse>(EBattleTriggerType.Battle_UnitDie, OnEvent);
	}

	private void OnEvent(Unit dieUnit, Unit attacker, DamageResponse damageResp)
	{
		if (relation == ETargetRelation.None || (relation & BattleUtil.CheckRelation(executor, dieUnit)) != 0)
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
		relation = ETargetRelation.None;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
