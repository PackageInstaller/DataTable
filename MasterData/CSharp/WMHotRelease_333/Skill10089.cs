using System.Collections.Generic;
using UnityEngine;

public class Skill10089 : ActiveSkillCtrl
{
	private int _recoverPercent = 100;

	private int _skillId = 10088;

	private int _changeCDValue = -1;

	private int _probability = 50;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_recoverPercent = int.Parse(skill.skBase.SkillParameter[0]);
		_skillId = int.Parse(skill.skBase.SkillParameter[1]);
		_changeCDValue = int.Parse(skill.skBase.SkillParameter[2]);
		_probability = int.Parse(skill.skBase.SkillParameter[3]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		_phaseList.Clear();
		int repairValue = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _recoverPercent) * 0.01f);
		RepairCheck.GetRepairDataWithValue(data, _unit, _unit, DamageType.RecoverArmor, repairValue, needTimelineEvent: true);
		ChangeActiveSkillCDData.RawChangeActiveSkillCD(data, _unit, _skillId, _changeCDValue);
		if (_probability < 100)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			if (!probabilityTriggerData.GetIsTriggerByProbability(_probability))
			{
				RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
				return;
			}
		}
		EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
		enterExtraActionParam.Attacker = _unit;
		data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}
}
