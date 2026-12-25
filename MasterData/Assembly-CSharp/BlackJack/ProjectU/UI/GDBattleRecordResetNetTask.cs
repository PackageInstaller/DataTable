namespace BlackJack.ProjectU.UI;

public class GDBattleRecordResetNetTask : NetWorkTaskBase<GDBattleRecordResetNetTask>
{
	private int m_entryId;

	private int m_levelId;

	private int m_recordIndex;

	public GDBattleRecordResetNetTask(int p1, int p2, int p3)
	{
		m_entryId = p1;
		m_levelId = p2;
		m_recordIndex = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGDTribulationBattleRecordResetReq(m_entryId, m_levelId, m_recordIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGDTribulationBattleRecordResetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGDTribulationBattleRecordResetAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
