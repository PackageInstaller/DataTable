using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.UI;

public class ActivityItemExchangeNetTask : NetWorkTaskBase<ActivityItemExchangeNetTask>
{
	private int m_storeId;

	private int m_storeItemId;

	private int m_count;

	public List<BagItem> m_bagItems = new List<BagItem>();

	public WorldMapPlayerWayPointMoveAck Ack { get; set; }

	public ActivityItemExchangeNetTask(int p1, int p2, int p3)
	{
		m_autoRetry = false;
		m_storeId = p1;
		m_storeItemId = p2;
		m_count = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBuyItemFromExchangeStoreAck += OnBuyItemFromExchangeStoreAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBuyItemFromExchangeStoreAck -= OnBuyItemFromExchangeStoreAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBuyItemFromExchangeStoreReq(m_storeId, m_storeItemId, m_count);
	}

	private void OnBuyItemFromExchangeStoreAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		m_result = p1;
		m_storeId = p2;
		m_count = p3;
		m_bagItems = p4;
		Stop();
	}
}
