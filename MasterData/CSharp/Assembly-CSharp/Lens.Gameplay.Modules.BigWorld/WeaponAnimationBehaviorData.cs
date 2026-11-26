using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class WeaponAnimationBehaviorData : SkillBehaviorData
{
	public int weaponIndex = 1;

	public bool loop;

	public int fadeTime;

	public string selectedStateName;

	public bool isPartsAnimation;

	public int aniLength = 10;

	public int layerIndex;

	public int defaultAniLength;

	public int aniStartFrame;

	public int aniEndFrame;

	public float aniPlaySpeed;

	public bool segmentedAnimation;

	public override Type runtimeType => typeof(WeaponAnimationBehavior);

	public override bool runOnRemote => true;
}
