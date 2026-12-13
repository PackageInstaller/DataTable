using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GiftStoreItem
{
	[CompilerGenerated]
	private int _0024VhA;

	[CompilerGenerated]
	private int _0024whA;

	[CompilerGenerated]
	private int _0024WhA;

	[CompilerGenerated]
	private DateTime _0024xhA;

	public DateTime LastSendPeriodGiftMailTime = DateTime.MinValue;

	public long BoughtSaleStartTime;

	[CompilerGenerated]
	private int _0024XhA;

	[CompilerGenerated]
	private DateTime _0024yhA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024VhA;
		}
		[CompilerGenerated]
		set
		{
			_0024VhA = value;
		}
	}

	public int BoughtNum
	{
		[CompilerGenerated]
		get
		{
			return _0024whA;
		}
		[CompilerGenerated]
		set
		{
			_0024whA = value;
		}
	}

	public int AccumulateBoughtNum
	{
		[CompilerGenerated]
		get
		{
			return _0024WhA;
		}
		[CompilerGenerated]
		set
		{
			_0024WhA = value;
		}
	}

	public DateTime NextRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024xhA;
		}
		[CompilerGenerated]
		set
		{
			_0024xhA = value;
		}
	}

	public int BoughtBattlePassId
	{
		[CompilerGenerated]
		get
		{
			return _0024XhA;
		}
		[CompilerGenerated]
		set
		{
			_0024XhA = value;
		}
	}

	public DateTime BoughtTime
	{
		[CompilerGenerated]
		get
		{
			return _0024yhA;
		}
		[CompilerGenerated]
		set
		{
			_0024yhA = value;
		}
	}

	public GiftStoreItem _0024gIb()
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
