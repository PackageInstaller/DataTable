namespace BlackJack.ProjectU.UI;

public class ArenaFlushOpponentsReqNetTask : ArenaNetTask
{
	private readonly bool m_isFree;

	public ArenaFlushOpponentsReqNetTask(bool p1)
	{
		m_isFree = p1;
		m_autoRetry = false;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaFlushOpponentsReq(m_isFree);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaFlushOpponentsAck += OnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaFlushOpponentsAck -= OnMessageAck;
	}
}
