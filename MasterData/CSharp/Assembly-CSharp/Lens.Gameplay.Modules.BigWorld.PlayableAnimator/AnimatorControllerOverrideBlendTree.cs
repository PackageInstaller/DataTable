using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class AnimatorControllerOverrideBlendTree
{
	public List<AnimatorControllerOverrideData> blendTreeOverrideList = new List<AnimatorControllerOverrideData>();
}
