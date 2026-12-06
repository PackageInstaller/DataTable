using System.Collections.Generic;
using UnityEngine;

public class SkillRepairArmorPercent : SkillPerformLogic
{
	private int _recoverPercent = 100;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_recoverPercent = int.Parse(performData.SkillParam[0]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		int repairValue = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _recoverPercent) * 0.01f);
		RepairCheck.GetRepairDataWithValue(data, _unit, _unit, DamageType.RecoverArmor, repairValue, needTimelineEvent: true);
		return PerformData.NextPerform[0];
	}
}
