using System.Collections.Generic;

public class CheckTargetHadArmor : SkillPerformLogic
{
	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		if ((int)targets.get_Item(0).model.Armor == 0)
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}
}
