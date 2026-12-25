using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldTeamDeployReqNetTask : NetWorkTaskBase<MajorBattleFieldTeamDeployReqNetTask>
{
	private readonly int m_entryId;

	private readonly int m_teamId;

	private readonly List<int> m_deputyCharIds;

	public MajorBattleFieldTeamDeployReqNetTask(int p1, int p2, List<int> p3)
	{
		m_entryId = p1;
		m_teamId = p2;
		m_deputyCharIds = new List<int>(p3);
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMajorBattleFieldTeamDeployReq(m_entryId, m_teamId, m_deputyCharIds);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldTeamDeployAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldTeamDeployAck -= OnAck;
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
