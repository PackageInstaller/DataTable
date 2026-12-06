using System.Collections.Generic;

public class SkillAttackFieldDamageChange : SkillPerformLogic
{
	private int _forcePercent = 100;

	private int _addDamagePercent = 25;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
		_addDamagePercent = int.Parse(performData.SkillParam[1]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		DamageCheck.GetSkillFieldDamageData(data, _unit, targets, _forcePercent, _addDamagePercent, PerformData.SkillId);
		return PerformData.NextPerform[0];
	}
}
