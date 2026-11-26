using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class RuntimeAnimatorTimelineData
{
	public int overrideId;

	public string audioGroupId = "";

	public AnimatorTimelineAudioGroupScope audioGroupScope;

	public int frameCount;

	public List<AnimatorTimelineBehaviorData> behaviorDataList = new List<AnimatorTimelineBehaviorData>();
}
