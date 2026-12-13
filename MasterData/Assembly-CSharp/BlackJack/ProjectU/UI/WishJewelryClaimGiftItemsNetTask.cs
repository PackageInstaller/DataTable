using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WishJewelryClaimGiftItemsNetTask : NetWorkTaskBase
{
	private ulong m_instanceId;

	public List<BagItem> Rewards { get; private set; }

	public WishJewelryClaimGiftItemsNetTask(ulong _1)
	{
		m_instanceId = _1;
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

	private void OnAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
