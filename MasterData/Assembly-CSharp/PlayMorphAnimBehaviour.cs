using System;
using BlackJack.ProjectU.Scene;
using UnityEngine.Playables;

[Serializable]
public class PlayMorphAnimBehaviour : TimelineBehaviourEx
{
	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		PlayMorphAnimClip playMorphAnimClip = m_clip as PlayMorphAnimClip;
		if (!(playMorphAnimClip != null))
		{
			return;
		}
		PlayMorphAnimTrack playMorphAnimTrack = playMorphAnimClip.track as PlayMorphAnimTrack;
		if (playMorphAnimTrack != null && playMorphAnimTrack.root != null)
		{
			ActorMorphAnimator component = playMorphAnimTrack.root.GetComponent<ActorMorphAnimator>();
			if (component != null)
			{
				component.Play(playMorphAnimClip.clipName, playMorphAnimClip.fadeTime);
			}
		}
	}
}
