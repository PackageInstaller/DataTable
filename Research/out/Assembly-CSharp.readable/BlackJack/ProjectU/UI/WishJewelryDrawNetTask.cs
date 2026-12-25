using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WishJewelryDrawNetTask : NetWorkTaskBase
{
	private int m_activityId;

	private int m_poolId;

	private bool m_isSingle;

	public List<int> GotItems { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public WishJewelryDrawNetTask(int p1, int p2, bool p3)
	{
		m_activityId = p1;
		m_poolId = p2;
		m_isSingle = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSelectWishJewelryReq(m_activityId, m_poolId, m_isSingle);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSelectWishJewelryAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSelectWishJewelryAck -= OnAck;
	}

	private void OnAck(int p1, WishJewelrySelectResultInfo p2)
	{
		Result = p1;
		Rewards = new List<BagItem>();
		GotItems = new List<int>();
		if (p2 != null && p2.IncSelectedRecordInfos != null)
		{
			foreach (WishJewelrySelectRecordInfo incSelectedRecordInfo in p2.IncSelectedRecordInfos)
			{
				ConfigDataWishJewelryItemInfo configDataWishJewelryItemInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryItemInfo(incSelectedRecordInfo.WishJewelryItemId);
				GotItems.Add(incSelectedRecordInfo.WishJewelryItemId);
				foreach (ItemInfo item in configDataWishJewelryItemInfo.Items)
				{
					Rewards.Add(new BagItem(item.ItemType, item.ItemId, item.Count));
				}
			}
		}
		OnTransactionComplete();
	}
}
