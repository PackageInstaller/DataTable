using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityBalanceInfo : GuildBattleEntityInfoBase
{
	public int LastSeasonRank = -1;

	[CompilerGenerated]
	private int _0024KIA;

	[CompilerGenerated]
	private GuildBattleGetRewardState _0024lIA;

	[CompilerGenerated]
	private int _0024LIA;

	public int LastSeasonGradeScore
	{
		[CompilerGenerated]
		get
		{
			return _0024KIA;
		}
		[CompilerGenerated]
		set
		{
			_0024KIA = value;
		}
	}

	public GuildBattleGetRewardState GetRewardState
	{
		[CompilerGenerated]
		get
		{
			return _0024lIA;
		}
		[CompilerGenerated]
		set
		{
			_0024lIA = value;
		}
	}

	public int GradeProtectUseTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024LIA;
		}
		[CompilerGenerated]
		set
		{
			_0024LIA = value;
		}
	}
}
