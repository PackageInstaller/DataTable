using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateResidentShopInfo
{
	[CompilerGenerated]
	private int _0024vuA;

	[CompilerGenerated]
	private int _0024VuA;

	public List<TearlessGateStoreItem> StoreItems = new List<TearlessGateStoreItem>();

	public int RefreshNum
	{
		[CompilerGenerated]
		get
		{
			return _0024vuA;
		}
		[CompilerGenerated]
		set
		{
			_0024vuA = value;
		}
	}

	public int RandomRuleId
	{
		[CompilerGenerated]
		get
		{
			return _0024VuA;
		}
		[CompilerGenerated]
		set
		{
			_0024VuA = value;
		}
	}
}
