namespace BlackJack.ProjectU.UI;

public class SixXuanXuBattleStartNetTask : NetWorkTaskBase<SixXuanXuBattleStartNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	public SixXuanXuBattleStartNetTask(int _1, int _1)
	{
		m_entryId = _1;
		m_levelId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSixXuanXuBattleStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSixXuanXuBattleStartAck -= OnAck;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSixXuanXuBattleStartReq(m_entryId, m_levelId);
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
