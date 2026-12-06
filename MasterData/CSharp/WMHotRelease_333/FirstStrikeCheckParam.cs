public class FirstStrikeCheckParam : IParam
{
	public BaseUnitCtrl Attacker;

	public BaseUnitCtrl Target;

	public RawPerformCommand CommandData;

	public PerformData PerformData;

	public override void Clear()
	{
		Attacker = null;
		Target = null;
		CommandData = null;
		PerformData = null;
	}
}
