using CSnap.Core;

namespace CustomGamePlay;

public class TimeLineCallBackMsg : BaseReliableMsg
{
	public uint PlayerEntityId;

	public int TimeLineId;

	public override void OnReset()
	{
		PlayerEntityId = 0u;
		TimeLineId = -1;
	}
}
