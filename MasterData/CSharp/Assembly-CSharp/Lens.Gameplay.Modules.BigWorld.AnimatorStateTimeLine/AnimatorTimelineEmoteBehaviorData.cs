using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class AnimatorTimelineEmoteBehaviorData : AnimatorTimelineBehaviorData
{
	public EmoteIndexType moteIndexType;

	public bool resetToNormal = true;

	public bool separateConfig;

	public EmoteIndexType eyeEmote;

	public EmoteIndexType mouthEmote;

	public List<MountFoodToFaceConfig> mountFoodToFaceConfigs;

	public bool mountFoodToFaceConfigsEnabled;
}
