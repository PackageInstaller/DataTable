namespace BlackJack.ProjectU.UI;

public class ArenaReportListReqNetTask : ArenaNetTask
{
	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaBattleReportBasicDataGetReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaBattleReportBasicDataGetAck += OnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaBattleReportBasicDataGetAck -= OnMessageAck;
	}
}
