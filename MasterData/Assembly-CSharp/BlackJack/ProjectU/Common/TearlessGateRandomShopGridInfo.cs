using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateRandomShopGridInfo : TearlessGateGridInfo
{
	[CompilerGenerated]
	private int _0024uuA;

	[CompilerGenerated]
	private List<TearlessGateStoreItem> _0024UuA;

	public int RandomRuleId
	{
		[CompilerGenerated]
		get
		{
			return _0024uuA;
		}
		[CompilerGenerated]
		set
		{
			_0024uuA = value;
		}
	}

	public List<TearlessGateStoreItem> StoreItems
	{
		[CompilerGenerated]
		get
		{
			return _0024UuA;
		}
		[CompilerGenerated]
		set
		{
			_0024UuA = value;
		}
	}

	public TearlessGateRandomShopGridInfo()
	{
		RandomRuleId = 0;
		StoreItems = new List<TearlessGateStoreItem>();
	}
}
