using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class RechargeBenefitLinkInfo
{
	[CompilerGenerated]
	private bool _0024qkA;

	[CompilerGenerated]
	private long _0024QkA;

	public List<ItemInfo> Rewards = new List<ItemInfo>();

	public bool IsCanGet
	{
		[CompilerGenerated]
		get
		{
			return _0024qkA;
		}
		[CompilerGenerated]
		set
		{
			_0024qkA = value;
		}
	}

	public long RechargeMoneyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024QkA;
		}
		[CompilerGenerated]
		set
		{
			_0024QkA = value;
		}
	}
}
