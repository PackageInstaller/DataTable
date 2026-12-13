namespace BlackJack.ProjectU.UI;

public class MentorBattleStartNetTask : NetWorkTaskBase
{
	private int m_hallMentorId;

	public MentorBattleStartNetTask(int _1)
	{
		m_hallMentorId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenBattleStartReq(_1: true, 2, m_hallMentorId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenBattleStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenBattleStartAck -= OnAck;
	}

	private void OnAck(int _1, bool _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
