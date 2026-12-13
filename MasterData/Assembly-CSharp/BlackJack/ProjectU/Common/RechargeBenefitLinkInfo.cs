using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class RechargeBenefitLinkInfo
{
	[CompilerGenerated]
	private bool _0024AlA;

	[CompilerGenerated]
	private long _0024blA;

	public List<ItemInfo> Rewards = new List<ItemInfo>();

	public bool IsCanGet
	{
		[CompilerGenerated]
		get
		{
			return _0024AlA;
		}
		[CompilerGenerated]
		set
		{
			_0024AlA = value;
		}
	}

	public long RechargeMoneyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024blA;
		}
		[CompilerGenerated]
		set
		{
			_0024blA = value;
		}
	}
}
