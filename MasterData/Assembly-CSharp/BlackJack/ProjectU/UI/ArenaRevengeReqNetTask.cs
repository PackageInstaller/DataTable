namespace BlackJack.ProjectU.UI;

public class ArenaRevengeReqNetTask : ArenaNetTask
{
	private readonly ulong m_battleReportInstanceId;

	private readonly bool m_autoBattle;

	public ArenaRevengeReqNetTask(ulong _1, bool _1)
	{
		m_battleReportInstanceId = _1;
		m_autoBattle = _1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaOpponentRevengeReq(m_battleReportInstanceId, m_autoBattle);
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
