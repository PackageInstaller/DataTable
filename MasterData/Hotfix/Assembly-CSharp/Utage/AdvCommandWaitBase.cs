namespace Utage;

public abstract class AdvCommandWaitBase : AdvCommand
{
	public AdvCommandWaitType WaitType { get; protected set; }

	protected AdvCommandWaitBase(StringGridRow row)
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
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: ldarg 2 (out-of-bounds)*/;
			return;
		}
		if (/*Error near IL_001f: Stack underflow*/ != /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override bool Wait(AdvEngine engine)
	{
		switch (WaitType)
		{
		case AdvCommandWaitType.Default:
			return CurrentTread.WaitManager.IsWaitingDefault;
		case AdvCommandWaitType.Skippable:
			if (!CurrentTread.WaitManager.IsWaitingDefault)
			{
				return false;
			}
			if (engine.Page.CheckSkip() || engine.UiManager.IsInputTrig)
			{
				CurrentTread.WaitManager.SkipEffectCommand(engine);
			}
			return true;
		case AdvCommandWaitType.SkippableOnWaitThread:
			if (!CurrentTread.WaitManager.IsWaitingOnThread)
			{
				return false;
			}
			if (CurrentTread.ParenetThread.IsWaitingSubTread(CurrentTread.ThreadName) && (engine.Page.CheckSkip() || engine.UiManager.IsInputTrig))
			{
				CurrentTread.WaitManager.SkipEffectCommandOnWaitThread(engine);
			}
			return true;
		default:
			return false;
		}
	}

	protected abstract void OnStart(AdvEngine engine, AdvScenarioThread thread);

	internal virtual void OnComplete(AdvScenarioThread thread)
	{
		thread.WaitManager.CompleteCommand(this);
	}

	internal virtual void OnComplete(AdvWaitManager waitManager)
	{
		waitManager.CompleteCommand(this);
	}
}
