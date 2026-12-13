using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GiftStoreItem
{
	[CompilerGenerated]
	private int _0024ShA;

	[CompilerGenerated]
	private int _0024thA;

	[CompilerGenerated]
	private int _0024ThA;

	[CompilerGenerated]
	private DateTime _0024uhA;

	public DateTime LastSendPeriodGiftMailTime = DateTime.MinValue;

	public long BoughtSaleStartTime;

	[CompilerGenerated]
	private int _0024UhA;

	[CompilerGenerated]
	private DateTime _0024vhA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024ShA;
		}
		[CompilerGenerated]
		set
		{
			_0024ShA = value;
		}
	}

	public int BoughtNum
	{
		[CompilerGenerated]
		get
		{
			return _0024thA;
		}
		[CompilerGenerated]
		set
		{
			_0024thA = value;
		}
	}

	public int AccumulateBoughtNum
	{
		[CompilerGenerated]
		get
		{
			return _0024ThA;
		}
		[CompilerGenerated]
		set
		{
			_0024ThA = value;
		}
	}

	public DateTime NextRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024uhA;
		}
		[CompilerGenerated]
		set
		{
			_0024uhA = value;
		}
	}

	public int BoughtBattlePassId
	{
		[CompilerGenerated]
		get
		{
			return _0024UhA;
		}
		[CompilerGenerated]
		set
		{
			_0024UhA = value;
		}
	}

	public DateTime BoughtTime
	{
		[CompilerGenerated]
		get
		{
			return _0024vhA;
		}
		[CompilerGenerated]
		set
		{
			_0024vhA = value;
		}
	}

	public GiftStoreItem _0024DIb()
	{
		return new GiftStoreItem
		{
			Id = Id,
			BoughtNum = BoughtNum,
			AccumulateBoughtNum = AccumulateBoughtNum,
			NextRefreshTime = NextRefreshTime,
			LastSendPeriodGiftMailTime = LastSendPeriodGiftMailTime,
			BoughtSaleStartTime = BoughtSaleStartTime,
			BoughtBattlePassId = BoughtBattlePassId,
			BoughtTime = BoughtTime
		};
	}
}
