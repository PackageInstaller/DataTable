using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeInnerForceRefineUnitInfo : CharFastUpgradeUnitBaseInfo
{
	[CompilerGenerated]
	private int _0024wcA;

	public override int TargetLevel => Owner.TargetLevelConf.InnerForceRefined;

	public int CurRemainCount
	{
		[CompilerGenerated]
		get
		{
			return _0024wcA;
		}
		[CompilerGenerated]
		set
		{
			_0024wcA = value;
		}
	}

	public CharFastUpgradeInnerForceRefineUnitInfo(CharacterFastUpgradeInfo _1)
		: base(_1)
	{
	}

	public override int _0024qhd()
	{
		return 0;
	}

	public override int _0024Phd()
	{
		return TargetLevel;
	}

	public override bool _0024Qhd()
	{
		return CurRemainCount > TargetLevel;
	}

	public int _0024Ggb()
	{
		int num = CurRemainCount - TargetLevel;
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}
}
