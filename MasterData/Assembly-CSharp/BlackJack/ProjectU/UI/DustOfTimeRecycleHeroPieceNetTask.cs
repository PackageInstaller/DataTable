namespace BlackJack.ProjectU.UI;

public class DustOfTimeRecycleHeroPieceNetTask : NetWorkTaskBase<DustOfTimeRecycleHeroPieceNetTask>
{
	private int m_heroPieceId;

	private int m_batchCount;

	public long ExchangeCurrencyCount { get; private set; }

	public DustOfTimeRecycleHeroPieceNetTask(int _1, int _1)
	{
		m_heroPieceId = _1;
		m_batchCount = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendDustOfTimeRecycleCharacterFragmentsReq(m_heroPieceId, m_batchCount);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnDustOfTimeRecycleCharacterFragmentsAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnDustOfTimeRecycleCharacterFragmentsAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int _1, long _1)
	{
		Result = _1;
		ExchangeCurrencyCount = _1;
		OnTransactionComplete();
	}
}
