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

	public WishJewelryDrawNetTask(int _1, int _1, bool _1)
	{
		m_activityId = _1;
		m_poolId = _1;
		m_isSingle = _1;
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

	private void OnAck(int _1, WishJewelrySelectResultInfo _1)
	{
		Result = _1;
		Rewards = new List<BagItem>();
		GotItems = new List<int>();
		if (_1 != null && _1.IncSelectedRecordInfos != null)
		{
			foreach (WishJewelrySelectRecordInfo incSelectedRecordInfo in _1.IncSelectedRecordInfos)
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
