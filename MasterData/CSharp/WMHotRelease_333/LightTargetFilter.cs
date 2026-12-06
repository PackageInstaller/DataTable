public class LightTargetFilter : ITargetFilter
{
	public bool IsValid(BaseUnitCtrl target)
	{
		return target.model.ArmySpecify == ArmySpecify.Light;
	}
}
