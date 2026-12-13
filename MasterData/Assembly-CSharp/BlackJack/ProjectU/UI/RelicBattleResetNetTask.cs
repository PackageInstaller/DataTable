namespace BlackJack.ProjectU.UI;

public class RelicBattleResetNetTask : NetWorkTaskBase<RelicBattleResetNetTask>
{
	private int m_entryId;

	private int m_levelId;

	public RelicBattleResetNetTask(int _1, int _1)
	{
		m_entryId = _1;
		m_levelId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendRelicBattleResetBattleReq(m_entryId, m_levelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnRelicBattleResetBattleAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnRelicBattleResetBattleAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
