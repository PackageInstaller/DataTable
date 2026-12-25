using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaPlayerInfo
{
	[CompilerGenerated]
	private bool _0024hY;

	[CompilerGenerated]
	private bool _0024HY;

	[CompilerGenerated]
	private List<ArenaPlayerSimpleInfo> _0024iY;

	[CompilerGenerated]
	private int _0024IY;

	[CompilerGenerated]
	private List<int> _0024jY;

	[CompilerGenerated]
	private ArenaPlayerSimpleInfo _0024JY;

	[CompilerGenerated]
	private ulong _0024kY;

	[CompilerGenerated]
	private int _0024KY;

	[CompilerGenerated]
	private int _0024lY;

	public List<ArenaPlayerCharActionInfo> AttackCharActionInfos = new List<ArenaPlayerCharActionInfo>();

	[CompilerGenerated]
	private int _0024LY;

	[CompilerGenerated]
	private ushort _0024mY;

	[CompilerGenerated]
	private int _0024MY;

	[CompilerGenerated]
	private int _0024nY;

	[CompilerGenerated]
	private int _0024NY;

	[CompilerGenerated]
	private int _0024oY;

	[CompilerGenerated]
	private DateTime _0024OY;

	[CompilerGenerated]
	private int _0024pY;

	[CompilerGenerated]
	private int _0024PY;

	[CompilerGenerated]
	private int _0024qY;

	[CompilerGenerated]
	private int _0024QY;

	[CompilerGenerated]
	private bool _0024rY;

	[CompilerGenerated]
	private int _0024RY;

	[CompilerGenerated]
	private int _0024sY;

	public List<int> RewardReceivedLevel = new List<int>();

	[CompilerGenerated]
	private int _0024SY;

	public List<int> OwnBattleMapIds = new List<int>();

	public List<int> NextLevelRewardBattleMapIds = new List<int>();

	[CompilerGenerated]
	private int _0024tY;

	[CompilerGenerated]
	private int _0024TY;

	public List<int> CompletedAchievementIds = new List<int>();

	public Dictionary<int, int> DefendMapId2SuccessTimes = new Dictionary<int, int>();

	public List<int> DefendAchievementReceivedIds = new List<int>();

	public Dictionary<int, ArenaDefensiveInfo> BattleMap2Defensive = new Dictionary<int, ArenaDefensiveInfo>();

	[CompilerGenerated]
	private int _0024uY;

	public bool IsInitialized
	{
		[CompilerGenerated]
		get
		{
			return _0024hY;
		}
		[CompilerGenerated]
		set
		{
			_0024hY = value;
		}
	}

	public bool IsFirstRobotCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024HY;
		}
		[CompilerGenerated]
		set
		{
			_0024HY = value;
		}
	}

	public List<ArenaPlayerSimpleInfo> Opponents
	{
		[CompilerGenerated]
		get
		{
			return _0024iY;
		}
		[CompilerGenerated]
		set
		{
			_0024iY = value;
		}
	}

	public int VictoryPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024IY;
		}
		[CompilerGenerated]
		set
		{
			_0024IY = value;
		}
	}

	public List<int> ReceivedVictoryPointsRewardIndexes
	{
		[CompilerGenerated]
		get
		{
			return _0024jY;
		}
		[CompilerGenerated]
		set
		{
			_0024jY = value;
		}
	}

	public ArenaPlayerSimpleInfo RevengeOpponent
	{
		[CompilerGenerated]
		get
		{
			return _0024JY;
		}
		[CompilerGenerated]
		set
		{
			_0024JY = value;
		}
	}

	public ulong RevengeBattleReportInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024kY;
		}
		[CompilerGenerated]
		set
		{
			_0024kY = value;
		}
	}

	public int MineRank
	{
		[CompilerGenerated]
		get
		{
			return _0024KY;
		}
		[CompilerGenerated]
		set
		{
			_0024KY = value;
		}
	}

	public int ConsecutiveVictoryTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024lY;
		}
		[CompilerGenerated]
		set
		{
			_0024lY = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024LY;
		}
		[CompilerGenerated]
		set
		{
			_0024LY = value;
		}
	}

	public ushort Points
	{
		[CompilerGenerated]
		get
		{
			return _0024mY;
		}
		[CompilerGenerated]
		set
		{
			_0024mY = value;
		}
	}

	public int TicketCount
	{
		[CompilerGenerated]
		get
		{
			return _0024MY;
		}
		[CompilerGenerated]
		set
		{
			_0024MY = value;
		}
	}

	public int ManualFlushOpponentTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024nY;
		}
		[CompilerGenerated]
		set
		{
			_0024nY = value;
		}
	}

	public int BoughtTicketTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024NY;
		}
		[CompilerGenerated]
		set
		{
			_0024NY = value;
		}
	}

	public int SharedBattleRecordTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024oY;
		}
		[CompilerGenerated]
		set
		{
			_0024oY = value;
		}
	}

	public DateTime NextFlushOpponentTime
	{
		[CompilerGenerated]
		get
		{
			return _0024OY;
		}
		[CompilerGenerated]
		set
		{
			_0024OY = value;
		}
	}

	public int TodaySweepCount
	{
		[CompilerGenerated]
		get
		{
			return _0024pY;
		}
		[CompilerGenerated]
		set
		{
			_0024pY = value;
		}
	}

	public int ThisWeekTotalBattleTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024PY;
		}
		[CompilerGenerated]
		set
		{
			_0024PY = value;
		}
	}

	public int ThisWeekVictoryTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024qY;
		}
		[CompilerGenerated]
		set
		{
			_0024qY = value;
		}
	}

	public int Season
	{
		[CompilerGenerated]
		get
		{
			return _0024QY;
		}
		[CompilerGenerated]
		set
		{
			_0024QY = value;
		}
	}

	public bool IsRoundRobin
	{
		[CompilerGenerated]
		get
		{
			return _0024rY;
		}
		[CompilerGenerated]
		set
		{
			_0024rY = value;
		}
	}

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024RY;
		}
		[CompilerGenerated]
		set
		{
			_0024RY = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024sY;
		}
		[CompilerGenerated]
		set
		{
			_0024sY = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024SY;
		}
		[CompilerGenerated]
		set
		{
			_0024SY = value;
		}
	}

	public int CurDefensiveBattleMapId
	{
		[CompilerGenerated]
		get
		{
			return _0024tY;
		}
		[CompilerGenerated]
		set
		{
			_0024tY = value;
		}
	}

	public int BetCoin
	{
		[CompilerGenerated]
		get
		{
			return _0024TY;
		}
		[CompilerGenerated]
		set
		{
			_0024TY = value;
		}
	}

	public int DefendExp
	{
		[CompilerGenerated]
		get
		{
			return _0024uY;
		}
		[CompilerGenerated]
		set
		{
			_0024uY = value;
		}
	}

	public ArenaPlayerInfo()
	{
		IsInitialized = false;
		Level = 1;
		Season = 0;
		Round = -1;
		Opponents = new List<ArenaPlayerSimpleInfo>();
		ReceivedVictoryPointsRewardIndexes = new List<int>();
	}
}
