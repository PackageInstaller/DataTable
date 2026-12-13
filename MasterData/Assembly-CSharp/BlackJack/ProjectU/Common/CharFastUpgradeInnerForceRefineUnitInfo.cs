using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeInnerForceRefineUnitInfo : CharFastUpgradeUnitBaseInfo
{
	[CompilerGenerated]
	private int _0024tcA;

	public override int TargetLevel => Owner.TargetLevelConf.InnerForceRefined;

	public int CurRemainCount
	{
		[CompilerGenerated]
		get
		{
			return _0024tcA;
		}
		[CompilerGenerated]
		set
		{
			_0024tcA = value;
		}
	}

	public CharFastUpgradeInnerForceRefineUnitInfo(CharacterFastUpgradeInfo _1)
		: base(_1)
	{
	}

	public override int _0024oCd()
	{
		return 0;
	}

	public override int _0024NCd()
	{
		return TargetLevel;
	}

	public override bool _0024OCd()
	{
		return CurRemainCount > TargetLevel;
	}

	public int _0024egb()
	{
		int num = CurRemainCount - TargetLevel;
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}
}
