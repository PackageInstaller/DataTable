using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaSeasonInfo
{
	[CompilerGenerated]
	private int _0024glA;

	public DateTime FirstJoinRankingMatchDate = DateTime.MinValue;

	[CompilerGenerated]
	private DateTime _0024GlA;

	[CompilerGenerated]
	private int _0024hlA;

	[CompilerGenerated]
	private PeakArenaMatchStats _0024HlA;

	[CompilerGenerated]
	private PeakArenaMatchStats _0024ilA;

	[CompilerGenerated]
	private List<string> _0024IlA;

	[CompilerGenerated]
	private List<int> _0024jlA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024JlA;

	[CompilerGenerated]
	private int _0024klA;

	[CompilerGenerated]
	private PeakArenaBetInfo _0024KlA;

	[CompilerGenerated]
	private bool _0024llA;

	[CompilerGenerated]
	private bool _0024LlA;

	[CompilerGenerated]
	private bool _0024mlA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024glA;
		}
		[CompilerGenerated]
		set
		{
			_0024glA = value;
		}
	}

	public DateTime WeekFirstWinDate
	{
		[CompilerGenerated]
		get
		{
			return _0024GlA;
		}
		[CompilerGenerated]
		set
		{
			_0024GlA = value;
		}
	}

	public int WeekFirstWinRewardStatus
	{
		[CompilerGenerated]
		get
		{
			return _0024hlA;
		}
		[CompilerGenerated]
		set
		{
			_0024hlA = value;
		}
	}

	public PeakArenaMatchStats LeisureMatch
	{
		[CompilerGenerated]
		get
		{
			return _0024HlA;
		}
		[CompilerGenerated]
		set
		{
			_0024HlA = value;
		}
	}

	public PeakArenaMatchStats RankingMatch
	{
		[CompilerGenerated]
		get
		{
			return _0024ilA;
		}
		[CompilerGenerated]
		set
		{
			_0024ilA = value;
		}
	}

	public List<string> WeekGradeRewardAcquired
	{
		[CompilerGenerated]
		get
		{
			return _0024IlA;
		}
		[CompilerGenerated]
		set
		{
			_0024IlA = value;
		}
	}

	public List<int> ReachGradeRewardAcquired
	{
		[CompilerGenerated]
		get
		{
			return _0024jlA;
		}
		[CompilerGenerated]
		set
		{
			_0024jlA = value;
		}
	}

	public Dictionary<int, int> HistoricalScoreInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024JlA;
		}
		[CompilerGenerated]
		set
		{
			_0024JlA = value;
		}
	}

	public int ProtectItemUseCount
	{
		[CompilerGenerated]
		get
		{
			return _0024klA;
		}
		[CompilerGenerated]
		set
		{
			_0024klA = value;
		}
	}

	public PeakArenaBetInfo BetInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024KlA;
		}
		[CompilerGenerated]
		set
		{
			_0024KlA = value;
		}
	}

	public bool SendSkinUnlockItemRecycleMail
	{
		[CompilerGenerated]
		get
		{
			return _0024llA;
		}
		[CompilerGenerated]
		set
		{
			_0024llA = value;
		}
	}

	public bool PlusTaskCompensated
	{
		[CompilerGenerated]
		get
		{
			return _0024LlA;
		}
		[CompilerGenerated]
		set
		{
			_0024LlA = value;
		}
	}

	public bool OldWorldTaskCompensated
	{
		[CompilerGenerated]
		get
		{
			return _0024mlA;
		}
		[CompilerGenerated]
		set
		{
			_0024mlA = value;
		}
	}

	public PeakArenaSeasonInfo()
	{
		LeisureMatch = new PeakArenaMatchStats();
		RankingMatch = new PeakArenaMatchStats();
		WeekGradeRewardAcquired = new List<string>();
		ReachGradeRewardAcquired = new List<int>();
		HistoricalScoreInfos = new Dictionary<int, int>();
		BetInfo = new PeakArenaBetInfo();
	}

	public override string ToString()
	{
		string text = "[" + string.Join(",", WeekGradeRewardAcquired.ToArray()) + "]";
		List<string> list = new List<string>();
		foreach (int item in ReachGradeRewardAcquired)
		{
			list.Add(item.ToString());
		}
		string text2 = "[" + string.Join(",", list.ToArray()) + "]";
		return $"SeasonId:{SeasonId}, WeekFirstWinDate:{WeekFirstWinDate}, WeekFirstWinRewardStatus:{WeekFirstWinRewardStatus}, LeisureMatch:{LeisureMatch}, RankingMatch:{RankingMatch}, WeekGradeRewardAcquired:{text}, ReachGradeRewardAcquired:{text2}";
	}
}
