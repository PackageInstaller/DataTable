namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleReportShareReqNetTask : PeakArenaNetTaskBase<PeakArenaBattleReportShareReqNetTask>
{
	private ulong m_reportID;

	private int m_destination;

	public PeakArenaBattleReportShareReqNetTask(ulong _1, int _1)
	{
		m_reportID = _1;
		m_destination = _1;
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

	private void OnShareBattleRecordAck(int _1, ulong _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
