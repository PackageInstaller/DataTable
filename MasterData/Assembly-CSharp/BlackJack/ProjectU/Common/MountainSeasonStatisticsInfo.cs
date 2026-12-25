using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class MountainSeasonStatisticsInfo
{
	[CompilerGenerated]
	private int _0024elA;

	[CompilerGenerated]
	private int _0024ElA;

	[CompilerGenerated]
	private int _0024flA;

	[CompilerGenerated]
	private int _0024FlA;

	[CompilerGenerated]
	private int _0024glA;

	public List<BagItem> GotRewards = new List<BagItem>();

	public List<ItemInfo> BeforeExchangeItems = new List<ItemInfo>();

	public List<BagItem> AfterExchangeItems = new List<BagItem>();

	public int CharDeadTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024elA;
		}
		[CompilerGenerated]
		set
		{
			_0024elA = value;
		}
	}

	public int ManualBattleTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024ElA;
		}
		[CompilerGenerated]
		set
		{
			_0024ElA = value;
		}
	}

	public int KillEnemyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024flA;
		}
		[CompilerGenerated]
		set
		{
			_0024flA = value;
		}
	}

	public int ArtifactKinds
	{
		[CompilerGenerated]
		get
		{
			return _0024FlA;
		}
		[CompilerGenerated]
		set
		{
			_0024FlA = value;
		}
	}

	public int ShopBuyTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024glA;
		}
		[CompilerGenerated]
		set
		{
			_0024glA = value;
		}
	}
}
