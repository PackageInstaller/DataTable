using UnityEngine.Timeline;

namespace BlackJack.ProjectU.UI;

public static class RewindTimelineControllerExtension
{
	public static double LogicEndTime(this TimelineClip p1)
	{
		if (p1 == null)
		{
			return 0.0;
		}
		return p1.start + p1.duration - 0.009999999776482582;
	}
}
