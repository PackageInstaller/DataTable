namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoUnlockNetTask : NetWorkTaskBase<GDTribulationFaBaoUnlockNetTask>
{
	private int m_entryId;

	private int m_fabaoId;

	public GDTribulationFaBaoUnlockNetTask(int _1, int _1)
	{
		m_entryId = _1;
		m_fabaoId = _1;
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

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
