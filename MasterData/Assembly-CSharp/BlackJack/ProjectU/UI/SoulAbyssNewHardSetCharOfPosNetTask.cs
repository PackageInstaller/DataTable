namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardSetCharOfPosNetTask : NetWorkTaskBase
{
	private int m_round;

	private int m_posId;

	private int m_charId;

	public SoulAbyssNewHardSetCharOfPosNetTask(int _1, int _1, int _1)
	{
		m_round = _1;
		m_posId = _1;
		m_charId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendAbysslChallengeNewHardSetCharOfPosReq(m_round, m_posId, m_charId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnAbysslChallengeNewHardSetCharOfPosAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnAbysslChallengeNewHardSetCharOfPosAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			TipWindowUITask.ShowTipWindow(Result, TipWindowUITask.TipType.Normal);
		}
		OnTransactionComplete();
	}
}
