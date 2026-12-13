using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaPlayerSeasonInfo
{
	[CompilerGenerated]
	private int _0024dnA;

	[CompilerGenerated]
	private int _0024DnA;

	[CompilerGenerated]
	private int _0024enA;

	[CompilerGenerated]
	private int _0024EnA;

	[CompilerGenerated]
	private int _0024fnA;

	[CompilerGenerated]
	private int _0024FnA;

	[CompilerGenerated]
	private int _0024gnA;

	[CompilerGenerated]
	private int _0024GnA;

	public Dictionary<int, PeakArenaCharacterSeasonInfo> CharInfos = new Dictionary<int, PeakArenaCharacterSeasonInfo>();

	public Dictionary<int, PeakArenaBattleMapInfo> MapInfos = new Dictionary<int, PeakArenaBattleMapInfo>();

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024dnA;
		}
		[CompilerGenerated]
		set
		{
			_0024dnA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024DnA;
		}
		[CompilerGenerated]
		set
		{
			_0024DnA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024enA;
		}
		[CompilerGenerated]
		set
		{
			_0024enA = value;
		}
	}

	public int Wins
	{
		[CompilerGenerated]
		get
		{
			return _0024EnA;
		}
		[CompilerGenerated]
		set
		{
			_0024EnA = value;
		}
	}

	public int PlayOffRank
	{
		[CompilerGenerated]
		get
		{
			return _0024fnA;
		}
		[CompilerGenerated]
		set
		{
			_0024fnA = value;
		}
	}

	public int WinStreakMax
	{
		[CompilerGenerated]
		get
		{
			return _0024FnA;
		}
		[CompilerGenerated]
		set
		{
			_0024FnA = value;
		}
	}

	public int WinStreaks
	{
		[CompilerGenerated]
		get
		{
			return _0024gnA;
		}
		[CompilerGenerated]
		set
		{
			_0024gnA = value;
		}
	}

	public int TotalBattles
	{
		[CompilerGenerated]
		get
		{
			return _0024GnA;
		}
		[CompilerGenerated]
		set
		{
			_0024GnA = value;
		}
	}
}
