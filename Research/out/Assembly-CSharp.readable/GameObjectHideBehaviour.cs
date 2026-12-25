using System;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine.Playables;

[Serializable]
public class GameObjectHideBehaviour : TimelineBehaviourEx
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
			GameObjectHideClip gameObjectHideClip = m_clip as GameObjectHideClip;
			if (gameObjectHideClip != null)
			{
				Singleton<EventManager>.Instance._0024cOb(EventID.Timeline_GameObjectHide, gameObjectHideClip.m_type, p3: false);
			}
		}
	}

	public override void PrepareFrame(Playable p1, FrameData p2)
	{
		base.PrepareFrame(p1, p2);
		if (!m_isPlayed)
		{
			GameObjectHideClip gameObjectHideClip = m_clip as GameObjectHideClip;
			if (gameObjectHideClip != null)
			{
				Singleton<EventManager>.Instance._0024cOb(EventID.Timeline_GameObjectHide, gameObjectHideClip.m_type, p3: true);
			}
			m_isPlayed = true;
		}
	}
}
