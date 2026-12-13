namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutBeNetTask : NetWorkTaskBase
{
	private int m_matchId;

	private string m_userId;

	private int m_count;

	public ArenaKnockoutBeNetTask(int _1, string _1, int _1)
	{
		m_matchId = _1;
		m_userId = _1;
		m_count = _1;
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

	private void OnBetAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
