using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaSeasonInfo
{
	[CompilerGenerated]
	private int _0024JmA;

	public DateTime FirstJoinRankingMatchDate = DateTime.MinValue;

	[CompilerGenerated]
	private DateTime _0024kmA;

	[CompilerGenerated]
	private int _0024KmA;

	[CompilerGenerated]
	private PeakArenaMatchStats _0024lmA;

	[CompilerGenerated]
	private PeakArenaMatchStats _0024LmA;

	[CompilerGenerated]
	private List<string> _0024mmA;

	[CompilerGenerated]
	private List<int> _0024MmA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024nmA;

	[CompilerGenerated]
	private int _0024NmA;

	[CompilerGenerated]
	private PeakArenaBetInfo _0024omA;

	[CompilerGenerated]
	private bool _0024OmA;

	[CompilerGenerated]
	private bool _0024pmA;

	[CompilerGenerated]
	private bool _0024PmA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024JmA;
		}
		[CompilerGenerated]
		set
		{
			_0024JmA = value;
		}
	}

	public DateTime WeekFirstWinDate
	{
		[CompilerGenerated]
		get
		{
			return _0024kmA;
		}
		[CompilerGenerated]
		set
		{
			_0024kmA = value;
		}
	}

	public int WeekFirstWinRewardStatus
	{
		[CompilerGenerated]
		get
		{
			return _0024KmA;
		}
		[CompilerGenerated]
		set
		{
			_0024KmA = value;
		}
	}

	public PeakArenaMatchStats LeisureMatch
	{
		[CompilerGenerated]
		get
		{
			return _0024lmA;
		}
		[CompilerGenerated]
		set
		{
			_0024lmA = value;
		}
	}

	public PeakArenaMatchStats RankingMatch
	{
		[CompilerGenerated]
		get
		{
			return _0024LmA;
		}
		[CompilerGenerated]
		set
		{
			_0024LmA = value;
		}
	}

	public List<string> WeekGradeRewardAcquired
	{
		[CompilerGenerated]
		get
		{
			return _0024mmA;
		}
		[CompilerGenerated]
		set
		{
			_0024mmA = value;
		}
	}

	public List<int> ReachGradeRewardAcquired
	{
		[CompilerGenerated]
		get
		{
			return _0024MmA;
		}
		[CompilerGenerated]
		set
		{
			_0024MmA = value;
		}
	}

	public Dictionary<int, int> HistoricalScoreInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024nmA;
		}
		[CompilerGenerated]
		set
		{
			_0024nmA = value;
		}
	}

	public int ProtectItemUseCount
	{
		[CompilerGenerated]
		get
		{
			return _0024NmA;
		}
		[CompilerGenerated]
		set
		{
			_0024NmA = value;
		}
	}

	public PeakArenaBetInfo BetInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024omA;
		}
		[CompilerGenerated]
		set
		{
			_0024omA = value;
		}
	}

	public bool SendSkinUnlockItemRecycleMail
	{
		[CompilerGenerated]
		get
		{
			return _0024OmA;
		}
		[CompilerGenerated]
		set
		{
			_0024OmA = value;
		}
	}

	public bool PlusTaskCompensated
	{
		[CompilerGenerated]
		get
		{
			return _0024pmA;
		}
		[CompilerGenerated]
		set
		{
			_0024pmA = value;
		}
	}

	public bool OldWorldTaskCompensated
	{
		[CompilerGenerated]
		get
		{
			return _0024PmA;
		}
		[CompilerGenerated]
		set
		{
			_0024PmA = value;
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
