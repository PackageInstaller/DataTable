using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class MonthSignRewardInfo
{
	public int m_month;

	public Dictionary<int, List<ItemInfo>> SignRewards = new Dictionary<int, List<ItemInfo>>();
}
