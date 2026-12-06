public class AirTargetFilter : ITargetFilter
{
	public bool IsValid(BaseUnitCtrl target)
	{
		return target.model.ArmyTypes.Contains(ArmyType.Air);
	}
}
