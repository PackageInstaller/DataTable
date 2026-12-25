namespace BlackJack.ProjectU.UI;

public class ArenaSendShareBattleRecordReqNetTask : ArenaNetTask
{
	public ulong InstanceId { get; private set; }

	public int Destination { get; private set; }

	public ArenaSendShareBattleRecordReqNetTask(ulong p1, int p2)
	{
		InstanceId = p1;
		Destination = p2;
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

	protected void OnShareBattleRecordAck(int p1, ulong p2, int p3)
	{
		OnMessageAck(p1);
	}
}
