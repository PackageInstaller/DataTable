public class NoTargetsFilter : ITargetFilter
{
	public bool IsValid(BaseUnitCtrl target)
	{
		return false;
	}
}
