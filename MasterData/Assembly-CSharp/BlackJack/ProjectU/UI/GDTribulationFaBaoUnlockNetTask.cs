namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoUnlockNetTask : NetWorkTaskBase<GDTribulationFaBaoUnlockNetTask>
{
	private int m_entryId;

	private int m_fabaoId;

	public GDTribulationFaBaoUnlockNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_fabaoId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGDTribulationFaBaoUnlockReq(m_entryId, m_fabaoId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGDTribulationFaBaoUnlockAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGDTribulationFaBaoUnlockAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
