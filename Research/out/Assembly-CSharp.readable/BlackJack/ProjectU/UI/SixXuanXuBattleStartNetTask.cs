namespace BlackJack.ProjectU.UI;

public class SixXuanXuBattleStartNetTask : NetWorkTaskBase<SixXuanXuBattleStartNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	public SixXuanXuBattleStartNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_levelId = p2;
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
