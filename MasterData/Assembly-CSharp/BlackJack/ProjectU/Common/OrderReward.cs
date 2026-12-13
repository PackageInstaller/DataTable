using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class OrderReward
{
	[CompilerGenerated]
	private string _0024VhA;

	[CompilerGenerated]
	private List<ItemInfo> _0024whA;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return _0024VhA;
		}
		[CompilerGenerated]
		set
		{
			_0024VhA = value;
		}
	}

	public List<ItemInfo> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024whA;
		}
		[CompilerGenerated]
		set
		{
			_0024whA = value;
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
