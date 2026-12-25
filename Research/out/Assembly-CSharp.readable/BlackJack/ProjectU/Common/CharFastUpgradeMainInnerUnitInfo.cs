namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeMainInnerUnitInfo : CharFastUpgradeUnitBaseInfo
{
	public override int TargetLevel => Owner.TargetLevelConf.MainInnerLevel;

	public CharFastUpgradeMainInnerUnitInfo(CharacterFastUpgradeInfo p1)
		: base(p1)
	{
	}
}
