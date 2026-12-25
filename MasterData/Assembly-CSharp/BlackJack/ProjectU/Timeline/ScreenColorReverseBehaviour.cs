using System;
using BlackJack.ProjectU.Common;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Timeline;

[Serializable]
public class ScreenColorReverseBehaviour : TimelineBehaviourEx
{
	private bool m_isPlayed;

	public override void OnPlayableCreate(Playable p1)
	{
		base.OnPlayableCreate(p1);
		m_isPlayed = false;
	}

	public override void OnBehaviourPause(Playable p1, FrameData p2)
	{
		base.OnBehaviourPause(p1, p2);
		if (m_isPlayed)
		{
			ScreenColorReverseClip screenColorReverseClip = m_clip as ScreenColorReverseClip;
			if (screenColorReverseClip != null)
			{
				Singleton<EventManager>.Instance._0024cOb(EventID.Timeline_ScreenColorReverse, p2: false, screenColorReverseClip.m_isGray);
			}
		}
	}

	public override void PrepareFrame(Playable p1, FrameData p2)
	{
		base.PrepareFrame(p1, p2);
		if (!m_isPlayed)
		{
			ScreenColorReverseClip screenColorReverseClip = m_clip as ScreenColorReverseClip;
			if (screenColorReverseClip != null)
			{
				Singleton<EventManager>.Instance._0024cOb(EventID.Timeline_ScreenColorReverse, p2: true, screenColorReverseClip.m_isGray);
			}
			m_isPlayed = true;
		}
	}
}
