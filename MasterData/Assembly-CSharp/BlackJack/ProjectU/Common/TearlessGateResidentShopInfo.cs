using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateResidentShopInfo
{
	[CompilerGenerated]
	private int _0024cuA;

	[CompilerGenerated]
	private int _0024CuA;

	public List<TearlessGateStoreItem> StoreItems = new List<TearlessGateStoreItem>();

	public int RefreshNum
	{
		[CompilerGenerated]
		get
		{
			return _0024cuA;
		}
		[CompilerGenerated]
		set
		{
			_0024cuA = value;
		}
	}

	public int RandomRuleId
	{
		[CompilerGenerated]
		get
		{
			return _0024CuA;
		}
		[CompilerGenerated]
		set
		{
			_0024CuA = value;
		}
	}
}
