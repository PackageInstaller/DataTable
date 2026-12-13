using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CatBoxRewardItem
{
	private readonly int m_prizeInfoId;

	private readonly int m_prizeLevel;

	private readonly int m_totalAmount;

	private int m_alreadyGetAmount;

	private readonly BagItem m_bagItem;

	public int PrizeInfoId => m_prizeInfoId;

	public BagItem RewardBagItem => m_bagItem;

	public int RemainAmount => Math.Max(0, m_totalAmount - m_alreadyGetAmount);

	public bool IsGrandPrize => (1 & m_prizeLevel) > 0;

	public bool IsSecondPrize => (2 & m_prizeLevel) > 0;

	public CatBoxRewardItem(int _1)
	{
		m_prizeInfoId = _1;
		m_alreadyGetAmount = 0;
		ConfigDataPrizeInfo configDataPrizeInfo = ConfigDataLoader.Instance.GetConfigDataPrizeInfo(_1);
		ItemInfo itemInfo = configDataPrizeInfo.PrizeItem.get_Item(0);
		m_prizeLevel = Convert.ToByte(configDataPrizeInfo.IsGrandPrize) + (Convert.ToByte(configDataPrizeInfo.IsScendPrize) << 1);
		m_bagItem = new BagItem(itemInfo.ItemType, itemInfo.ItemId, itemInfo.Count);
		m_totalAmount = configDataPrizeInfo.PrizeItemCout;
	}

	public void UpdateAlreadyGetAmount(int _1)
	{
		m_alreadyGetAmount = _1;
	}
}
