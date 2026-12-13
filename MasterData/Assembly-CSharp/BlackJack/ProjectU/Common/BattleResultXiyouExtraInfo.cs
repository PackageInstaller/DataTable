using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleResultXiyouExtraInfo : BattleResultExtraInfo
{
	[CompilerGenerated]
	private int _0024fvA;

	[CompilerGenerated]
	private int _0024FvA;

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024fvA;
		}
		[CompilerGenerated]
		set
		{
			_0024fvA = value;
		}
	}

	public int DifficultyLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024FvA;
		}
		[CompilerGenerated]
		set
		{
			_0024FvA = value;
		}
	}

	public override BattleResultExtraInfoType _0024gCd()
	{
		return BattleResultExtraInfoType.Xiyou;
	}
}
