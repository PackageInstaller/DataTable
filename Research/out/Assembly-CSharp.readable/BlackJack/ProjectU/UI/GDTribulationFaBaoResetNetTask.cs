namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoResetNetTask : NetWorkTaskBase<GDTribulationFaBaoResetNetTask>
{
	private int m_entryId;

	private int m_resetType;

	public GDTribulationFaBaoResetNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_resetType = p2;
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
