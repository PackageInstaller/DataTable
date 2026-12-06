public class ReplaceAttackedParam : IParam
{
	public BaseUnitCtrl OriginTarget;

	public BaseUnitCtrl ReplaceTarget;

	public PerformData PerformData;

	public override void Clear()
	{
		OriginTarget = null;
		ReplaceTarget = null;
		PerformData = null;
	}
}
