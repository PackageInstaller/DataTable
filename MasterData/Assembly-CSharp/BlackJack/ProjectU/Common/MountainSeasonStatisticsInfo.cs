using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class MountainSeasonStatisticsInfo
{
	[CompilerGenerated]
	private int _0024AkA;

	[CompilerGenerated]
	private int _0024bkA;

	[CompilerGenerated]
	private int _0024BkA;

	[CompilerGenerated]
	private int _0024ckA;

	[CompilerGenerated]
	private int _0024CkA;

	public List<BagItem> GotRewards = new List<BagItem>();

	public List<ItemInfo> BeforeExchangeItems = new List<ItemInfo>();

	public List<BagItem> AfterExchangeItems = new List<BagItem>();

	public int CharDeadTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024AkA;
		}
		[CompilerGenerated]
		set
		{
			_0024AkA = value;
		}
	}

	public int ManualBattleTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024bkA;
		}
		[CompilerGenerated]
		set
		{
			_0024bkA = value;
		}
	}

	public int KillEnemyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024BkA;
		}
		[CompilerGenerated]
		set
		{
			_0024BkA = value;
		}
	}

	public int ArtifactKinds
	{
		[CompilerGenerated]
		get
		{
			return _0024ckA;
		}
		[CompilerGenerated]
		set
		{
			_0024ckA = value;
		}
	}

	public int ShopBuyTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024CkA;
		}
		[CompilerGenerated]
		set
		{
			_0024CkA = value;
		}
	}
}
