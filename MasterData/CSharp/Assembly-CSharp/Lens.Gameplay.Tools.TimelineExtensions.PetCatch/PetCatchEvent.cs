using System;
using Lens.Framework;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

public class PetCatchEvent : IClass
{
	public EPetCatchTimelineEventType petCatchTimelineEventType;

	public EPetCatchResultType petCatchResultType;

	public PetCatchTimelineEventArgs args;

	public double startTime;

	public Action<EPetCatchTimelineEventType, EPetCatchResultType, PetCatchTimelineEventArgs> timelineEvent;

	public int executeCount { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Execute()
	{
		if (executeCount <= 0)
		{
			executeCount++;
			timelineEvent?.Invoke(petCatchTimelineEventType, petCatchResultType, args);
		}
	}

	public void OnReset()
	{
		executeCount = 0;
		timelineEvent = null;
	}
}
