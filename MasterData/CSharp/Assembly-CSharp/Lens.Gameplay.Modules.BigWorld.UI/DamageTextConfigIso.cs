namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageTextConfigIso
{
	public DamageTextColorConfig[] damageTextColorConfigs;

	public DamageTextCombinationConfig[] combinationConfigs;

	public DamageTextAnimationBakedData[] animationBakedDatas;

	public SpacingCompensation[] spacingCompensations;

	public DamageTextConfigIso(DamageTextConfig src)
	{
		damageTextColorConfigs = src.damageTextColorConfigs;
		combinationConfigs = src.combinationConfigs;
		animationBakedDatas = src.animationBakedDatas;
		spacingCompensations = src.spacingCompensations;
	}
}
