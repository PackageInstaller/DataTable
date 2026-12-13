namespace BlackJack.ProjectU.UI;

public class WuDaoCupBattleStartNetTask : NetWorkTaskBase<WuDaoCupBattleStartNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	public WuDaoCupBattleStartNetTask(int _1, int _1)
	{
		m_entryId = _1;
		m_levelId = _1;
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

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
