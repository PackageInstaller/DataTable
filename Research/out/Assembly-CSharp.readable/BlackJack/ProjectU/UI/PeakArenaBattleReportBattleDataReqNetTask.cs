using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleReportBattleDataReqNetTask : PeakArenaNetTaskBase<PeakArenaBattleReportBattleDataReqNetTask>
{
	private ulong m_instanceId;

	public PeakArenaBattleReport BattleReport { get; protected set; }

	public PeakArenaBattleReportBattleDataReqNetTask(ulong p1)
	{
		m_instanceId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGetPeakArenaBattleRecordReq(m_instanceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGetPeakArenaBattleRecordAck += OnGetBattleRecordAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGetPeakArenaBattleRecordAck -= OnGetBattleRecordAck;
	}

	private void OnGetBattleRecordAck(int p1, ulong p2, PeakArenaBattleReport p3)
	{
		Result = p1;
		BattleReport = p3;
		OnTransactionComplete();
	}
}
