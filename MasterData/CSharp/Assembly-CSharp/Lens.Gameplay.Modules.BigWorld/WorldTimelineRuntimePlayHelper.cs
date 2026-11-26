using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldTimelineRuntimePlayHelper : MonoBehaviour
{
	private WorldTimelineBehavior m_TimelineBehavior;

	public void Init(WorldTimelineBehavior timelineBehavior)
	{
		m_TimelineBehavior = timelineBehavior;
	}

	public void PlayTimeline()
	{
		if (!(m_TimelineBehavior == null))
		{
			WorldTimelineHandler timelineHandler = m_TimelineBehavior.GetTimelineHandler(gameObject.name);
			if (timelineHandler != null)
			{
				timelineHandler?.SetTimeBySecond(0f);
				timelineHandler?.SetSpeed(1f);
				timelineHandler?.SetTimeEndBySecond(float.MaxValue);
				timelineHandler?.Play();
			}
		}
	}
}
