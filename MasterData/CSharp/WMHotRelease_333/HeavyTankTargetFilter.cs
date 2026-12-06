public class HeavyTankTargetFilter : ITargetFilter
{
	public bool IsValid(BaseUnitCtrl target)
	{
		return target.model.ArmySpecify == ArmySpecify.Heavy && target.model.ArmySoldier == ArmySoldier.LandTanks;
	}
}
