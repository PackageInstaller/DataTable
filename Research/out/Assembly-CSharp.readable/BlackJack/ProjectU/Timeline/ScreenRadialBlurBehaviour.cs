using System;
using BlackJack.ProjectU.Common;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Timeline;

[Serializable]
public class ScreenRadialBlurBehaviour : TimelineBehaviourEx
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
			ScreenRadialBlurClip screenRadialBlurClip = m_clip as ScreenRadialBlurClip;
			if (screenRadialBlurClip != null)
			{
				Singleton<EventManager>.Instance._0024COb(EventID.Timeline_ScreenRadialBlur, p2: false, screenRadialBlurClip.m_blurCenter, screenRadialBlurClip.m_blurFactor);
			}
		}
	}

	public override void PrepareFrame(Playable p1, FrameData p2)
	{
		base.PrepareFrame(p1, p2);
		if (!m_isPlayed)
		{
			ScreenRadialBlurClip screenRadialBlurClip = m_clip as ScreenRadialBlurClip;
			if (screenRadialBlurClip != null)
			{
				Singleton<EventManager>.Instance._0024COb(EventID.Timeline_ScreenRadialBlur, p2: true, screenRadialBlurClip.m_blurCenter, screenRadialBlurClip.m_blurFactor);
			}
			m_isPlayed = true;
		}
	}
}
