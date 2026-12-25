namespace BlackJack.ProjectU.UI;

public class DustOfTimeRecycleHeroPieceNetTask : NetWorkTaskBase<DustOfTimeRecycleHeroPieceNetTask>
{
	private int m_heroPieceId;

	private int m_batchCount;

	public long ExchangeCurrencyCount { get; private set; }

	public DustOfTimeRecycleHeroPieceNetTask(int p1, int p2)
	{
		m_heroPieceId = p1;
		m_batchCount = p2;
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

	private void OnAck(int p1, long p2)
	{
		Result = p1;
		ExchangeCurrencyCount = p2;
		OnTransactionComplete();
	}
}
