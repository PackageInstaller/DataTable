namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleReportShareReqNetTask : PeakArenaNetTaskBase<PeakArenaBattleReportShareReqNetTask>
{
	private ulong m_reportID;

	private int m_destination;

	public PeakArenaBattleReportShareReqNetTask(ulong p1, int p2)
	{
		m_reportID = p1;
		m_destination = p2;
		m_autoRetry = false;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSharePeakArenaBattleRecord(m_reportID, m_destination);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSharePeakArenaBattleRecordAck += OnShareBattleRecordAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSharePeakArenaBattleRecordAck -= OnShareBattleRecordAck;
	}

	private void OnShareBattleRecordAck(int p1, ulong p2, int p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
