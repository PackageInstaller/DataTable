using System.Collections.Generic;

public class CheckTargetOnQuicksandGrid : SkillPerformLogic
{
	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		if (baseUnitCtrl.model.IsOnQuicksandGrid())
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}
}
