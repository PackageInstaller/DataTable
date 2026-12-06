public class UnitGetOrLossBuffParam : IParam
{
	public BaseUnitCtrl unit;

	public int buffId;

	public PerformData PerformData;

	public override void Clear()
	{
		unit = null;
		buffId = 0;
		PerformData = null;
	}
}
