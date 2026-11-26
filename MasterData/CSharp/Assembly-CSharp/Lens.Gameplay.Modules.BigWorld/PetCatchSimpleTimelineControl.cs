using System;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchSimpleTimelineControl : TimelineControl, ITimeline, IPetCatchTimeline
{
	private bool m_IsPlaying;

	private float m_CurTime;

	public Action onTimelineOver;

	public void Play()
	{
		playableDirector.extrapolationMode = DirectorWrapMode.Hold;
		playableDirector.timeUpdateMode = DirectorUpdateMode.GameTime;
		playableDirector?.Play();
		m_IsPlaying = true;
		m_CurTime = 0f;
	}

	public bool IsPlaying()
	{
		return m_IsPlaying;
	}

	public void UpdateTimeline(float deltaTime)
	{
		if (m_IsPlaying)
		{
			m_CurTime += deltaTime;
			if ((double)m_CurTime >= playableDirector.duration)
			{
				Stop();
			}
		}
	}

	public void Stop()
	{
		playableDirector?.Stop();
		m_IsPlaying = false;
		onTimelineOver?.Invoke();
		onTimelineOver = null;
		m_CurTime = 0f;
	}
}
