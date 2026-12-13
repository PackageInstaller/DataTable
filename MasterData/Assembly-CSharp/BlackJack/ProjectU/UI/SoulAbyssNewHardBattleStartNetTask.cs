namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardBattleStartNetTask : NetWorkTaskBase
{
	private int m_round;

	private bool m_isFirstHalf;

	public SoulAbyssNewHardBattleStartNetTask(int _1, bool _1)
	{
		m_round = _1;
		m_isFirstHalf = _1;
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

	private void OnBattleStartAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
