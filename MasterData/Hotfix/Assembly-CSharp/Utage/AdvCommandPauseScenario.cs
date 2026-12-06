namespace Utage;

internal class AdvCommandPauseScenario : AdvCommand
{
	public AdvCommandPauseScenario(StringGridRow row)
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
		engine.ScenarioPlayer.Pause();
	}

	public override bool Wait(AdvEngine engine)
	{
		return engine.ScenarioPlayer.IsPausing;
	}

	public override bool IsTypePage()
	{
		return true;
	}

	public override bool IsTypePageEnd()
	{
		return true;
	}
}
