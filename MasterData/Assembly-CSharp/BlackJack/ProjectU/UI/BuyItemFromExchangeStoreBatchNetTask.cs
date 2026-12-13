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

	public BuyItemFromExchangeStoreBatchNetTask(StoreId _1, Dictionary<int, int> _1)
	{
		StoreId = _1;
		StoreItemDict = _1 ?? new Dictionary<int, int>();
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

	private void OnAck(int _1, int _1, Dictionary<int, int> _1, List<BagItem> _1)
	{
		m_result = _1;
		RespStoreItems = _1;
		RespChangedItems = _1;
		OnTransactionComplete();
	}
}
