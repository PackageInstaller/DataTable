namespace BlackJack.ProjectU.UI;

public class GDBattleRecordResetNetTask : NetWorkTaskBase<GDBattleRecordResetNetTask>
{
	private int m_entryId;

	private int m_levelId;

	private int m_recordIndex;

	public GDBattleRecordResetNetTask(int _1, int _1, int _1)
	{
		m_entryId = _1;
		m_levelId = _1;
		m_recordIndex = _1;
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

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
