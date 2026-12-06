public class GridEffectTriggerParam : IParam
{
	public BaseUnitCtrl unit;

	public bool beforePerform;

	public PerformData PerformData;

	public override void Clear()
	{
		unit = null;
		beforePerform = false;
		PerformData = null;
	}
}
