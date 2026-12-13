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

	public StoreBuyFixItemNetTask(int _1, int _1, int _1, int _1)
	{
		m_StoreId = _1;
		m_ItemID = _1;
		m_SelIdx = _1;
		m_count = _1;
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

	private void OnFixedStoreBuytemAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		Stop();
		if (OnAck != null)
		{
			OnAck(_1, _1, _1, _1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBuyItemFromFixedStoreReq(m_StoreId, m_ItemID, m_SelIdx, m_count);
	}
}
