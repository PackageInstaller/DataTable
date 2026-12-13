using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaPlayerInfo
{
	[CompilerGenerated]
	private bool _0024Ny;

	[CompilerGenerated]
	private bool _0024oy;

	[CompilerGenerated]
	private List<ArenaPlayerSimpleInfo> _0024Oy;

	[CompilerGenerated]
	private int _0024py;

	[CompilerGenerated]
	private List<int> _0024Py;

	[CompilerGenerated]
	private ArenaPlayerSimpleInfo _0024qy;

	[CompilerGenerated]
	private ulong _0024Qy;

	[CompilerGenerated]
	private int _0024ry;

	[CompilerGenerated]
	private int _0024Ry;

	public List<ArenaPlayerCharActionInfo> AttackCharActionInfos = new List<ArenaPlayerCharActionInfo>();

	[CompilerGenerated]
	private int _0024sy;

	[CompilerGenerated]
	private ushort _0024Sy;

	[CompilerGenerated]
	private int _0024ty;

	[CompilerGenerated]
	private int _0024Ty;

	[CompilerGenerated]
	private int _0024uy;

	[CompilerGenerated]
	private int _0024Uy;

	[CompilerGenerated]
	private DateTime _0024vy;

	[CompilerGenerated]
	private int _0024Vy;

	[CompilerGenerated]
	private int _0024wy;

	[CompilerGenerated]
	private int _0024Wy;

	[CompilerGenerated]
	private int _0024xy;

	[CompilerGenerated]
	private bool _0024Xy;

	[CompilerGenerated]
	private int _0024yy;

	[CompilerGenerated]
	private int _0024Yy;

	public List<int> RewardReceivedLevel = new List<int>();

	[CompilerGenerated]
	private int _0024zy;

	public List<int> OwnBattleMapIds = new List<int>();

	public List<int> NextLevelRewardBattleMapIds = new List<int>();

	[CompilerGenerated]
	private int _0024Zy;

	[CompilerGenerated]
	private int _0024aY;

	public List<int> CompletedAchievementIds = new List<int>();

	public Dictionary<int, int> DefendMapId2SuccessTimes = new Dictionary<int, int>();

	public List<int> DefendAchievementReceivedIds = new List<int>();

	public Dictionary<int, ArenaDefensiveInfo> BattleMap2Defensive = new Dictionary<int, ArenaDefensiveInfo>();

	[CompilerGenerated]
	private int _0024AY;

	public bool IsInitialized
	{
		[CompilerGenerated]
		get
		{
			return _0024Ny;
		}
		[CompilerGenerated]
		set
		{
			_0024Ny = value;
		}
	}

	public bool IsFirstRobotCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024oy;
		}
		[CompilerGenerated]
		set
		{
			_0024oy = value;
		}
	}

	public List<ArenaPlayerSimpleInfo> Opponents
	{
		[CompilerGenerated]
		get
		{
			return _0024Oy;
		}
		[CompilerGenerated]
		set
		{
			_0024Oy = value;
		}
	}

	public int VictoryPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024py;
		}
		[CompilerGenerated]
		set
		{
			_0024py = value;
		}
	}

	public List<int> ReceivedVictoryPointsRewardIndexes
	{
		[CompilerGenerated]
		get
		{
			return _0024Py;
		}
		[CompilerGenerated]
		set
		{
			_0024Py = value;
		}
	}

	public ArenaPlayerSimpleInfo RevengeOpponent
	{
		[CompilerGenerated]
		get
		{
			return _0024qy;
		}
		[CompilerGenerated]
		set
		{
			_0024qy = value;
		}
	}

	public ulong RevengeBattleReportInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024Qy;
		}
		[CompilerGenerated]
		set
		{
			_0024Qy = value;
		}
	}

	public int MineRank
	{
		[CompilerGenerated]
		get
		{
			return _0024ry;
		}
		[CompilerGenerated]
		set
		{
			_0024ry = value;
		}
	}

	public int ConsecutiveVictoryTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024Ry;
		}
		[CompilerGenerated]
		set
		{
			_0024Ry = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024sy;
		}
		[CompilerGenerated]
		set
		{
			_0024sy = value;
		}
	}

	public ushort Points
	{
		[CompilerGenerated]
		get
		{
			return _0024Sy;
		}
		[CompilerGenerated]
		set
		{
			_0024Sy = value;
		}
	}

	public int TicketCount
	{
		[CompilerGenerated]
		get
		{
			return _0024ty;
		}
		[CompilerGenerated]
		set
		{
			_0024ty = value;
		}
	}

	public int ManualFlushOpponentTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024Ty;
		}
		[CompilerGenerated]
		set
		{
			_0024Ty = value;
		}
	}

	public int BoughtTicketTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024uy;
		}
		[CompilerGenerated]
		set
		{
			_0024uy = value;
		}
	}

	public int SharedBattleRecordTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024Uy;
		}
		[CompilerGenerated]
		set
		{
			_0024Uy = value;
		}
	}

	public DateTime NextFlushOpponentTime
	{
		[CompilerGenerated]
		get
		{
			return _0024vy;
		}
		[CompilerGenerated]
		set
		{
			_0024vy = value;
		}
	}

	public int TodaySweepCount
	{
		[CompilerGenerated]
		get
		{
			return _0024Vy;
		}
		[CompilerGenerated]
		set
		{
			_0024Vy = value;
		}
	}

	public int ThisWeekTotalBattleTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024wy;
		}
		[CompilerGenerated]
		set
		{
			_0024wy = value;
		}
	}

	public int ThisWeekVictoryTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024Wy;
		}
		[CompilerGenerated]
		set
		{
			_0024Wy = value;
		}
	}

	public int Season
	{
		[CompilerGenerated]
		get
		{
			return _0024xy;
		}
		[CompilerGenerated]
		set
		{
			_0024xy = value;
		}
	}

	public bool IsRoundRobin
	{
		[CompilerGenerated]
		get
		{
			return _0024Xy;
		}
		[CompilerGenerated]
		set
		{
			_0024Xy = value;
		}
	}

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024yy;
		}
		[CompilerGenerated]
		set
		{
			_0024yy = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024Yy;
		}
		[CompilerGenerated]
		set
		{
			_0024Yy = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024zy;
		}
		[CompilerGenerated]
		set
		{
			_0024zy = value;
		}
	}

	public int CurDefensiveBattleMapId
	{
		[CompilerGenerated]
		get
		{
			return _0024Zy;
		}
		[CompilerGenerated]
		set
		{
			_0024Zy = value;
		}
	}

	public int BetCoin
	{
		[CompilerGenerated]
		get
		{
			return _0024aY;
		}
		[CompilerGenerated]
		set
		{
			_0024aY = value;
		}
	}

	public int DefendExp
	{
		[CompilerGenerated]
		get
		{
			return _0024AY;
		}
		[CompilerGenerated]
		set
		{
			_0024AY = value;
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
