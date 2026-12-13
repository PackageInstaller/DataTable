using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeWeaponGradeUnitInfo : CharFastUpgradeUnitBaseInfo
{
	public override int TargetLevel
	{
		get
		{
			ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(Owner.CharId);
			if (Owner.TargetLevelConf.WeaponGradeLevel > configDataCharacterBaseInfo.Weapon.GradeMax)
			{
				return configDataCharacterBaseInfo.Weapon.GradeMax;
			}
			return Owner.TargetLevelConf.WeaponGradeLevel;
		}
	}

	public CharFastUpgradeWeaponGradeUnitInfo(CharacterFastUpgradeInfo _1)
		: base(_1)
	{
	}
}
