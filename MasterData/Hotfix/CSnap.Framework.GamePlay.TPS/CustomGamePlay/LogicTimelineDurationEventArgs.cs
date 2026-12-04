namespace CustomGamePlay;

public class LogicTimelineDurationEventArgs : LogicTimelineEventInitArgs
{
	public int StartFrame;

	public int EndFrame;

	public int Duration
	{
		get
		{
			if (EndFrame - StartFrame <= 0)
			{
				return 0;
			}
			return EndFrame - StartFrame;
		}
	}

	public override void OnReset()
	{
	}
}
