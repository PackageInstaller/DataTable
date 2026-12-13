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

	public StoreBuyRandomItemNetTask(int _1, int _1, int _1)
	{
		m_StoreId = _1;
		m_ItemIdx = _1;
		m_SelIdx = _1;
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

	private void OnRandStoreItemBuyAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Stop();
		if (OnAck != null)
		{
			OnAck(_1, _1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBuyItemFromRandomStoreReq(m_StoreId, m_ItemIdx, m_SelIdx);
	}
}
