using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleReportBattleDataReqNetTask : PeakArenaNetTaskBase<PeakArenaBattleReportBattleDataReqNetTask>
{
	private ulong m_instanceId;

	public PeakArenaBattleReport BattleReport { get; protected set; }

	public PeakArenaBattleReportBattleDataReqNetTask(ulong _1)
	{
		m_instanceId = _1;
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

	private void OnGetBattleRecordAck(int _1, ulong _1, PeakArenaBattleReport _1)
	{
		Result = _1;
		BattleReport = _1;
		OnTransactionComplete();
	}
}
