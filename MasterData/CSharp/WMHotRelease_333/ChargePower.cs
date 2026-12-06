using System.Collections.Generic;

public class ChargePower : SkillPerformLogic
{
	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		ChargePowerData.RawChargePower(data, _unit, PerformData.SkillId, int.Parse(PerformData.SkillParam[0]));
		return PerformData.NextPerform[0];
	}
}
