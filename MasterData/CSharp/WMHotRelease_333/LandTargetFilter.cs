public class LandTargetFilter : ITargetFilter
{
	public bool IsValid(BaseUnitCtrl target)
	{
		return target.model.ArmyTypes.Contains(ArmyType.Land);
	}
}
