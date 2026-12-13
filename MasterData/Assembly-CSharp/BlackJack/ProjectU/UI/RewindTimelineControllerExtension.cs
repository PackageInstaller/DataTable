using UnityEngine.Timeline;

namespace BlackJack.ProjectU.UI;

public static class RewindTimelineControllerExtension
{
	public static double LogicEndTime(this TimelineClip _1)
	{
		if (_1 == null)
		{
			return 0.0;
		}
		return _1.start + _1.duration - 0.009999999776482582;
	}
}
