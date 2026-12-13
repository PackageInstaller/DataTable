using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateResidentShopInfo
{
	[CompilerGenerated]
	private int _0024RtA;

	[CompilerGenerated]
	private int _0024stA;

	public List<TearlessGateStoreItem> StoreItems = new List<TearlessGateStoreItem>();

	public int RefreshNum
	{
		[CompilerGenerated]
		get
		{
			return _0024RtA;
		}
		[CompilerGenerated]
		set
		{
			_0024RtA = value;
		}
	}

	public int RandomRuleId
	{
		[CompilerGenerated]
		get
		{
			return _0024stA;
		}
		[CompilerGenerated]
		set
		{
			_0024stA = value;
		}
	}
}
