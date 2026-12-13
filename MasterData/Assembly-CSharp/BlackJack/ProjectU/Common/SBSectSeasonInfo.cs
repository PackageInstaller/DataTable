using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectSeasonInfo
{
	[CompilerGenerated]
	private int _0024yOA;

	[CompilerGenerated]
	private bool _0024YOA;

	[CompilerGenerated]
	private DateTime _0024zOA;

	[CompilerGenerated]
	private int _0024ZOA;

	[CompilerGenerated]
	private DateTime _0024apA;

	public Dictionary<int, SBSectCityInfo> CityInfos = new Dictionary<int, SBSectCityInfo>();

	[CompilerGenerated]
	private bool _0024ApA;

	public Dictionary<int, int> FormationCharacters = new Dictionary<int, int>();

	[CompilerGenerated]
	private SBSectDefenceInfo _0024bpA;

	[CompilerGenerated]
	private bool _0024BpA;

	[CompilerGenerated]
	private int _0024cpA;

	[CompilerGenerated]
	private int _0024CpA;

	[CompilerGenerated]
	private int _0024dpA;

	[CompilerGenerated]
	private int _0024DpA;

	public Dictionary<string, int> RepeatMatchIgnore = new Dictionary<string, int>();

	public Dictionary<string, int> RepeatBattleIgnore = new Dictionary<string, int>();

	[CompilerGenerated]
	private int _0024epA;

	[CompilerGenerated]
	private DateTime _0024EpA;

	[CompilerGenerated]
	private SBSectChallengeInfo _0024fpA;

	public SBSectHuanShouSeasonInfo HuanShouSeasonInfo = new SBSectHuanShouSeasonInfo();

	public List<ulong> ReportIds = new List<ulong>();

	[CompilerGenerated]
	private DateTime _0024FpA;

	[CompilerGenerated]
	private int _0024gpA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024yOA;
		}
		[CompilerGenerated]
		set
		{
			_0024yOA = value;
		}
	}

	public bool IsJoinSeason
	{
		[CompilerGenerated]
		get
		{
			return _0024YOA;
		}
		[CompilerGenerated]
		set
		{
			_0024YOA = value;
		}
	}

	public DateTime JoinSeasonDate
	{
		[CompilerGenerated]
		get
		{
			return _0024zOA;
		}
		[CompilerGenerated]
		set
		{
			_0024zOA = value;
		}
	}

	public int CurChallengeNum
	{
		[CompilerGenerated]
		get
		{
			return _0024ZOA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZOA = value;
		}
	}

	public DateTime ChallengeRestoreDay
	{
		[CompilerGenerated]
		get
		{
			return _0024apA;
		}
		[CompilerGenerated]
		set
		{
			_0024apA = value;
		}
	}

	public bool HasGotDefenceReward
	{
		[CompilerGenerated]
		get
		{
			return _0024ApA;
		}
		[CompilerGenerated]
		set
		{
			_0024ApA = value;
		}
	}

	public SBSectDefenceInfo DefenceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024bpA;
		}
		[CompilerGenerated]
		set
		{
			_0024bpA = value;
		}
	}

	public bool FirstMatch
	{
		[CompilerGenerated]
		get
		{
			return _0024BpA;
		}
		[CompilerGenerated]
		set
		{
			_0024BpA = value;
		}
	}

	public int ForceReachMatchRobotNum
	{
		[CompilerGenerated]
		get
		{
			return _0024cpA;
		}
		[CompilerGenerated]
		set
		{
			_0024cpA = value;
		}
	}

	public int ForceBattleFailRobotNum
	{
		[CompilerGenerated]
		get
		{
			return _0024CpA;
		}
		[CompilerGenerated]
		set
		{
			_0024CpA = value;
		}
	}

	public int BattleFailForceRange
	{
		[CompilerGenerated]
		get
		{
			return _0024dpA;
		}
		[CompilerGenerated]
		set
		{
			_0024dpA = value;
		}
	}

	public int BattleFailNumOfForceRange
	{
		[CompilerGenerated]
		get
		{
			return _0024DpA;
		}
		[CompilerGenerated]
		set
		{
			_0024DpA = value;
		}
	}

	public int GiveUpChallengeNum
	{
		[CompilerGenerated]
		get
		{
			return _0024epA;
		}
		[CompilerGenerated]
		set
		{
			_0024epA = value;
		}
	}

	public DateTime ChallengeCoolDownEnd
	{
		[CompilerGenerated]
		get
		{
			return _0024EpA;
		}
		[CompilerGenerated]
		set
		{
			_0024EpA = value;
		}
	}

	public SBSectChallengeInfo ChallengeInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024fpA;
		}
		[CompilerGenerated]
		set
		{
			_0024fpA = value;
		}
	}

	public DateTime LastReportUpdateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024FpA;
		}
		[CompilerGenerated]
		set
		{
			_0024FpA = value;
		}
	}

	public int ReportTodaySharedNum
	{
		[CompilerGenerated]
		get
		{
			return _0024gpA;
		}
		[CompilerGenerated]
		set
		{
			_0024gpA = value;
		}
	}

	public static SBSectSeasonInfo _0024hlb(int _1)
	{
		return new SBSectSeasonInfo
		{
			SeasonId = _1,
			FirstMatch = true,
			ChallengeCoolDownEnd = DateTime.MinValue
		};
	}
}
