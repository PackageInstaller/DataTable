namespace BlackJack.ProjectU.UI;

public class FaBaoForgeActiveNetTask : PeakArenaNetTaskBase<FaBaoForgeActiveNetTask>
{
	public int m_faBaoId;

	public int m_slotId;

	public FaBaoForgeActiveNetTask(int _1, int _1)
	{
		m_faBaoId = _1;
		m_slotId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnFaBaoForgeActiveAck += OnForgeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnFaBaoForgeActiveAck -= OnForgeAck;
	}

	protected void OnForgeAck(int _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendFaBaoForgeActiveReq(m_faBaoId, m_slotId);
	}
}
