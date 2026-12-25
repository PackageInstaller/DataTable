using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldRunStartReqNetTask : NetWorkTaskBase<MajorBattleFieldRunStartReqNetTask>
{
	private readonly int m_entryId;

	private readonly List<int> m_commanders;

	private readonly List<int> m_deputies;

	public MajorBattleFieldOperationResultInfo Changes { get; private set; }

	protected override bool IsAutoShowErrorCode => false;

	public MajorBattleFieldRunStartReqNetTask(int p1, List<int> p2, List<int> p3)
	{
		m_entryId = p1;
		m_commanders = new List<int>(p2);
		m_deputies = new List<int>(p3);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldRunStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnMajorBattleFieldRunStartAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendMajorBattleFieldRunStartReq(m_entryId, m_commanders, m_deputies);
	}

	private void OnAck(int p1, int p2, MajorBattleFieldOperationResultInfo p3)
	{
		if (p2 == m_entryId || (p1 != 0 && p2 == 0))
		{
			if (p1 == 0)
			{
				MajorBattleFieldLocalRecord.Clear(p2);
			}
			Result = p1;
			Changes = ((p1 == 0) ? p3 : null);
			OnTransactionComplete();
		}
	}
}
