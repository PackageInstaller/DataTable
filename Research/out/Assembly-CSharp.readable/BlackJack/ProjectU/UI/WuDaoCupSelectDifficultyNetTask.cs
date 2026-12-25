namespace BlackJack.ProjectU.UI;

public class WuDaoCupSelectDifficultyNetTask : NetWorkTaskBase<WuDaoCupSelectDifficultyNetTask>
{
	private readonly int m_entryId;

	private readonly int m_difficulty;

	private readonly bool m_confirmReset;

	public int Difficulty { get; private set; }

	public WuDaoCupSelectDifficultyNetTask(int p1, int p2, bool p3)
	{
		m_entryId = p1;
		m_difficulty = p2;
		m_confirmReset = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendWuDaoCupSelectDifficultyReq(m_entryId, m_difficulty, m_confirmReset);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnWuDaoCupSelectDifficultyAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnWuDaoCupSelectDifficultyAck -= OnAck;
	}

	private void OnAck(int p1, int p2)
	{
		Result = p1;
		Difficulty = p2;
		OnTransactionComplete();
	}
}
