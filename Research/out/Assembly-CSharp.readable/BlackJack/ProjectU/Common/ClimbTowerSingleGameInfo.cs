using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerSingleGameInfo
{
	[CompilerGenerated]
	private int _0024uDA;

	[CompilerGenerated]
	private int _0024UDA;

	[CompilerGenerated]
	private int _0024vDA;

	[CompilerGenerated]
	private ClimbTowerEventInfo _0024VDA;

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
	private int _0024wDA;

	public List<int> UsedLimitators = new List<int>();

	[CompilerGenerated]
	private int _0024WDA;

	public int TowerId
	{
		[CompilerGenerated]
		get
		{
			return _0024uDA;
		}
		[CompilerGenerated]
		set
		{
			_0024uDA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024UDA;
		}
		[CompilerGenerated]
		set
		{
			_0024UDA = value;
		}
	}

	public int CurrWayPointId
	{
		[CompilerGenerated]
		get
		{
			return _0024vDA;
		}
		[CompilerGenerated]
		set
		{
			_0024vDA = value;
		}
	}

	public ClimbTowerEventInfo CurrEventInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024VDA;
		}
		[CompilerGenerated]
		set
		{
			_0024VDA = value;
		}
	}

	public int BattleCount
	{
		[CompilerGenerated]
		get
		{
			return _0024wDA;
		}
		[CompilerGenerated]
		set
		{
			_0024wDA = value;
		}
	}

	public int TreasureCardDropRefreshCount
	{
		[CompilerGenerated]
		get
		{
			return _0024WDA;
		}
		[CompilerGenerated]
		set
		{
			_0024WDA = value;
		}
	}
}
