using System;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorTimelineMagicClothWeightBehaviorData : AnimatorTimelineBehaviorData
{
	public float weight = 1f;

	public int blendTime = 200;

	public float[] clothTypeWeight = Array.Empty<float>();
}
