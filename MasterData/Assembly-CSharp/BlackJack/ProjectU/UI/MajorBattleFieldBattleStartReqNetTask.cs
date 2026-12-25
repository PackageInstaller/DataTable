using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldBattleStartReqNetTask : NetWorkTaskBase<MajorBattleFieldBattleStartReqNetTask>
{
	private readonly int m_entryId;

	private readonly int m_teamId;

	private readonly List<int> m_pathGridIds;

	public MajorBattleFieldBattleStartReqNetTask(int p1, int p2, List<int> p3)
	{
		m_entryId = p1;
		m_teamId = p2;
		m_pathGridIds = new List<int>(p3);
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMajorBattleFieldBattleStartReq(m_entryId, m_teamId, m_pathGridIds);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldBattleStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldBattleStartAck -= OnAck;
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
