using System;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine.Playables;

namespace Assets.Scripts.Gameplay.Tools.TimelineExtensions.PetCatch;

[Serializable]
public class PetCatchAnimationClipBehaviour : PlayableBehaviour
{
	public string animState;

	public PlayableAnimator animator { get; set; }

	public override void OnPlayableCreate(Playable playable)
	{
		base.OnPlayableCreate(playable);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		animator?.CrossFade(animState, 0.25f);
		base.OnBehaviourPlay(playable, info);
	}

	public override void PrepareFrame(Playable playable, FrameData info)
	{
		base.PrepareFrame(playable, info);
	}
}
