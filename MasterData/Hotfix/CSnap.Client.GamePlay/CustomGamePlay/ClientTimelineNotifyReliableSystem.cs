using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientTimelineNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<TimelineNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(TimelineNotifyReliable msg)
	{
		GetWorld().GetService<TimeLineService>("TimeLineService").CreateTimeLine(GetWorld(), msg.TimelineId);
		return true;
	}
}
