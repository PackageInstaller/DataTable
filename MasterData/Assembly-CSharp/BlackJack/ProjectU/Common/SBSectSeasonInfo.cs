using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectSeasonInfo
{
	[CompilerGenerated]
	private int _0024BqA;

	[CompilerGenerated]
	private bool _0024cqA;

	[CompilerGenerated]
	private DateTime _0024CqA;

	[CompilerGenerated]
	private int _0024dqA;

	[CompilerGenerated]
	private DateTime _0024DqA;

	public Dictionary<int, SBSectCityInfo> CityInfos = new Dictionary<int, SBSectCityInfo>();

	[CompilerGenerated]
	private bool _0024eqA;

	public Dictionary<int, int> FormationCharacters = new Dictionary<int, int>();

	[CompilerGenerated]
	private SBSectDefenceInfo _0024EqA;

	[CompilerGenerated]
	private bool _0024fqA;

	[CompilerGenerated]
	private int _0024FqA;

	[CompilerGenerated]
	private int _0024gqA;

	[CompilerGenerated]
	private int _0024GqA;

	[CompilerGenerated]
	private int _0024hqA;

	public Dictionary<string, int> RepeatMatchIgnore = new Dictionary<string, int>();

	public Dictionary<string, int> RepeatBattleIgnore = new Dictionary<string, int>();

	[CompilerGenerated]
	private int _0024HqA;

	[CompilerGenerated]
	private DateTime _0024iqA;

	[CompilerGenerated]
	private SBSectChallengeInfo _0024IqA;

	public SBSectHuanShouSeasonInfo HuanShouSeasonInfo = new SBSectHuanShouSeasonInfo();

	public List<ulong> ReportIds = new List<ulong>();

	[CompilerGenerated]
	private DateTime _0024jqA;

	[CompilerGenerated]
	private int _0024JqA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024BqA;
		}
		[CompilerGenerated]
		set
		{
			_0024BqA = value;
		}
	}

	public bool IsJoinSeason
	{
		[CompilerGenerated]
		get
		{
			return _0024cqA;
		}
		[CompilerGenerated]
		set
		{
			_0024cqA = value;
		}
	}

	public DateTime JoinSeasonDate
	{
		[CompilerGenerated]
		get
		{
			return _0024CqA;
		}
		[CompilerGenerated]
		set
		{
			_0024CqA = value;
		}
	}

	public int CurChallengeNum
	{
		[CompilerGenerated]
		get
		{
			return _0024dqA;
		}
		[CompilerGenerated]
		set
		{
			_0024dqA = value;
		}
	}

	public DateTime ChallengeRestoreDay
	{
		[CompilerGenerated]
		get
		{
			return _0024DqA;
		}
		[CompilerGenerated]
		set
		{
			_0024DqA = value;
		}
	}

	public bool HasGotDefenceReward
	{
		[CompilerGenerated]
		get
		{
			return _0024eqA;
		}
		[CompilerGenerated]
		set
		{
			_0024eqA = value;
		}
	}

	public SBSectDefenceInfo DefenceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024EqA;
		}
		[CompilerGenerated]
		set
		{
			_0024EqA = value;
		}
	}

	public bool FirstMatch
	{
		[CompilerGenerated]
		get
		{
			return _0024fqA;
		}
		[CompilerGenerated]
		set
		{
			_0024fqA = value;
		}
	}

	public int ForceReachMatchRobotNum
	{
		[CompilerGenerated]
		get
		{
			return _0024FqA;
		}
		[CompilerGenerated]
		set
		{
			_0024FqA = value;
		}
	}

	public int ForceBattleFailRobotNum
	{
		[CompilerGenerated]
		get
		{
			return _0024gqA;
		}
		[CompilerGenerated]
		set
		{
			_0024gqA = value;
		}
	}

	public int BattleFailForceRange
	{
		[CompilerGenerated]
		get
		{
			return _0024GqA;
		}
		[CompilerGenerated]
		set
		{
			_0024GqA = value;
		}
	}

	public int BattleFailNumOfForceRange
	{
		[CompilerGenerated]
		get
		{
			return _0024hqA;
		}
		[CompilerGenerated]
		set
		{
			_0024hqA = value;
		}
	}

	public int GiveUpChallengeNum
	{
		[CompilerGenerated]
		get
		{
			return _0024HqA;
		}
		[CompilerGenerated]
		set
		{
			_0024HqA = value;
		}
	}

	public DateTime ChallengeCoolDownEnd
	{
		[CompilerGenerated]
		get
		{
			return _0024iqA;
		}
		[CompilerGenerated]
		set
		{
			_0024iqA = value;
		}
	}

	public SBSectChallengeInfo ChallengeInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024IqA;
		}
		[CompilerGenerated]
		set
		{
			_0024IqA = value;
		}
	}

	public DateTime LastReportUpdateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024jqA;
		}
		[CompilerGenerated]
		set
		{
			_0024jqA = value;
		}
	}

	public int ReportTodaySharedNum
	{
		[CompilerGenerated]
		get
		{
			return _0024JqA;
		}
		[CompilerGenerated]
		set
		{
			_0024JqA = value;
		}
	}

	public static SBSectSeasonInfo _0024QLb(int p1)
	{
		return new SBSectSeasonInfo
		{
			SeasonId = p1,
			FirstMatch = true,
			ChallengeCoolDownEnd = DateTime.MinValue
		};
	}
}
