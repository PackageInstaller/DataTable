using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeInnerForceRefineUnitInfo : CharFastUpgradeUnitBaseInfo
{
	[CompilerGenerated]
	private int _0024oCA;

	public override int TargetLevel => Owner.TargetLevelConf.InnerForceRefined;

	public int CurRemainCount
	{
		[CompilerGenerated]
		get
		{
			return _0024oCA;
		}
		[CompilerGenerated]
		set
		{
			_0024oCA = value;
		}
	}

	public CharFastUpgradeInnerForceRefineUnitInfo(CharacterFastUpgradeInfo p1)
		: base(p1)
	{
	}

	public override int _0024sid()
	{
		return 0;
	}

	public override int _0024Rid()
	{
		return TargetLevel;
	}

	public override bool _0024Sid()
	{
		return CurRemainCount > TargetLevel;
	}

	public int _0024MGb()
	{
		int num = CurRemainCount - TargetLevel;
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}
}
