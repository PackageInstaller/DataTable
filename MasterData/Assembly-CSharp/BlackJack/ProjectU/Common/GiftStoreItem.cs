using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GiftStoreItem
{
	[CompilerGenerated]
	private int _0024NHA;

	[CompilerGenerated]
	private int _0024oHA;

	[CompilerGenerated]
	private int _0024OHA;

	[CompilerGenerated]
	private DateTime _0024pHA;

	public DateTime LastSendPeriodGiftMailTime = DateTime.MinValue;

	public long BoughtSaleStartTime;

	[CompilerGenerated]
	private int _0024PHA;

	[CompilerGenerated]
	private DateTime _0024qHA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024NHA;
		}
		[CompilerGenerated]
		set
		{
			_0024NHA = value;
		}
	}

	public int BoughtNum
	{
		[CompilerGenerated]
		get
		{
			return _0024oHA;
		}
		[CompilerGenerated]
		set
		{
			_0024oHA = value;
		}
	}

	public int AccumulateBoughtNum
	{
		[CompilerGenerated]
		get
		{
			return _0024OHA;
		}
		[CompilerGenerated]
		set
		{
			_0024OHA = value;
		}
	}

	public DateTime NextRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024pHA;
		}
		[CompilerGenerated]
		set
		{
			_0024pHA = value;
		}
	}

	public int BoughtBattlePassId
	{
		[CompilerGenerated]
		get
		{
			return _0024PHA;
		}
		[CompilerGenerated]
		set
		{
			_0024PHA = value;
		}
	}

	public DateTime BoughtTime
	{
		[CompilerGenerated]
		get
		{
			return _0024qHA;
		}
		[CompilerGenerated]
		set
		{
			_0024qHA = value;
		}
	}

	public GiftStoreItem _0024mjb()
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
