namespace BlackJack.ProjectU.UI;

public class SouShenEventStartBattleNetTask : NetWorkTaskBase<SouShenEventStartBattleNetTask>
{
	private int m_eventId;

	public SouShenEventStartBattleNetTask(int p1)
	{
		m_eventId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenBattleStartReq(p1: false, m_eventId, 0);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenBattleStartAck += OnBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenBattleStartAck -= OnBattleStartAck;
	}

	private void OnBattleStartAck(int p1, bool p2, int p3, int p4)
	{
		if (!p2 && m_eventId == p3)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
