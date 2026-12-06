public class SeaTargetFilter : ITargetFilter
{
	public bool IsValid(BaseUnitCtrl target)
	{
		return target.model.ArmyTypes.Contains(ArmyType.Sea);
	}
}
