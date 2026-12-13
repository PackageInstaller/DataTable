using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityBalanceInfo : GuildBattleEntityInfoBase
{
	public int LastSeasonRank = -1;

	[CompilerGenerated]
	private int _0024PiA;

	[CompilerGenerated]
	private GuildBattleGetRewardState _0024qiA;

	[CompilerGenerated]
	private int _0024QiA;

	public int LastSeasonGradeScore
	{
		[CompilerGenerated]
		get
		{
			return _0024PiA;
		}
		[CompilerGenerated]
		set
		{
			_0024PiA = value;
		}
	}

	public GuildBattleGetRewardState GetRewardState
	{
		[CompilerGenerated]
		get
		{
			return _0024qiA;
		}
		[CompilerGenerated]
		set
		{
			_0024qiA = value;
		}
	}

	public int GradeProtectUseTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024QiA;
		}
		[CompilerGenerated]
		set
		{
			_0024QiA = value;
		}
	}
}
