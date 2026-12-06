using System.Collections.Generic;

public class SkillRepairField : SkillPerformLogic
{
	private int _forcePercent = 100;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		for (int i = 0; i < targets.Count; i++)
		{
			if (RepairCheck.CanBeRepairByBuff(targets.get_Item(i).model))
			{
				list.Add(targets.get_Item(i));
			}
		}
		RepairCheck.GetRepairFieldData(data, _unit, list, DamageType.NormalRecover, _forcePercent, RepairCalc.MaxHp);
		return PerformData.NextPerform[0];
	}
}
