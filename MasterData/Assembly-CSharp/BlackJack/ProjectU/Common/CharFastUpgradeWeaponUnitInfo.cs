namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeWeaponUnitInfo : CharFastUpgradeUnitBaseInfo
{
	public override int TargetLevel => Owner.TargetLevelConf.WeaponLevel;

	public CharFastUpgradeWeaponUnitInfo(CharacterFastUpgradeInfo _1)
		: base(_1)
	{
	}
}
