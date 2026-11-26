using System;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class AnimatorTimelineBindModelBehaviorData : AnimatorTimelineBehaviorData
{
	public int weaponId;

	public int weaponIndex;

	public bool useHeroWeaponSkin;

	public bool manualBindModel;

	public string targetPath;

	public string bindTarget;

	public bool isLoop;

	public int animationStartFrame;
}
