using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateRandomShopGridInfo : TearlessGateGridInfo
{
	[CompilerGenerated]
	private int _0024buA;

	[CompilerGenerated]
	private List<TearlessGateStoreItem> _0024BuA;

	public int RandomRuleId
	{
		[CompilerGenerated]
		get
		{
			return _0024buA;
		}
		[CompilerGenerated]
		set
		{
			_0024buA = value;
		}
	}

	public List<TearlessGateStoreItem> StoreItems
	{
		[CompilerGenerated]
		get
		{
			return _0024BuA;
		}
		[CompilerGenerated]
		set
		{
			_0024BuA = value;
		}
	}

	public TearlessGateRandomShopGridInfo()
	{
		RandomRuleId = 0;
		StoreItems = new List<TearlessGateStoreItem>();
	}
}
