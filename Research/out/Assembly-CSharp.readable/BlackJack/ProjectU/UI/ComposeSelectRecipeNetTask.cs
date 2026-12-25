using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ComposeSelectRecipeNetTask : NetWorkTaskBase
{
	private int m_poolId;

	private bool m_isSingle;

	private Dictionary<TripodDropType, List<BagItem>> m_rewards;

	public Dictionary<TripodDropType, List<BagItem>> Items => m_rewards;

	public ComposeSelectRecipeNetTask(int p1, bool p2)
	{
		m_isDisableInput = true;
		m_poolId = p1;
		m_isSingle = p2;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTripodSelectAck += OnTripodSelectAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnTripodSelectAck -= OnTripodSelectAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendTripodSelectReq(m_poolId, m_isSingle);
	}

	private void OnTripodSelectAck(int p1, Dictionary<TripodDropType, List<BagItem>> p2)
	{
		Result = p1;
		m_rewards = p2;
		OnTransactionComplete();
	}
}
