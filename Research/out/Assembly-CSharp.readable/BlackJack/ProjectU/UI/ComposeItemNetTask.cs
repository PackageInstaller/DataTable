using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ComposeItemNetTask : NetWorkTaskBase
{
	private List<BagItem> m_items;

	private int m_recipeId;

	private int m_count;

	public List<BagItem> Items => m_items;

	public ComposeItemNetTask(int p1, int p2)
	{
		m_autoRetry = false;
		m_recipeId = p1;
		m_count = p2;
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

	private void OnComposeItemAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_items = p2;
		OnTransactionComplete();
	}
}
