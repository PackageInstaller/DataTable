using System;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class DamageTextLibrary
{
	public DamageTextColorConfig[] damageTextColorConfigs;

	public DamageTextCombinationConfig[] combinationConfigs;

	public DamageTextAnimationBakedData[] animationBakedDatas;

	public SpacingCompensation[] spacingCompensations;
}
