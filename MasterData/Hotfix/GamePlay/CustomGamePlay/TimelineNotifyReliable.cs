using CSnap.Core;

namespace CustomGamePlay;

public class TimelineNotifyReliable : BaseReliableMsg
{
	public int TimelineId;

	public override void OnReset()
	{
		TimelineId = 0;
	}
}
