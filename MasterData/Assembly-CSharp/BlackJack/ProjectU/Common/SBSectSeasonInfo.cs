using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectSeasonInfo
{
	[CompilerGenerated]
	private int _0024IPA;

	[CompilerGenerated]
	private bool _0024jPA;

	[CompilerGenerated]
	private DateTime _0024JPA;

	[CompilerGenerated]
	private int _0024kPA;

	[CompilerGenerated]
	private DateTime _0024KPA;

	public Dictionary<int, SBSectCityInfo> CityInfos = new Dictionary<int, SBSectCityInfo>();

	[CompilerGenerated]
	private bool _0024lPA;

	public Dictionary<int, int> FormationCharacters = new Dictionary<int, int>();

	[CompilerGenerated]
	private SBSectDefenceInfo _0024LPA;

	[CompilerGenerated]
	private bool _0024mPA;

	[CompilerGenerated]
	private int _0024MPA;

	[CompilerGenerated]
	private int _0024nPA;

	[CompilerGenerated]
	private int _0024NPA;

	[CompilerGenerated]
	private int _0024oPA;

	public Dictionary<string, int> RepeatMatchIgnore = new Dictionary<string, int>();

	public Dictionary<string, int> RepeatBattleIgnore = new Dictionary<string, int>();

	[CompilerGenerated]
	private int _0024OPA;

	[CompilerGenerated]
	private DateTime _0024pPA;

	[CompilerGenerated]
	private SBSectChallengeInfo _0024PPA;

	public SBSectHuanShouSeasonInfo HuanShouSeasonInfo = new SBSectHuanShouSeasonInfo();

	public List<ulong> ReportIds = new List<ulong>();

	[CompilerGenerated]
	private DateTime _0024qPA;

	[CompilerGenerated]
	private int _0024QPA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024IPA;
		}
		[CompilerGenerated]
		set
		{
			_0024IPA = value;
		}
	}

	public bool IsJoinSeason
	{
		[CompilerGenerated]
		get
		{
			return _0024jPA;
		}
		[CompilerGenerated]
		set
		{
			_0024jPA = value;
		}
	}

	public DateTime JoinSeasonDate
	{
		[CompilerGenerated]
		get
		{
			return _0024JPA;
		}
		[CompilerGenerated]
		set
		{
			_0024JPA = value;
		}
	}

	public int CurChallengeNum
	{
		[CompilerGenerated]
		get
		{
			return _0024kPA;
		}
		[CompilerGenerated]
		set
		{
			_0024kPA = value;
		}
	}

	public DateTime ChallengeRestoreDay
	{
		[CompilerGenerated]
		get
		{
			return _0024KPA;
		}
		[CompilerGenerated]
		set
		{
			_0024KPA = value;
		}
	}

	public bool HasGotDefenceReward
	{
		[CompilerGenerated]
		get
		{
			return _0024lPA;
		}
		[CompilerGenerated]
		set
		{
			_0024lPA = value;
		}
	}

	public SBSectDefenceInfo DefenceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024LPA;
		}
		[CompilerGenerated]
		set
		{
			_0024LPA = value;
		}
	}

	public bool FirstMatch
	{
		[CompilerGenerated]
		get
		{
			return _0024mPA;
		}
		[CompilerGenerated]
		set
		{
			_0024mPA = value;
		}
	}

	public int ForceReachMatchRobotNum
	{
		[CompilerGenerated]
		get
		{
			return _0024MPA;
		}
		[CompilerGenerated]
		set
		{
			_0024MPA = value;
		}
	}

	public int ForceBattleFailRobotNum
	{
		[CompilerGenerated]
		get
		{
			return _0024nPA;
		}
		[CompilerGenerated]
		set
		{
			_0024nPA = value;
		}
	}

	public int BattleFailForceRange
	{
		[CompilerGenerated]
		get
		{
			return _0024NPA;
		}
		[CompilerGenerated]
		set
		{
			_0024NPA = value;
		}
	}

	public int BattleFailNumOfForceRange
	{
		[CompilerGenerated]
		get
		{
			return _0024oPA;
		}
		[CompilerGenerated]
		set
		{
			_0024oPA = value;
		}
	}

	public int GiveUpChallengeNum
	{
		[CompilerGenerated]
		get
		{
			return _0024OPA;
		}
		[CompilerGenerated]
		set
		{
			_0024OPA = value;
		}
	}

	public DateTime ChallengeCoolDownEnd
	{
		[CompilerGenerated]
		get
		{
			return _0024pPA;
		}
		[CompilerGenerated]
		set
		{
			_0024pPA = value;
		}
	}

	public SBSectChallengeInfo ChallengeInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024PPA;
		}
		[CompilerGenerated]
		set
		{
			_0024PPA = value;
		}
	}

	public DateTime LastReportUpdateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024qPA;
		}
		[CompilerGenerated]
		set
		{
			_0024qPA = value;
		}
	}

	public int ReportTodaySharedNum
	{
		[CompilerGenerated]
		get
		{
			return _0024QPA;
		}
		[CompilerGenerated]
		set
		{
			_0024QPA = value;
		}
	}

	public static SBSectSeasonInfo _0024Klb(int _1)
	{
		return new SBSectSeasonInfo
		{
			SeasonId = _1,
			FirstMatch = true,
			ChallengeCoolDownEnd = DateTime.MinValue
		};
	}
}
