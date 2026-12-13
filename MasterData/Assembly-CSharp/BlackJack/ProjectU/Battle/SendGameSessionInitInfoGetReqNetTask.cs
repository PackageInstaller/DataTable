namespace BlackJack.ProjectU.Battle;

public class SendGameSessionInitInfoGetReqNetTask : BattleNetTaskBase
{
	private readonly ulong m_gameSessionId;

	public SendGameSessionInitInfoGetReqNetTask(ulong _1)
	{
		m_gameSessionId = _1;
		m_autoRetry = false;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendGameSessionInitInfoGetReq(m_gameSessionId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGameSessionInit += OnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGameSessionInit -= OnMessageAck;
	}
}
