using System.Collections.Generic;

public class SkillRepairArmor : SkillPerformLogic
{
	private int _forcePercent = 100;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		RepairCheck.GetRepairData(data, _unit, targets.get_Item(0), DamageType.RecoverArmor, _forcePercent, RepairCalc.Force);
		return PerformData.NextPerform[0];
	}
}
