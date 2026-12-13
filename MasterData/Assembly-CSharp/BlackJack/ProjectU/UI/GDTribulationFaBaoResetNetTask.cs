namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoResetNetTask : NetWorkTaskBase<GDTribulationFaBaoResetNetTask>
{
	private int m_entryId;

	private int m_resetType;

	public GDTribulationFaBaoResetNetTask(int _1, int _1)
	{
		m_entryId = _1;
		m_resetType = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGDTribulationFaBaoResetReq(m_entryId, m_resetType);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGDTribulationFaBaoResetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGDTribulationFaBaoResetAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
