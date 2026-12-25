using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Battle;

public class TimeLineProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		if (m_actionProcess is ActionProcessTimeLine { m_timeLineId: var timeLineId, m_actor: var actor } actionProcessTimeLine)
		{
			DirectorWrapMode directorWrapMode = (actionProcessTimeLine.m_isLoopMode ? DirectorWrapMode.Loop : DirectorWrapMode.Hold);
			if (actionProcessTimeLine.m_timeLineId == 0)
			{
				MonoSingleton<TimelineManager>.Instance.StopTimeline();
			}
			else if (actionProcessTimeLine.m_actor != 0)
			{
				MonoSingleton<TimelineManager>.Instance.PlayTimeline(timeLineId, actor, directorWrapMode);
			}
			else
			{
				Vector3 p = new Vector3(actionProcessTimeLine.m_positionX, actionProcessTimeLine.m_positionY, actionProcessTimeLine.m_positionZ);
				MonoSingleton<TimelineManager>.Instance.PlayTimeline(timeLineId, p, Vector3.zero, directorWrapMode);
			}
		}
		End();
	}
}
