using System;
using BlackJack.ProjectU.Common;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Timeline;

[Serializable]
public class ScreenColorReverseBehaviour : TimelineBehaviourEx
{
	private bool m_isPlayed;

	public override void OnPlayableCreate(Playable _1)
	{
		base.OnPlayableCreate(_1);
		m_isPlayed = false;
	}

	public override void OnBehaviourPause(Playable _1, FrameData _1)
	{
		base.OnBehaviourPause(_1, _1);
		if (m_isPlayed)
		{
			ScreenColorReverseClip screenColorReverseClip = m_clip as ScreenColorReverseClip;
			if (screenColorReverseClip != null)
			{
				Singleton<EventManager>.Instance._0024SNb(EventID.Timeline_ScreenColorReverse, _1: false, screenColorReverseClip.m_isGray);
			}
		}
	}

	public override void PrepareFrame(Playable _1, FrameData _1)
	{
		base.PrepareFrame(_1, _1);
		if (!m_isPlayed)
		{
			ScreenColorReverseClip screenColorReverseClip = m_clip as ScreenColorReverseClip;
			if (screenColorReverseClip != null)
			{
				Singleton<EventManager>.Instance._0024SNb(EventID.Timeline_ScreenColorReverse, _1: true, screenColorReverseClip.m_isGray);
			}
			m_isPlayed = true;
		}
	}
}
