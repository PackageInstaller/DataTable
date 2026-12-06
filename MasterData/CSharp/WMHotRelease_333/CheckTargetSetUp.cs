using System.Collections.Generic;

public class CheckTargetSetUp : SkillPerformLogic
{
	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		if (!(baseUnitCtrl.UnitAI is ISPGMode iSPGMode) || iSPGMode.GetSPGMode() == SelfPropelledArtilleryMode.Move)
		{
			return PerformData.NextPerform[0];
		}
		return PerformData.NextPerform[1];
	}
}
