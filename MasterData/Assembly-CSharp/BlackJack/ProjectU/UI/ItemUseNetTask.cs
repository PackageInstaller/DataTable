using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ItemUseNetTask : NetWorkTaskBase
{
	private int m_itemId;

	private ItemType m_itemType;

	private int m_instanceId;

	private int m_count;

	private List<int> m_funParams;

	private List<BagItem> m_items;

	public List<BagItem> Items => m_items;

	public ItemUseNetTask(int p1, ItemType p2, int p3, int p4 = 0, List<int> p5 = null)
	{
		m_itemId = p1;
		m_itemType = p2;
		m_instanceId = p4;
		m_count = p3;
		m_funParams = p5;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnUseItemAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUseItemAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_items = p2;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUseItemReq(m_itemType, m_itemId, m_instanceId, m_count, m_funParams);
	}
}
