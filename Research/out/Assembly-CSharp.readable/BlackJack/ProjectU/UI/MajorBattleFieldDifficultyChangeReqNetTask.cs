namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldDifficultyChangeReqNetTask : NetWorkTaskBase<MajorBattleFieldDifficultyChangeReqNetTask>
{
	private readonly int m_entryId;

	private readonly int m_difficulty;

	public MajorBattleFieldDifficultyChangeReqNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_difficulty = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMajorBattleFieldDifficultyChangeReq(m_entryId, m_difficulty);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldDifficultyChangeAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldDifficultyChangeAck -= OnAck;
	}

	private void OnAck(int p1, int p2, int p3)
	{
		if (p2 == m_entryId || (p1 != 0 && p2 == 0))
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
