using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerSingleGameInfo
{
	[CompilerGenerated]
	private int _0024cDA;

	[CompilerGenerated]
	private int _0024CDA;

	[CompilerGenerated]
	private int _0024dDA;

	[CompilerGenerated]
	private ClimbTowerEventInfo _0024DDA;

	public List<int> FormationCharIds = new List<int>();

	public List<int> DeadCharIds = new List<int>();

	public List<ClimbTowerWayPointInitInfo> NextFloorWayPointInitInfos = new List<ClimbTowerWayPointInitInfo>();

	public List<ClimbTowerTreasureCardInfo> TreasureCardInfos = new List<ClimbTowerTreasureCardInfo>();

	public List<int> CompletedEventIds = new List<int>();

	public List<int> WayPointRoute = new List<int>();

	public Dictionary<CurrencyType, int> Currencies = new Dictionary<CurrencyType, int>();

	public Dictionary<int, int> DisplayItems = new Dictionary<int, int>();

	public List<int> NoDuplicateCompletedEventIds = new List<int>();

	[CompilerGenerated]
	private int _0024eDA;

	public List<int> UsedLimitators = new List<int>();

	[CompilerGenerated]
	private int _0024EDA;

	public int TowerId
	{
		[CompilerGenerated]
		get
		{
			return _0024cDA;
		}
		[CompilerGenerated]
		set
		{
			_0024cDA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024CDA;
		}
		[CompilerGenerated]
		set
		{
			_0024CDA = value;
		}
	}

	public int CurrWayPointId
	{
		[CompilerGenerated]
		get
		{
			return _0024dDA;
		}
		[CompilerGenerated]
		set
		{
			_0024dDA = value;
		}
	}

	public ClimbTowerEventInfo CurrEventInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024DDA;
		}
		[CompilerGenerated]
		set
		{
			_0024DDA = value;
		}
	}

	public int BattleCount
	{
		[CompilerGenerated]
		get
		{
			return _0024eDA;
		}
		[CompilerGenerated]
		set
		{
			_0024eDA = value;
		}
	}

	public int TreasureCardDropRefreshCount
	{
		[CompilerGenerated]
		get
		{
			return _0024EDA;
		}
		[CompilerGenerated]
		set
		{
			_0024EDA = value;
		}
	}
}
