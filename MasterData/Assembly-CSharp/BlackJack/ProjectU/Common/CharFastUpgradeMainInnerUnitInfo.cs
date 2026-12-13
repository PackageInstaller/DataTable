namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeMainInnerUnitInfo : CharFastUpgradeUnitBaseInfo
{
	public override int TargetLevel => Owner.TargetLevelConf.MainInnerLevel;

	public CharFastUpgradeMainInnerUnitInfo(CharacterFastUpgradeInfo _1)
		: base(_1)
	{
	}
}
