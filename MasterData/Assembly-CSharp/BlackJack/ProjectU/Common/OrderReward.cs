using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class OrderReward
{
	[CompilerGenerated]
	private string _0024YhA;

	[CompilerGenerated]
	private List<ItemInfo> _0024zhA;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return _0024YhA;
		}
		[CompilerGenerated]
		set
		{
			_0024YhA = value;
		}
	}

	public List<ItemInfo> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024zhA;
		}
		[CompilerGenerated]
		set
		{
			_0024zhA = value;
		}
	}

	public OrderReward()
	{
		Rewards = new List<ItemInfo>();
	}

	public OrderReward(string _1)
	{
		Id = _1;
		Rewards = new List<ItemInfo>();
	}
}
