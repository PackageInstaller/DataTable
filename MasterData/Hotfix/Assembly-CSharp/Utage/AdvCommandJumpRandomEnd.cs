namespace Utage;

internal class AdvCommandJumpRandomEnd : AdvCommand
{
	public AdvCommandJumpRandomEnd(StringGridRow row, AdvSettingDataManager dataManager)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (23 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public override void DoCommand(AdvEngine engine)
	{
		if (CurrentTread.JumpManager.GetRandomJumpCommand() is AdvCommandJumpRandom advCommandJumpRandom)
		{
			advCommandJumpRandom.DoRandomEnd(engine, CurrentTread);
		}
	}
}
