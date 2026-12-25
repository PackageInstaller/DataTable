using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StoreBuyFixItemNetTask : NetWorkTaskBase
{
	private int m_StoreId;

	private int m_ItemID;

	private int m_SelIdx;

	private int m_count;

	public Action<int, int, int, List<BagItem>> OnAck;

	public StoreBuyFixItemNetTask(int p1, int p2, int p3, int p4)
	{
		m_StoreId = p1;
		m_ItemID = p2;
		m_SelIdx = p3;
		m_count = p4;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBuyItemFromFixedStoreAck += OnFixedStoreBuytemAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuyItemFromFixedStoreAck -= OnFixedStoreBuytemAck;
		}
	}

	private void OnFixedStoreBuytemAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		Result = p1;
		Stop();
		if (OnAck != null)
		{
			OnAck(p1, p2, p3, p4);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBuyItemFromFixedStoreReq(m_StoreId, m_ItemID, m_SelIdx, m_count);
	}
}
