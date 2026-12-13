namespace BlackJack.ProjectU.Battle;

public class SendGameSessionSyncReqNetTask : BattleNetTaskBase
{
	private readonly ulong m_gameSessionId;

	public SendGameSessionSyncReqNetTask(ulong _1)
	{
		m_gameSessionId = _1;
		m_autoRetry = false;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendGameSessionSyncReq(m_gameSessionId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGameSessionSyncAck += OnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGameSessionSyncAck -= OnMessageAck;
	}
}
