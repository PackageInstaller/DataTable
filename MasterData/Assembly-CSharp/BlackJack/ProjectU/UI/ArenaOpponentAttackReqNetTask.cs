namespace BlackJack.ProjectU.UI;

public class ArenaOpponentAttackReqNetTask : ArenaNetTask
{
	public bool m_isAuto;

	public ArenaOpponentAttackReqNetTask(bool _1)
	{
		m_isAuto = _1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaOpponentAttackReq(m_isAuto);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaOpponentAttackAck += ArenaOpponentAttackOnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaOpponentAttackAck -= ArenaOpponentAttackOnMessageAck;
	}

	private void ArenaOpponentAttackOnMessageAck(int _1)
	{
		OnMessageAck(_1);
	}
}
