namespace BlackJack.ProjectU.UI;

public class SouShenEventStartBattleNetTask : NetWorkTaskBase<SouShenEventStartBattleNetTask>
{
	private int m_eventId;

	public SouShenEventStartBattleNetTask(int _1)
	{
		m_eventId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenBattleStartReq(_1: false, m_eventId, 0);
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

	private void OnBattleStartAck(int _1, bool _1, int _1, int _1)
	{
		if (!_1 && m_eventId == _1)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
