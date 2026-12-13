using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BuyFixStoreItemNetWork : NetWorkTaskBase
{
	private FixedStoreItem m_itemInfo;

	public int StoreId { get; private set; }

	public int ItemId { get; private set; }

	public int SelectIndex { get; private set; }

	public int Count { get; private set; }

	public List<BagItem> RewardList { get; private set; }

	public BuyFixStoreItemNetWork(int _1, FixedStoreItem _1, int _1 = -1)
	{
		StoreId = _1;
		m_itemInfo = _1;
		SelectIndex = _1;
		Count = 1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuyItemFromFixedStoreAck += OnBuyItemAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuyItemFromFixedStoreAck -= OnBuyItemAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking() && m_itemInfo != null;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if ((projectUPlayerContext != null) & flag)
		{
			flag &= projectUPlayerContext.SendBuyItemFromFixedStoreReq(StoreId, m_itemInfo._0024JHb(), SelectIndex, Count);
		}
		return flag;
	}

	private void OnBuyItemAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		StoreId = _1;
		ItemId = _1;
		RewardList = _1;
		OnTransactionComplete();
	}
}
