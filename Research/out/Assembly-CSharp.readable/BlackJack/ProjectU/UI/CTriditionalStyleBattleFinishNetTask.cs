using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleBattleFinishNetTask : NetWorkTaskBase<CTriditionalStyleBattleFinishNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	private readonly BattleRecord m_battleRecord;

	public List<BagItem> Rewards { get; private set; }

	public CTriditionalStyleBattleFinishNetTask(int p1, int p2, BattleRecord p3)
	{
		m_entryId = p1;
		m_levelId = p2;
		m_battleRecord = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCTriditionalStyleBattleFinishReq(m_entryId, m_levelId, m_battleRecord);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCTriditionalStyleFinishBattleAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCTriditionalStyleFinishBattleAck -= OnAck;
	}

	private void OnAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Rewards = p2;
		OnTransactionComplete();
	}
}
