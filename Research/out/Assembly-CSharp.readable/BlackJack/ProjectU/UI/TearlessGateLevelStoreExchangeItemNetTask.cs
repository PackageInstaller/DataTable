using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateLevelStoreExchangeItemNetTask : NetWorkTaskBase
{
	public List<BagItem> m_returnItems;

	public int m_count;

	public int m_itemID;

	public TearlessGateLevelStoreExchangeItemNetTask(int p1, int p2)
	{
		m_itemID = p1;
		m_count = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateLevelStoreExchangeItemNtf += OnTearlessGateExchangeItemAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateLevelStoreExchangeItemNtf -= OnTearlessGateExchangeItemAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateLevelStoreExchangeItemReq(m_itemID, m_count);
	}

	private void OnTearlessGateExchangeItemAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_returnItems = p2;
		OnTransactionComplete();
	}
}
