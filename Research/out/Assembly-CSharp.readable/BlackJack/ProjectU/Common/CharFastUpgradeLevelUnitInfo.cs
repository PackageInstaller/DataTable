using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeLevelUnitInfo : CharFastUpgradeUnitBaseInfo
{
	[CompilerGenerated]
	private int _0024lCA;

	public override int TargetLevel => Owner.TargetLevelConf.ID;

	public int NeedExps
	{
		[CompilerGenerated]
		get
		{
			return _0024lCA;
		}
		[CompilerGenerated]
		set
		{
			_0024lCA = value;
		}
	}

	public CharFastUpgradeLevelUnitInfo(CharacterFastUpgradeInfo p1)
		: base(p1)
	{
	}
}
