namespace BlackJack.ProjectU.UI;

public class ArenaOpponentRevengeReqNetTask : ArenaNetTask
{
	private readonly ulong m_instanceId;

	public bool m_isAuto;

	public ArenaOpponentRevengeReqNetTask(ulong _1, bool _1)
	{
		m_instanceId = _1;
		m_isAuto = _1;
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
