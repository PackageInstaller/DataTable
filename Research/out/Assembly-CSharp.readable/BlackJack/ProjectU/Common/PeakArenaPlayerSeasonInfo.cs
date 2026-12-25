using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaPlayerSeasonInfo
{
	[CompilerGenerated]
	private int _0024wnA;

	[CompilerGenerated]
	private int _0024WnA;

	[CompilerGenerated]
	private int _0024xnA;

	[CompilerGenerated]
	private int _0024XnA;

	[CompilerGenerated]
	private int _0024ynA;

	[CompilerGenerated]
	private int _0024YnA;

	[CompilerGenerated]
	private int _0024znA;

	[CompilerGenerated]
	private int _0024ZnA;

	public Dictionary<int, PeakArenaCharacterSeasonInfo> CharInfos = new Dictionary<int, PeakArenaCharacterSeasonInfo>();

	public Dictionary<int, PeakArenaBattleMapInfo> MapInfos = new Dictionary<int, PeakArenaBattleMapInfo>();

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024wnA;
		}
		[CompilerGenerated]
		set
		{
			_0024wnA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024WnA;
		}
		[CompilerGenerated]
		set
		{
			_0024WnA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024xnA;
		}
		[CompilerGenerated]
		set
		{
			_0024xnA = value;
		}
	}

	public int Wins
	{
		[CompilerGenerated]
		get
		{
			return _0024XnA;
		}
		[CompilerGenerated]
		set
		{
			_0024XnA = value;
		}
	}

	public int PlayOffRank
	{
		[CompilerGenerated]
		get
		{
			return _0024ynA;
		}
		[CompilerGenerated]
		set
		{
			_0024ynA = value;
		}
	}

	public int WinStreakMax
	{
		[CompilerGenerated]
		get
		{
			return _0024YnA;
		}
		[CompilerGenerated]
		set
		{
			_0024YnA = value;
		}
	}

	public int WinStreaks
	{
		[CompilerGenerated]
		get
		{
			return _0024znA;
		}
		[CompilerGenerated]
		set
		{
			_0024znA = value;
		}
	}

	public int TotalBattles
	{
		[CompilerGenerated]
		get
		{
			return _0024ZnA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZnA = value;
		}
	}
}
