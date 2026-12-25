using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class OrderReward
{
	[CompilerGenerated]
	private string _0024QHA;

	[CompilerGenerated]
	private List<ItemInfo> _0024rHA;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return _0024QHA;
		}
		[CompilerGenerated]
		set
		{
			_0024QHA = value;
		}
	}

	public List<ItemInfo> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024rHA;
		}
		[CompilerGenerated]
		set
		{
			_0024rHA = value;
		}
	}

	public OrderReward()
	{
		Rewards = new List<ItemInfo>();
	}

	public OrderReward(string p1)
	{
		Id = p1;
		Rewards = new List<ItemInfo>();
	}
}
