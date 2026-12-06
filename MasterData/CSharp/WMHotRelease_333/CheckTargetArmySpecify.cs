using System.Collections.Generic;

public class CheckTargetArmySpecify : SkillPerformLogic
{
	private List<ArmySpecify> _type = new List<ArmySpecify>();

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		for (int i = 0; i < performData.StaticParam.Length; i++)
		{
			ArmySpecify item = (ArmySpecify)int.Parse(performData.StaticParam[i]);
			_type.Add(item);
		}
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		if (_type.Contains(baseUnitCtrl.model.ArmySpecify))
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}
}
