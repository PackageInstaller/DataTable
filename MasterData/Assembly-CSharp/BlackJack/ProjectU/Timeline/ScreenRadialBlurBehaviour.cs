using System;
using BlackJack.ProjectU.Common;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Timeline;

[Serializable]
public class ScreenRadialBlurBehaviour : TimelineBehaviourEx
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
			ScreenRadialBlurClip screenRadialBlurClip = m_clip as ScreenRadialBlurClip;
			if (screenRadialBlurClip != null)
			{
				Singleton<EventManager>.Instance._0024tNb(EventID.Timeline_ScreenRadialBlur, _1: false, screenRadialBlurClip.m_blurCenter, screenRadialBlurClip.m_blurFactor);
			}
		}
	}

	public override void PrepareFrame(Playable _1, FrameData _1)
	{
		base.PrepareFrame(_1, _1);
		if (!m_isPlayed)
		{
			ScreenRadialBlurClip screenRadialBlurClip = m_clip as ScreenRadialBlurClip;
			if (screenRadialBlurClip != null)
			{
				Singleton<EventManager>.Instance._0024tNb(EventID.Timeline_ScreenRadialBlur, _1: true, screenRadialBlurClip.m_blurCenter, screenRadialBlurClip.m_blurFactor);
			}
			m_isPlayed = true;
		}
	}
}
