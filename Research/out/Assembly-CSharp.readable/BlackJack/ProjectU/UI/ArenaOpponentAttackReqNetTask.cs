namespace BlackJack.ProjectU.UI;

public class ArenaOpponentAttackReqNetTask : ArenaNetTask
{
	public bool m_isAuto;

	public ArenaOpponentAttackReqNetTask(bool p1)
	{
		m_isAuto = p1;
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

	private void ArenaOpponentAttackOnMessageAck(int p1)
	{
		OnMessageAck(p1);
	}
}
