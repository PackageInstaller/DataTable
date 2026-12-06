using System.Collections.Generic;

public class CheckTargetArmySoldier : SkillPerformLogic
{
	private List<ArmySoldier> _type = new List<ArmySoldier>();

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		for (int i = 0; i < performData.StaticParam.Length; i++)
		{
			ArmySoldier item = (ArmySoldier)int.Parse(performData.StaticParam[i]);
			_type.Add(item);
		}
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		if (_type.Contains(baseUnitCtrl.model.ArmySoldier))
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}
}
