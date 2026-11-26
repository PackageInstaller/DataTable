using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class AnimatorControllerOverrideData
{
	public List<AnimatorControllerOverrideClip> overrideClips = new List<AnimatorControllerOverrideClip>();

	public AnimatorControllerOverrideBlendTree overrideBlendTree = new AnimatorControllerOverrideBlendTree();
}
