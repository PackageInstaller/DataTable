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

	public ItemUseNetTask(int _1, ItemType _1, int _1, int _1 = 0, List<int> _1 = null)
	{
		m_itemId = _1;
		m_itemType = _1;
		m_instanceId = _1;
		m_count = _1;
		m_funParams = _1;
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

	protected void OnItemUserAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_items = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUseItemReq(m_itemType, m_itemId, m_instanceId, m_count, m_funParams);
	}
}
