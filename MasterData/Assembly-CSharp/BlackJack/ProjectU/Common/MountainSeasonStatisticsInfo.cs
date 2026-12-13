using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class MountainSeasonStatisticsInfo
{
	[CompilerGenerated]
	private int _0024lKA;

	[CompilerGenerated]
	private int _0024LKA;

	[CompilerGenerated]
	private int _0024mKA;

	[CompilerGenerated]
	private int _0024MKA;

	[CompilerGenerated]
	private int _0024nKA;

	public List<BagItem> GotRewards = new List<BagItem>();

	public List<ItemInfo> BeforeExchangeItems = new List<ItemInfo>();

	public List<BagItem> AfterExchangeItems = new List<BagItem>();

	public int CharDeadTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024lKA;
		}
		[CompilerGenerated]
		set
		{
			_0024lKA = value;
		}
	}

	public int ManualBattleTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024LKA;
		}
		[CompilerGenerated]
		set
		{
			_0024LKA = value;
		}
	}

	public int KillEnemyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024mKA;
		}
		[CompilerGenerated]
		set
		{
			_0024mKA = value;
		}
	}

	public int ArtifactKinds
	{
		[CompilerGenerated]
		get
		{
			return _0024MKA;
		}
		[CompilerGenerated]
		set
		{
			_0024MKA = value;
		}
	}

	public int ShopBuyTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024nKA;
		}
		[CompilerGenerated]
		set
		{
			_0024nKA = value;
		}
	}
}
