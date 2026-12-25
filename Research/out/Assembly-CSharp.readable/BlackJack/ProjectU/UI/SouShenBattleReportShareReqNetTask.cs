namespace BlackJack.ProjectU.UI;

public class SouShenBattleReportShareReqNetTask : NetWorkTaskBase<SouShenBattleReportShareReqNetTask>
{
	private ulong m_reportID;

	private int m_destination;

	public SouShenBattleReportShareReqNetTask(ulong p1, int p2)
	{
		m_reportID = p1;
		m_destination = p2;
		m_autoRetry = false;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenShareBattleRecordReq(m_reportID, m_destination);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenShareBattleRecordAck += OnShareBattleRecordAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenShareBattleRecordAck -= OnShareBattleRecordAck;
	}

	private void OnShareBattleRecordAck(int p1, ulong p2, int p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
