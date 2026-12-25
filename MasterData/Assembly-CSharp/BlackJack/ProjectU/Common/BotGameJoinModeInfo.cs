using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameJoinModeInfo
{
	[CompilerGenerated]
	private int _0024VAA;

	public Dictionary<int, int> P0Rank = new Dictionary<int, int>();

	public Dictionary<int, int> P0Weight = new Dictionary<int, int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024VAA;
		}
		[CompilerGenerated]
		set
		{
			_0024VAA = value;
		}
	}

	public BotGameJoinModeInfo _0024UFb()
	{
		BotGameJoinModeInfo botGameJoinModeInfo = new BotGameJoinModeInfo();
		botGameJoinModeInfo.Id = Id;
		foreach (KeyValuePair<int, int> item in P0Rank)
		{
			botGameJoinModeInfo.P0Rank.set_Item(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, int> item2 in P0Weight)
		{
			botGameJoinModeInfo.P0Weight.set_Item(item2.Key, item2.Value);
		}
		return botGameJoinModeInfo;
	}

	public bool _0024vFb(int p1, int p2)
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in P0Rank)
		{
			if (item.Value <= p1 && item.Value > 0)
			{
				num++;
			}
		}
		return num >= p2;
	}

	public int _0024VFb()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in P0Weight)
		{
			num += item.Value;
		}
		return num;
	}
}
