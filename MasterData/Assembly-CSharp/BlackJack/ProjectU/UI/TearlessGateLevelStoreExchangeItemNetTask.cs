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

	public TearlessGateLevelStoreExchangeItemNetTask(int _1, int _1)
	{
		m_itemID = _1;
		m_count = _1;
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

	private void OnTearlessGateExchangeItemAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_returnItems = _1;
		OnTransactionComplete();
	}
}
