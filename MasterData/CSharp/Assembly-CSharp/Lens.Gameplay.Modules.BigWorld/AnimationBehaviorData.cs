using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class AnimationBehaviorData : SkillBehaviorData
{
	public bool loop;

	public int fadeTime;

	public string selectedStateName;

	public bool rootmotion = true;

	public bool kiboRootmotion = true;

	public bool cantBeBlock;

	public bool ignoreBlock;

	public int lastLayerIndex;

	public bool isPartsAnimation;

	public int aniLength = 10;

	public int layerIndex;

	public int defaultAniLength;

	public int aniStartFrame;

	public int aniEndFrame;

	public float aniPlaySpeed;

	public bool segmentedAnimation;

	public bool useBlendTree;

	public bool moveAttack;

	public override Type runtimeType => typeof(AnimationBehavior);

	public override bool runOnRemote => true;
}
