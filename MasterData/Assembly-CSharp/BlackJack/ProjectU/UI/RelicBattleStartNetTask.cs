namespace BlackJack.ProjectU.UI;

public class RelicBattleStartNetTask : NetWorkTaskBase<RelicBattleStartNetTask>
{
	private int m_entryId;

	private int m_levelId;

	public RelicBattleStartNetTask(int _1, int _1)
	{
		m_entryId = _1;
		m_levelId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendRelicBattleStartBattleReq(m_entryId, m_levelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnRelicBattleStartBattleAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnRelicBattleStartBattleAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
