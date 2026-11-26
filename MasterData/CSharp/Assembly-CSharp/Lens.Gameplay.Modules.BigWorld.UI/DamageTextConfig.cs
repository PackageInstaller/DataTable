using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageTextConfig : ScriptableObject
{
	public DamageTextColorConfig[] damageTextColorConfigs;

	public DamageTextCombinationConfig[] combinationConfigs;

	public DamageTextAnimationBakedData[] animationBakedDatas;

	public SpacingCompensation[] spacingCompensations;
}
