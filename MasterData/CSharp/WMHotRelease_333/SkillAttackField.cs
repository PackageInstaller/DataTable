using System.Collections.Generic;

public class SkillAttackField : SkillPerformLogic
{
	private int _forcePercent = 100;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		DamageCheck.GetSkillFieldDamageData(data, _unit, targets, _forcePercent, 0, PerformData.SkillId);
		return PerformData.NextPerform[0];
	}
}
