using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI.RewardToastUI;

[Serializable]
public struct RewardToastData : IToastData
{
	public int ItemId;

	public int ItemCount;

	public RewardToastData(int _1, int _1)
	{
		ItemId = _1;
		ItemCount = _1;
	}

	public RewardToastData(ItemInfo _1)
	{
		ItemId = _1.ItemId;
		ItemCount = _1.Count;
	}

	public RewardToastData(BagItem _1)
	{
		ItemId = _1.m_itemId;
		ItemCount = _1.m_count;
	}
}
