using System;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class AnimatorTimelineEventBehaviorData : AnimatorTimelineBehaviorData
{
	public EAnimatorTimelineEventEnum eventEnum;

	public int intValue;

	public bool boolValue;
}
