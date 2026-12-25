namespace BlackJack.ProjectU.UI;

public class ArenaOpponentRevengeReqNetTask : ArenaNetTask
{
	private readonly ulong m_instanceId;

	public bool m_isAuto;

	public ArenaOpponentRevengeReqNetTask(ulong p1, bool p2)
	{
		m_instanceId = p1;
		m_isAuto = p2;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaOpponentRevengeReq(m_instanceId, m_isAuto);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaOpponentRevengeAck += OnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaOpponentRevengeAck -= OnMessageAck;
	}
}
