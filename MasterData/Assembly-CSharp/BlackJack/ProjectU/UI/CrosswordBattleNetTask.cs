namespace BlackJack.ProjectU.UI;

public class CrosswordBattleNetTask : NetWorkTaskBase
{
	private int m_levelId;

	public CrosswordBattleNetTask(int _1)
	{
		m_levelId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCrosswordBattleStartReq(m_levelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCrosswordBattleStartAck += OnBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCrosswordBattleStartAck -= OnBattleStartAck;
	}

	private void OnBattleStartAck(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
