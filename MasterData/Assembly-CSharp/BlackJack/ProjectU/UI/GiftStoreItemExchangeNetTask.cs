using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GiftStoreItemExchangeNetTask : NetWorkTaskBase
{
	private int m_giftStoreItemId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<BagItem> RewardList { get; set; }

	public GiftStoreItemExchangeNetTask(int p1)
	{
		m_giftStoreItemId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGiftStoreItemExchangeReq(m_giftStoreItemId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGiftStoreItemExchangeAck += OnNetTask;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGiftStoreItemExchangeAck -= OnNetTask;
	}

	private void OnNetTask(int p1, int p2, List<BagItem> p3, DateTime p4)
	{
		Result = p1;
		RewardList = new List<BagItem>(p3);
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
