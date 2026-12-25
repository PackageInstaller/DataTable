namespace BlackJack.ProjectU.UI;

public class GDSpCharacterResetNetTask : NetWorkTaskBase<GDBattleRecordResetNetTask>
{
	private int m_entryId;

	private int m_charId;

	public GDSpCharacterResetNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_charId = p2;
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
