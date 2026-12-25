using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BuyItemFromExchangeStoreBatchNetTask : NetWorkTaskBase
{
	public StoreId StoreId { get; private set; }

	public Dictionary<int, int> StoreItemDict { get; private set; }

	public Dictionary<int, int> RespStoreItems { get; private set; }

	public List<BagItem> RespChangedItems { get; private set; }

	public BuyItemFromExchangeStoreBatchNetTask(StoreId p1, Dictionary<int, int> p2)
	{
		StoreId = p1;
		StoreItemDict = p2 ?? new Dictionary<int, int>();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuyItemFromExchangeStoreBatchAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuyItemFromExchangeStoreBatchAck -= OnAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBuyItemFromExchangeStoreBatchReq((int)StoreId, StoreItemDict);
	}

	private void OnAck(int p1, int p2, Dictionary<int, int> p3, List<BagItem> p4)
	{
		m_result = p1;
		RespStoreItems = p3;
		RespChangedItems = p4;
		OnTransactionComplete();
	}
}
