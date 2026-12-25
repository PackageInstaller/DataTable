using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateExchangeItemNetTask : NetWorkTaskBase
{
	public List<BagItem> m_returnItems;

	public int m_count;

	public int m_itemID;

	public Grid2D m_pos;

	public TearlessGateExchangeItemNetTask(Grid2D p1, int p2, int p3)
	{
		m_itemID = p2;
		m_count = p3;
		m_pos = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateExchangeItemNtf += OnTearlessGateExchangeItemAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateExchangeItemNtf -= OnTearlessGateExchangeItemAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateExchangeItemReq(m_pos, m_itemID, m_count);
	}

	private void OnTearlessGateExchangeItemAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_returnItems = p2;
		OnTransactionComplete();
	}
}
