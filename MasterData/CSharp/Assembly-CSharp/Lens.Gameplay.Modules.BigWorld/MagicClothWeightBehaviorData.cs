using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class MagicClothWeightBehaviorData : SkillBehaviorData
{
	public float weight = 1f;

	public int blendTime = 200;

	public float[] clothTypeWeight = Array.Empty<float>();

	public override Type runtimeType => typeof(MagicClothWeightBehavior);

	public override bool runOnRemote => true;
}
