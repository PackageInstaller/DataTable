using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RelicBattleFinishNetTask : NetWorkTaskBase<RelicBattleFinishNetTask>
{
	private int m_entryId;

	private int m_levelId;

	private BattleRecord m_battleRecord;

	private List<BagItem> m_completedRewards = new List<BagItem>();

	public List<BagItem> CompletedRewards => m_completedRewards;

	public RelicBattleFinishNetTask(int p1, int p2, BattleRecord p3)
	{
		m_entryId = p1;
		m_levelId = p2;
		m_battleRecord = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendRelicBattleFinishBattleReq(m_entryId, m_levelId, m_battleRecord);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnRelicBattleFinishBattleAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnRelicBattleFinishBattleAck -= OnAck;
	}

	private void OnAck(int p1, List<int> p2, List<BagItem> p3)
	{
		Result = p1;
		m_completedRewards.Clear();
		if (p3 != null)
		{
			m_completedRewards.AddRange(p3);
		}
		OnTransactionComplete();
	}
}
