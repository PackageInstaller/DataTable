namespace BlackJack.ProjectU.UI;

public class SouShenBattleReportShareReqNetTask : NetWorkTaskBase<SouShenBattleReportShareReqNetTask>
{
	private ulong m_reportID;

	private int m_destination;

	public SouShenBattleReportShareReqNetTask(ulong _1, int _1)
	{
		m_reportID = _1;
		m_destination = _1;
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

	private void OnShareBattleRecordAck(int _1, ulong _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
