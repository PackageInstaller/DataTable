using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI.RewardToastUI;

[Serializable]
public struct RewardToastData : IToastData
{
	public int ItemId;

	public int ItemCount;

	public RewardToastData(int p1, int p2)
	{
		ItemId = p1;
		ItemCount = p2;
	}

	public RewardToastData(ItemInfo p1)
	{
		ItemId = p1.ItemId;
		ItemCount = p1.Count;
	}

	public RewardToastData(BagItem p1)
	{
		ItemId = p1.m_itemId;
		ItemCount = p1.m_count;
	}
}
