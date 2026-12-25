using System;
using BlackJack.ProjectU.Scene;
using UnityEngine.Playables;

[Serializable]
public class PlayTalkMorphBehaviour : TimelineBehaviourEx
{
	private ActorMorphMouthController ctrl
	{
		get
		{
			PlayTalkMorphClip playTalkMorphClip = m_clip as PlayTalkMorphClip;
			if (playTalkMorphClip != null)
			{
				PlayTalkMorphTrack playTalkMorphTrack = playTalkMorphClip.track as PlayTalkMorphTrack;
				if (playTalkMorphTrack != null && playTalkMorphTrack.root != null)
				{
					return playTalkMorphTrack.root.GetComponent<ActorMorphMouthController>();
				}
			}
			return null;
		}
	}

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		PlayTalkMorphClip playTalkMorphClip = m_clip as PlayTalkMorphClip;
		if (ctrl != null && playTalkMorphClip != null)
		{
			ctrl.StartTalk(p1: true, !playTalkMorphClip.useSound, playTalkMorphClip.RTPCKey);
		}
	}

	public override void OnBehaviourPause(Playable p1, FrameData p2)
	{
		if (ctrl != null)
		{
			ctrl.StopTalk();
		}
	}
}
