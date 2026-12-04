using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class TimelineEventAttribute : Attribute
{
	public ELogicTimelineEventType TimelineEventType;

	public Type trackType;

	public int InitialCount { get; }

	public TimelineEventAttribute(ELogicTimelineEventType timelineEventType, Type trackType, int initialCount = 10)
	{
		TimelineEventType = timelineEventType;
		this.trackType = trackType;
		InitialCount = initialCount;
	}
}
