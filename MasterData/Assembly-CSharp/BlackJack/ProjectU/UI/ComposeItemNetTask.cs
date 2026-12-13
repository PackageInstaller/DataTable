using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ComposeItemNetTask : NetWorkTaskBase
{
	private List<BagItem> m_items;

	private int m_recipeId;

	private int m_count;

	public List<BagItem> Items => m_items;

	public ComposeItemNetTask(int _1, int _1)
	{
		m_autoRetry = false;
		m_recipeId = _1;
		m_count = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnComposeItemAck += OnComposeItemAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnComposeItemAck -= OnComposeItemAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendComposeItemReq(m_recipeId, m_count);
	}

	private void OnComposeItemAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_items = _1;
		OnTransactionComplete();
	}
}
