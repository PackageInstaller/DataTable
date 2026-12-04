using CSnap.Core;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.EmptyEvent, typeof(LogicTimelineEmptyTrack), 10)]
public class TimelineEmptyEvent : LogicTimelineDurationEventBase
{
	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		return CommonObjectPool.Instance().GetOneObject<TimelineEmptyEvent>();
	}
}
