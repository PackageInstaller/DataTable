namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardSetCharOfPosNetTask : NetWorkTaskBase
{
	private int m_round;

	private int m_posId;

	private int m_charId;

	public SoulAbyssNewHardSetCharOfPosNetTask(int p1, int p2, int p3)
	{
		m_round = p1;
		m_posId = p2;
		m_charId = p3;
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

	private void OnAck(int p1)
	{
		Result = p1;
		if (Result != 0)
		{
			TipWindowUITask.ShowTipWindow(Result, TipWindowUITask.TipType.Normal);
		}
		OnTransactionComplete();
	}
}
