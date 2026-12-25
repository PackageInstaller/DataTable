namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardBattleStartNetTask : NetWorkTaskBase
{
	private int m_round;

	private bool m_isFirstHalf;

	public SoulAbyssNewHardBattleStartNetTask(int p1, bool p2)
	{
		m_round = p1;
		m_isFirstHalf = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendAbysslChallengeNewHardBattleStartReq(m_round, m_isFirstHalf);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnAbysslChallengeNewHardBattleStartAck += OnBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnAbysslChallengeNewHardBattleStartAck -= OnBattleStartAck;
	}

	private void OnBattleStartAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
