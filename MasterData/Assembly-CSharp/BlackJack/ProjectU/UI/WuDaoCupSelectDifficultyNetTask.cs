namespace BlackJack.ProjectU.UI;

public class WuDaoCupSelectDifficultyNetTask : NetWorkTaskBase<WuDaoCupSelectDifficultyNetTask>
{
	private readonly int m_entryId;

	private readonly int m_difficulty;

	private readonly bool m_confirmReset;

	public int Difficulty { get; private set; }

	public WuDaoCupSelectDifficultyNetTask(int _1, int _1, bool _1)
	{
		m_entryId = _1;
		m_difficulty = _1;
		m_confirmReset = _1;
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

	private void OnAck(int _1, int _1)
	{
		Result = _1;
		Difficulty = _1;
		OnTransactionComplete();
	}
}
