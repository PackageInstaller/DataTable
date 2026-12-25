namespace BlackJack.ProjectU.UI;

public class FaBaoForgeActiveNetTask : PeakArenaNetTaskBase<FaBaoForgeActiveNetTask>
{
	public int m_faBaoId;

	public int m_slotId;

	public FaBaoForgeActiveNetTask(int p1, int p2)
	{
		m_faBaoId = p1;
		m_slotId = p2;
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

	protected void OnForgeAck(int p1, int p2, int p3)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendFaBaoForgeActiveReq(m_faBaoId, m_slotId);
	}
}
