using System;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class AnimatorTimelineEntityGroupCountBehaviorData : AnimatorTimelineBehaviorData
{
	public string entityAudioGroupId = "";

	public AnimatorTimelineCountGroupScope groupScope;
}
