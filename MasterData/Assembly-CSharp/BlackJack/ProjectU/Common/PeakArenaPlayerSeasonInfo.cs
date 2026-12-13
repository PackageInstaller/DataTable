using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaPlayerSeasonInfo
{
	[CompilerGenerated]
	private int _0024SmA;

	[CompilerGenerated]
	private int _0024tmA;

	[CompilerGenerated]
	private int _0024TmA;

	[CompilerGenerated]
	private int _0024umA;

	[CompilerGenerated]
	private int _0024UmA;

	[CompilerGenerated]
	private int _0024vmA;

	[CompilerGenerated]
	private int _0024VmA;

	[CompilerGenerated]
	private int _0024wmA;

	public Dictionary<int, PeakArenaCharacterSeasonInfo> CharInfos = new Dictionary<int, PeakArenaCharacterSeasonInfo>();

	public Dictionary<int, PeakArenaBattleMapInfo> MapInfos = new Dictionary<int, PeakArenaBattleMapInfo>();

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024SmA;
		}
		[CompilerGenerated]
		set
		{
			_0024SmA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024tmA;
		}
		[CompilerGenerated]
		set
		{
			_0024tmA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024TmA;
		}
		[CompilerGenerated]
		set
		{
			_0024TmA = value;
		}
	}

	public int Wins
	{
		[CompilerGenerated]
		get
		{
			return _0024umA;
		}
		[CompilerGenerated]
		set
		{
			_0024umA = value;
		}
	}

	public int PlayOffRank
	{
		[CompilerGenerated]
		get
		{
			return _0024UmA;
		}
		[CompilerGenerated]
		set
		{
			_0024UmA = value;
		}
	}

	public int WinStreakMax
	{
		[CompilerGenerated]
		get
		{
			return _0024vmA;
		}
		[CompilerGenerated]
		set
		{
			_0024vmA = value;
		}
	}

	public int WinStreaks
	{
		[CompilerGenerated]
		get
		{
			return _0024VmA;
		}
		[CompilerGenerated]
		set
		{
			_0024VmA = value;
		}
	}

	public int TotalBattles
	{
		[CompilerGenerated]
		get
		{
			return _0024wmA;
		}
		[CompilerGenerated]
		set
		{
			_0024wmA = value;
		}
	}
}
