namespace BlackJack.ProjectU.UI;

public class ArenaRankListReqNetTask : ArenaNetTask
{
	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaTopRankPlayersGetReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaTopRankPlayersGetAck += OnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaTopRankPlayersGetAck -= OnMessageAck;
	}
}
