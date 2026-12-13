using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaSeasonInfo
{
	[CompilerGenerated]
	private int _0024QLA;

	public DateTime FirstJoinRankingMatchDate = DateTime.MinValue;

	[CompilerGenerated]
	private DateTime _0024rLA;

	[CompilerGenerated]
	private int _0024RLA;

	[CompilerGenerated]
	private PeakArenaMatchStats _0024sLA;

	[CompilerGenerated]
	private PeakArenaMatchStats _0024SLA;

	[CompilerGenerated]
	private List<string> _0024tLA;

	[CompilerGenerated]
	private List<int> _0024TLA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024uLA;

	[CompilerGenerated]
	private int _0024ULA;

	[CompilerGenerated]
	private PeakArenaBetInfo _0024vLA;

	[CompilerGenerated]
	private bool _0024VLA;

	[CompilerGenerated]
	private bool _0024wLA;

	[CompilerGenerated]
	private bool _0024WLA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024QLA;
		}
		[CompilerGenerated]
		set
		{
			_0024QLA = value;
		}
	}

	public DateTime WeekFirstWinDate
	{
		[CompilerGenerated]
		get
		{
			return _0024rLA;
		}
		[CompilerGenerated]
		set
		{
			_0024rLA = value;
		}
	}

	public int WeekFirstWinRewardStatus
	{
		[CompilerGenerated]
		get
		{
			return _0024RLA;
		}
		[CompilerGenerated]
		set
		{
			_0024RLA = value;
		}
	}

	public PeakArenaMatchStats LeisureMatch
	{
		[CompilerGenerated]
		get
		{
			return _0024sLA;
		}
		[CompilerGenerated]
		set
		{
			_0024sLA = value;
		}
	}

	public PeakArenaMatchStats RankingMatch
	{
		[CompilerGenerated]
		get
		{
			return _0024SLA;
		}
		[CompilerGenerated]
		set
		{
			_0024SLA = value;
		}
	}

	public List<string> WeekGradeRewardAcquired
	{
		[CompilerGenerated]
		get
		{
			return _0024tLA;
		}
		[CompilerGenerated]
		set
		{
			_0024tLA = value;
		}
	}

	public List<int> ReachGradeRewardAcquired
	{
		[CompilerGenerated]
		get
		{
			return _0024TLA;
		}
		[CompilerGenerated]
		set
		{
			_0024TLA = value;
		}
	}

	public Dictionary<int, int> HistoricalScoreInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024uLA;
		}
		[CompilerGenerated]
		set
		{
			_0024uLA = value;
		}
	}

	public int ProtectItemUseCount
	{
		[CompilerGenerated]
		get
		{
			return _0024ULA;
		}
		[CompilerGenerated]
		set
		{
			_0024ULA = value;
		}
	}

	public PeakArenaBetInfo BetInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024vLA;
		}
		[CompilerGenerated]
		set
		{
			_0024vLA = value;
		}
	}

	public bool SendSkinUnlockItemRecycleMail
	{
		[CompilerGenerated]
		get
		{
			return _0024VLA;
		}
		[CompilerGenerated]
		set
		{
			_0024VLA = value;
		}
	}

	public bool PlusTaskCompensated
	{
		[CompilerGenerated]
		get
		{
			return _0024wLA;
		}
		[CompilerGenerated]
		set
		{
			_0024wLA = value;
		}
	}

	public bool OldWorldTaskCompensated
	{
		[CompilerGenerated]
		get
		{
			return _0024WLA;
		}
		[CompilerGenerated]
		set
		{
			_0024WLA = value;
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
