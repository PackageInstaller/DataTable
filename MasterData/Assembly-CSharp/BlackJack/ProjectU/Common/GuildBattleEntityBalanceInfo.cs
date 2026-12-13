using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityBalanceInfo : GuildBattleEntityInfoBase
{
	public int LastSeasonRank = -1;

	[CompilerGenerated]
	private int _0024SiA;

	[CompilerGenerated]
	private GuildBattleGetRewardState _0024tiA;

	[CompilerGenerated]
	private int _0024TiA;

	public int LastSeasonGradeScore
	{
		[CompilerGenerated]
		get
		{
			return _0024SiA;
		}
		[CompilerGenerated]
		set
		{
			_0024SiA = value;
		}
	}

	public GuildBattleGetRewardState GetRewardState
	{
		[CompilerGenerated]
		get
		{
			return _0024tiA;
		}
		[CompilerGenerated]
		set
		{
			_0024tiA = value;
		}
	}

	public int GradeProtectUseTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024TiA;
		}
		[CompilerGenerated]
		set
		{
			_0024TiA = value;
		}
	}
}
