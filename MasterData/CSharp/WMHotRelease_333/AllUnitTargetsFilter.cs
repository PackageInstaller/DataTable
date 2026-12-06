public class AllUnitTargetsFilter : ITargetFilter
{
	public bool IsValid(BaseUnitCtrl target)
	{
		return !target.model.isBlock;
	}
}
