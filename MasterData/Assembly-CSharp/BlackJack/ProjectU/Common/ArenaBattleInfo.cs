using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaBattleInfo
{
	[CompilerGenerated]
	private ArenaOpponentDifficulty _0024EY;

	[CompilerGenerated]
	private DateTime _0024fY;

	[CompilerGenerated]
	private bool _0024FY;

	[CompilerGenerated]
	private ArenaBattleReportStatus _0024gY;

	public ArenaPlayerDefensiveTeamSnapshot Snapshot = new ArenaPlayerDefensiveTeamSnapshot();

	public ArenaOpponentDifficulty Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024EY;
		}
		[CompilerGenerated]
		set
		{
			_0024EY = value;
		}
	}

	public DateTime ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fY;
		}
		[CompilerGenerated]
		set
		{
			_0024fY = value;
		}
	}

	public bool IsAutoBattle
	{
		[CompilerGenerated]
		get
		{
			return _0024FY;
		}
		[CompilerGenerated]
		set
		{
			_0024FY = value;
		}
	}

	public ArenaBattleReportStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024gY;
		}
		[CompilerGenerated]
		set
		{
			_0024gY = value;
		}
	}
}
