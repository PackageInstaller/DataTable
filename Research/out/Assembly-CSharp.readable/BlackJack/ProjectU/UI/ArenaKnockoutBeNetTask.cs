namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutBeNetTask : NetWorkTaskBase
{
	private int m_matchId;

	private string m_userId;

	private int m_count;

	public ArenaKnockoutBeNetTask(int p1, string p2, int p3)
	{
		m_matchId = p1;
		m_userId = p2;
		m_count = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBetAck += OnBetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBetAck -= OnBetAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendPeakArenaBetReq(m_matchId, m_userId, m_count);
	}

	private void OnBetAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
