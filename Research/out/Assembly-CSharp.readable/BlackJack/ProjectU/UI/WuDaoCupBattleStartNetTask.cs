namespace BlackJack.ProjectU.UI;

public class WuDaoCupBattleStartNetTask : NetWorkTaskBase<WuDaoCupBattleStartNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	public WuDaoCupBattleStartNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_levelId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendWuDaoCupBattleStartReq(m_entryId, m_levelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnWuDaoCupBattleStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnWuDaoCupBattleStartAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
