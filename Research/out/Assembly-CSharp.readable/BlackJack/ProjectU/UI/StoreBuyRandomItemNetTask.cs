using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StoreBuyRandomItemNetTask : NetWorkTaskBase
{
	private int m_StoreId;

	private int m_ItemIdx;

	private int m_SelIdx;

	public Action<int, List<BagItem>> OnAck;

	public StoreBuyRandomItemNetTask(int p1, int p2, int p3)
	{
		m_StoreId = p1;
		m_ItemIdx = p2;
		m_SelIdx = p3;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBuyItemFromRandomStoreAck += OnRandStoreItemBuyAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuyItemFromRandomStoreAck -= OnRandStoreItemBuyAck;
		}
	}

	private void OnRandStoreItemBuyAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Stop();
		if (OnAck != null)
		{
			OnAck(p1, p2);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBuyItemFromRandomStoreReq(m_StoreId, m_ItemIdx, m_SelIdx);
	}
}
