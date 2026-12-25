using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class RecycleCharacterFragmentsNetTask : NetWorkTaskBase
{
	private List<int> m_fragments;

	private long m_currencyAmount;

	public RecycleCharacterFragmentsNetTask(List<int> p1)
	{
		m_fragments = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnRecycleCharacterFragments += OnRecycleCharacterFragmentsAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnRecycleCharacterFragments -= OnRecycleCharacterFragmentsAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendRecycleCharacterFragmentsReq(m_fragments);
	}

	private void OnRecycleCharacterFragmentsAck(int p1, long p2)
	{
		Result = p1;
		m_currencyAmount = p2;
		OnTransactionComplete();
	}
}
