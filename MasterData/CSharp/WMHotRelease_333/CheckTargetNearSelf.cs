using System.Collections.Generic;

public class CheckTargetNearSelf : SkillPerformLogic
{
	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		if (_unit.model.pos.ManhattanDistanceTo(baseUnitCtrl.model.pos) == 1)
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}
}
