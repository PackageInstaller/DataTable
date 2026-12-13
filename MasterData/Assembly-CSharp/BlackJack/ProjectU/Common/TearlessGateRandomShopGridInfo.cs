using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateRandomShopGridInfo : TearlessGateGridInfo
{
	[CompilerGenerated]
	private int _0024QtA;

	[CompilerGenerated]
	private List<TearlessGateStoreItem> _0024rtA;

	public int RandomRuleId
	{
		[CompilerGenerated]
		get
		{
			return _0024QtA;
		}
		[CompilerGenerated]
		set
		{
			_0024QtA = value;
		}
	}

	public List<TearlessGateStoreItem> StoreItems
	{
		[CompilerGenerated]
		get
		{
			return _0024rtA;
		}
		[CompilerGenerated]
		set
		{
			_0024rtA = value;
		}
	}

	public TearlessGateRandomShopGridInfo()
	{
		RandomRuleId = 0;
		StoreItems = new List<TearlessGateStoreItem>();
	}
}
