namespace Utage;

internal class AdvCommandWaitInput : AdvCommand
{
	protected float time;

	protected float time2;

	protected float waitEndTime;

	public AdvCommandWaitInput(StringGridRow row)
		: base(row)
	{
		time = ParseCellOptional(AdvColumnName.Arg6, -1f);
		time2 = ParseCellOptional(AdvColumnName.Arg7, 0f);
		time += time2;
	}

	public override void DoCommand(AdvEngine engine)
	{
		if (CurrentTread.IsMainThread)
		{
			engine.Page.IsWaitingInputCommand = true;
		}
		if (engine.Config.IsAutoBrPage)
		{
			time = 0.1f;
		}
		waitEndTime = engine.Time.Time + (engine.Page.CheckSkip() ? (time / engine.Config.SkipSpped) : time);
	}

	public override bool Wait(AdvEngine engine)
	{
		if (IsWaitng(engine))
		{
			return true;
		}
		if (engine.Config.VoiceStopType == VoiceStopType.OnClick)
		{
			engine.SoundManager.StopVoiceIgnoreLoop();
		}
		engine.UiManager.ClearPointerDown();
		if (CurrentTread.IsMainThread)
		{
			engine.Page.IsWaitingInputCommand = false;
		}
		return false;
	}

	protected virtual bool IsWaitng(AdvEngine engine)
	{
		if (engine.Page.CheckSkip())
		{
			return false;
		}
		if (engine.UiManager.IsInputTrig)
		{
			return false;
		}
		if (time > 0f)
		{
			return engine.Time.Time < waitEndTime;
		}
		if (engine.Page.IsLastPage)
		{
			return false;
		}
		return true;
	}
}
