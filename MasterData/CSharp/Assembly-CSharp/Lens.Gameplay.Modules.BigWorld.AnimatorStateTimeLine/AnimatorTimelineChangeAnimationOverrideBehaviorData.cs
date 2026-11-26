using System;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class AnimatorTimelineChangeAnimationOverrideBehaviorData : AnimatorTimelineBehaviorData
{
	public int currentOverrideIndex;

	public int targetOverrideIndex;
}
