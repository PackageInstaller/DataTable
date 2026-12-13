using System;
using UnityEngine.Playables;

[Serializable]
public class PlayAnimationBehaviour : TimelineBehaviourEx
{
	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		PlayAnimationClip playAnimationClip = m_clip as PlayAnimationClip;
		if (playAnimationClip == null)
		{
			return;
		}
		PlayAnimationTrack playAnimationTrack = m_clip.track as PlayAnimationTrack;
		if (!(playAnimationTrack == null))
		{
			if (playAnimationClip.fadeTime < float.Epsilon)
			{
				playAnimationTrack.anim.Play(playAnimationClip.clipName);
			}
			else
			{
				playAnimationTrack.anim.CrossFade(playAnimationClip.clipName, playAnimationClip.fadeTime);
			}
		}
	}
}
