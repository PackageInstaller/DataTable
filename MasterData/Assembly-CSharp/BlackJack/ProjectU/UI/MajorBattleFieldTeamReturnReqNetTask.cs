namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldTeamReturnReqNetTask : NetWorkTaskBase<MajorBattleFieldTeamReturnReqNetTask>
{
	private readonly int m_entryId;

	private readonly int m_teamId;

	public MajorBattleFieldTeamReturnReqNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_teamId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMajorBattleFieldTeamReturnReq(m_entryId, m_teamId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldTeamReturnAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldTeamReturnAck -= OnAck;
	}

	private void OnAck(int p1, int p2, int p3)
	{
		if ((p2 == m_entryId || (p1 != 0 && p2 == 0)) && (p1 != 0 || p3 == m_teamId))
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
