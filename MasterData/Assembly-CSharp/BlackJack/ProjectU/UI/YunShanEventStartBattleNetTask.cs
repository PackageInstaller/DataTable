namespace BlackJack.ProjectU.UI;

public class YunShanEventStartBattleNetTask : NetWorkTaskBase
{
	private int m_eventId;

	public YunShanEventStartBattleNetTask(int p1)
	{
		m_eventId = p1;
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

	private void OnBattleStartAck(int p1, int p2)
	{
		if (m_eventId == p2)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
