namespace BlackJack.ProjectU.UI;

public class YunShanEventStartBattleNetTask : NetWorkTaskBase
{
	private int m_eventId;

	public YunShanEventStartBattleNetTask(int _1)
	{
		m_eventId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendYunShanEventBattleStartReq(m_eventId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnYunShanEventBattleStartAck += OnBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnYunShanEventBattleStartAck -= OnBattleStartAck;
	}

	private void OnBattleStartAck(int _1, int _1)
	{
		if (m_eventId == _1)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
