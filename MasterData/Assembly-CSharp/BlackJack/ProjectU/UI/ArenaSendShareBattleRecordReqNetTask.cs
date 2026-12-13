namespace BlackJack.ProjectU.UI;

public class ArenaSendShareBattleRecordReqNetTask : ArenaNetTask
{
	public ulong InstanceId { get; private set; }

	public int Destination { get; private set; }

	public ArenaSendShareBattleRecordReqNetTask(ulong _1, int _1)
	{
		InstanceId = _1;
		Destination = _1;
		m_autoRetry = false;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendShareBattleRecord(InstanceId, Destination);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnShareBattleRecordAck += OnShareBattleRecordAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnShareBattleRecordAck -= OnShareBattleRecordAck;
	}

	protected void OnShareBattleRecordAck(int _1, ulong _1, int _1)
	{
		OnMessageAck(_1);
	}
}
