using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArenaBattleReportPlayBackDataReqNetTask : ArenaNetTask
{
	public ulong InstanceId { get; protected set; }

	public ArenaBattleReport Report { get; set; }

	public ArenaBattleReportPlayBackDataReqNetTask(ulong p1)
	{
		InstanceId = p1;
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

	public void OnBackDataBattleRecordAck(int p1, ulong p2, ArenaBattleReport p3)
	{
		InstanceId = p2;
		Report = p3;
		OnMessageAck(p1);
	}
}
