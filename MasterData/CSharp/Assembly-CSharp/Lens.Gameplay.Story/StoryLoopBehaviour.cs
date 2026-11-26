using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryLoopBehaviour : PlayableBehaviour
{
	public double startTime;

	private PlayableDirector m_director;

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (!Application.isPlaying)
		{
			return;
		}
		if (m_director == null)
		{
			m_director = playable.GetGraph().GetResolver() as PlayableDirector;
		}
		if (!(m_director != null) || !m_director.enabled || AzurWorld.StoryMgr.Section?.CurrentFragment?.GetDirector != m_director)
		{
			return;
		}
		double duration = playable.GetDuration();
		double time = playable.GetTime();
		if (playable.GetPreviousTime() < time && Mathf.Approximately((float)time, (float)duration))
		{
			m_director.time = startTime;
			if (m_director.state == PlayState.Paused)
			{
				m_director.Play();
			}
		}
	}
}
