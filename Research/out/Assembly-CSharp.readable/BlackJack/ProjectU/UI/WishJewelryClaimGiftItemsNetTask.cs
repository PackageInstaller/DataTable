using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WishJewelryClaimGiftItemsNetTask : NetWorkTaskBase
{
	private ulong m_instanceId;

	public List<BagItem> Rewards { get; private set; }

	public WishJewelryClaimGiftItemsNetTask(ulong p1)
	{
		m_instanceId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSelectWishJewelryClaimGiftItemsReq(m_instanceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSelectWishJewelryClaimGiftItemsAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSelectWishJewelryClaimGiftItemsAck -= OnAck;
	}

	private void OnAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Rewards = p2;
		OnTransactionComplete();
	}
}
