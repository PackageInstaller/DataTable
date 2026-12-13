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

	public ActivityItemExchangeNetTask(int _1, int _1, int _1)
	{
		m_autoRetry = false;
		m_storeId = _1;
		m_storeItemId = _1;
		m_count = _1;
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

	private void OnBuyItemFromExchangeStoreAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		m_result = _1;
		m_storeId = _1;
		m_count = _1;
		m_bagItems = _1;
		Stop();
	}
}
