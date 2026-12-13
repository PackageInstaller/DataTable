using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaBattleInfo
{
	[CompilerGenerated]
	private ArenaOpponentDifficulty _0024HY;

	[CompilerGenerated]
	private DateTime _0024iY;

	[CompilerGenerated]
	private bool _0024IY;

	[CompilerGenerated]
	private ArenaBattleReportStatus _0024jY;

	public ArenaPlayerDefensiveTeamSnapshot Snapshot = new ArenaPlayerDefensiveTeamSnapshot();

	public ArenaOpponentDifficulty Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024HY;
		}
		[CompilerGenerated]
		set
		{
			_0024HY = value;
		}
	}

	public DateTime ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024iY;
		}
		[CompilerGenerated]
		set
		{
			_0024iY = value;
		}
	}

	public bool IsAutoBattle
	{
		[CompilerGenerated]
		get
		{
			return _0024IY;
		}
		[CompilerGenerated]
		set
		{
			_0024IY = value;
		}
	}

	public ArenaBattleReportStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024jY;
		}
		[CompilerGenerated]
		set
		{
			_0024jY = value;
		}
	}
}
