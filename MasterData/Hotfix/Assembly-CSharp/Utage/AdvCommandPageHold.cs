namespace Utage;

internal class AdvCommandPageHold : AdvCommand
{
	public float HoldTime { get; private set; }

	public AdvCommandPageHold(StringGridRow row)
		: base(row)
	{
		HoldTime = ParseCellOptional(AdvColumnName.Arg1, 0f);
	}

	public override void DoCommand(AdvEngine engine)
	{
	}
}
