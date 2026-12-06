using System.Collections.Generic;
using UnityEngine;

public class Skill10017 : ActiveSkillCtrl
{
	private int _repairPercent = 50;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_repairPercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		RepairCheck.GetRepairDataWithValue(data, _unit, _unit, DamageType.RecoverArmor, Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _repairPercent) * 0.01f), needTimelineEvent: false);
	}
}
