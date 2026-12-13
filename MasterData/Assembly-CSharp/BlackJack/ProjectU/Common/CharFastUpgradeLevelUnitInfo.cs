using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeLevelUnitInfo : CharFastUpgradeUnitBaseInfo
{
	[CompilerGenerated]
	private int _0024qcA;

	public override int TargetLevel => Owner.TargetLevelConf.ID;

	public int NeedExps
	{
		[CompilerGenerated]
		get
		{
			return _0024qcA;
		}
		[CompilerGenerated]
		set
		{
			_0024qcA = value;
		}
	}

	public CharFastUpgradeLevelUnitInfo(CharacterFastUpgradeInfo _1)
		: base(_1)
	{
	}
}
