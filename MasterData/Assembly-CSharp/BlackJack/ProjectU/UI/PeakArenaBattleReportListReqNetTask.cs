namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleReportListReqNetTask : PeakArenaNetTaskBase<PeakArenaBattleReportListReqNetTask>
{
	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPeakArenaBattleReportBasicDataGetReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBattleReportBasicDataGetAck += OnGetReportListAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBattleReportBasicDataGetAck -= OnGetReportListAck;
	}

	private void OnGetReportListAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
