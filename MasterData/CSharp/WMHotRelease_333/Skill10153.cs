using System.Collections.Generic;
using UnityEngine;

public class Skill10153 : ActiveSkillCtrl
{
	private int _recoverPercent = 30;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_recoverPercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		base.GetSkillPerform(data, targets, dynamicParam);
		int repairValue = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * _recoverPercent) * 0.01f);
		RepairCheck.GetRepairDataWithValue(data, _unit, _unit, DamageType.RecoverHp, repairValue, needTimelineEvent: false);
	}
}
