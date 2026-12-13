using System;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine.Playables;

[Serializable]
public class GameObjectHideBehaviour : TimelineBehaviourEx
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
			GameObjectHideClip gameObjectHideClip = m_clip as GameObjectHideClip;
			if (gameObjectHideClip != null)
			{
				Singleton<EventManager>.Instance._0024SNb(EventID.Timeline_GameObjectHide, gameObjectHideClip.m_type, _1: false);
			}
		}
	}

	public override void PrepareFrame(Playable _1, FrameData _1)
	{
		base.PrepareFrame(_1, _1);
		if (!m_isPlayed)
		{
			GameObjectHideClip gameObjectHideClip = m_clip as GameObjectHideClip;
			if (gameObjectHideClip != null)
			{
				Singleton<EventManager>.Instance._0024SNb(EventID.Timeline_GameObjectHide, gameObjectHideClip.m_type, _1: true);
			}
			m_isPlayed = true;
		}
	}
}
