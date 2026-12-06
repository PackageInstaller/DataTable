using System.Collections.Generic;
using UnityEngine;

public class SkillAttackAverage : SkillPerformLogic
{
	private int _totalForcePercent = 100;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_totalForcePercent = int.Parse(performData.SkillParam[0]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		int forcePercent = Mathf.FloorToInt((float)_totalForcePercent * 1f / (float)targets.Count);
		DamageCheck.GetSkillFieldDamageData(data, _unit, targets, forcePercent, 0, PerformData.SkillId);
		return PerformData.NextPerform[0];
	}
}
