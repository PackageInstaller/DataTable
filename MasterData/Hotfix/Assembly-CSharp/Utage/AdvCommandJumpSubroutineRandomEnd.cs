namespace Utage;

internal class AdvCommandJumpSubroutineRandomEnd : AdvCommand
{
	public AdvCommandJumpSubroutineRandomEnd(StringGridRow row, AdvSettingDataManager dataManager)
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

	public override bool IsTypePage()
	{
		return true;
	}

	public override bool IsTypePageEnd()
	{
		return true;
	}

	public override void DoCommand(AdvEngine engine)
	{
		if (CurrentTread.JumpManager.GetRandomJumpCommand() is AdvCommandJumpSubroutineRandom advCommandJumpSubroutineRandom)
		{
			advCommandJumpSubroutineRandom.DoRandomEnd(CurrentTread, engine);
		}
	}
}
