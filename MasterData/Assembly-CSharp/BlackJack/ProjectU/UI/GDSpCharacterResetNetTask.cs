namespace BlackJack.ProjectU.UI;

public class GDSpCharacterResetNetTask : NetWorkTaskBase<GDBattleRecordResetNetTask>
{
	private int m_entryId;

	private int m_charId;

	public GDSpCharacterResetNetTask(int _1, int _1)
	{
		m_entryId = _1;
		m_charId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGDTribulationSPCharResetReq(m_entryId, m_charId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGDTribulationSPCharResetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGDTribulationSPCharResetAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
