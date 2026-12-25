using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldTeamMoveReqNetTask : NetWorkTaskBase<MajorBattleFieldTeamMoveReqNetTask>
{
	private readonly int m_entryId;

	private readonly int m_teamId;

	private readonly List<int> m_pathGridIds;

	public MajorBattleFieldOperationResultInfo Changes { get; private set; }

	public MajorBattleFieldTeamMoveReqNetTask(int p1, int p2, List<int> p3)
	{
		m_entryId = p1;
		m_teamId = p2;
		m_pathGridIds = new List<int>(p3);
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMajorBattleFieldTeamMoveReq(m_entryId, m_teamId, m_pathGridIds);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldTeamMoveAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldTeamMoveAck -= OnAck;
	}

	private void OnAck(int p1, int p2, int p3, MajorBattleFieldOperationResultInfo p4)
	{
		if ((p2 == m_entryId || (p1 != 0 && p2 == 0)) && (p1 != 0 || p3 == m_teamId))
		{
			Changes = ((p1 == 0) ? p4 : null);
			Result = p1;
			OnTransactionComplete();
		}
	}
}
