namespace BlackJack.ProjectU.UI;

public class RelicBattleStartNetTask : NetWorkTaskBase<RelicBattleStartNetTask>
{
	private int m_entryId;

	private int m_levelId;

	public RelicBattleStartNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_levelId = p2;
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
