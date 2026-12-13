using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerSingleGameInfo
{
	[CompilerGenerated]
	private int _0024zdA;

	[CompilerGenerated]
	private int _0024ZdA;

	[CompilerGenerated]
	private int _0024aDA;

	[CompilerGenerated]
	private ClimbTowerEventInfo _0024ADA;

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
	private int _0024bDA;

	public List<int> UsedLimitators = new List<int>();

	[CompilerGenerated]
	private int _0024BDA;

	public int TowerId
	{
		[CompilerGenerated]
		get
		{
			return _0024zdA;
		}
		[CompilerGenerated]
		set
		{
			_0024zdA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024ZdA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZdA = value;
		}
	}

	public int CurrWayPointId
	{
		[CompilerGenerated]
		get
		{
			return _0024aDA;
		}
		[CompilerGenerated]
		set
		{
			_0024aDA = value;
		}
	}

	public ClimbTowerEventInfo CurrEventInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ADA;
		}
		[CompilerGenerated]
		set
		{
			_0024ADA = value;
		}
	}

	public int BattleCount
	{
		[CompilerGenerated]
		get
		{
			return _0024bDA;
		}
		[CompilerGenerated]
		set
		{
			_0024bDA = value;
		}
	}

	public int TreasureCardDropRefreshCount
	{
		[CompilerGenerated]
		get
		{
			return _0024BDA;
		}
		[CompilerGenerated]
		set
		{
			_0024BDA = value;
		}
	}
}
