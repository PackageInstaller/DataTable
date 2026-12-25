using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaBattleInfo
{
	[CompilerGenerated]
	private ArenaOpponentDifficulty _0024yY;

	[CompilerGenerated]
	private DateTime _0024YY;

	[CompilerGenerated]
	private bool _0024zY;

	[CompilerGenerated]
	private ArenaBattleReportStatus _0024ZY;

	public ArenaPlayerDefensiveTeamSnapshot Snapshot = new ArenaPlayerDefensiveTeamSnapshot();

	public ArenaOpponentDifficulty Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024yY;
		}
		[CompilerGenerated]
		set
		{
			_0024yY = value;
		}
	}

	public DateTime ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024YY;
		}
		[CompilerGenerated]
		set
		{
			_0024YY = value;
		}
	}

	public bool IsAutoBattle
	{
		[CompilerGenerated]
		get
		{
			return _0024zY;
		}
		[CompilerGenerated]
		set
		{
			_0024zY = value;
		}
	}

	public ArenaBattleReportStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024ZY;
		}
		[CompilerGenerated]
		set
		{
			_0024ZY = value;
		}
	}
}
