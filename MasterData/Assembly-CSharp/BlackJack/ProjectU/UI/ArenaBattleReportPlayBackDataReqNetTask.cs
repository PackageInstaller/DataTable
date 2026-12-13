using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArenaBattleReportPlayBackDataReqNetTask : ArenaNetTask
{
	public ulong InstanceId { get; protected set; }

	public ArenaBattleReport Report { get; set; }

	public ArenaBattleReportPlayBackDataReqNetTask(ulong _1)
	{
		InstanceId = _1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendGetBattleRecordReq(InstanceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGetBattleRecordAck += OnBackDataBattleRecordAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGetBattleRecordAck -= OnBackDataBattleRecordAck;
	}

	public void OnBackDataBattleRecordAck(int _1, ulong _1, ArenaBattleReport _1)
	{
		InstanceId = _1;
		Report = _1;
		OnMessageAck(_1);
	}
}
