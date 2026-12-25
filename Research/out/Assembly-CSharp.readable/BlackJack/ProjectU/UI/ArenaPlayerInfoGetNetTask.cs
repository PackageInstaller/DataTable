namespace BlackJack.ProjectU.UI;

public class ArenaPlayerInfoGetNetTask : ArenaNetTask
{
	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaPlayerInfoGetReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaPlayerInfoGetAck += OnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaPlayerInfoGetAck -= OnMessageAck;
	}
}
