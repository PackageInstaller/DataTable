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

	public BuyFixStoreItemNetWork(int p1, FixedStoreItem p2, int p3 = -1)
	{
		StoreId = p1;
		m_itemInfo = p2;
		SelectIndex = p3;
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
			flag &= projectUPlayerContext.SendBuyItemFromFixedStoreReq(StoreId, m_itemInfo._0024sib(), SelectIndex, Count);
		}
		return flag;
	}

	private void OnBuyItemAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		Result = p1;
		StoreId = p2;
		ItemId = p3;
		RewardList = p4;
		OnTransactionComplete();
	}
}
