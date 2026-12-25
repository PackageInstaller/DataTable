namespace BlackJack.ProjectU.UI;

public class MentorBattleStartNetTask : NetWorkTaskBase
{
	private int m_hallMentorId;

	public MentorBattleStartNetTask(int p1)
	{
		m_hallMentorId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenBattleStartReq(p1: true, 2, m_hallMentorId);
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

	private void OnAck(int p1, bool p2, int p3, int p4)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
