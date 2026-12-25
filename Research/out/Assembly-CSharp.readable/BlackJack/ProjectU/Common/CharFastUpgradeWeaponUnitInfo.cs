namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeWeaponUnitInfo : CharFastUpgradeUnitBaseInfo
{
	public override int TargetLevel => Owner.TargetLevelConf.WeaponLevel;

	public CharFastUpgradeWeaponUnitInfo(CharacterFastUpgradeInfo p1)
		: base(p1)
	{
	}
}
