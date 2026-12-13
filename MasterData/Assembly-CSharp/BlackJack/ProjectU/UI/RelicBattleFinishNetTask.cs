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

	public RelicBattleFinishNetTask(int _1, int _1, BattleRecord _1)
	{
		m_entryId = _1;
		m_levelId = _1;
		m_battleRecord = _1;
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

	private void OnAck(int _1, List<int> _1, List<BagItem> _1)
	{
		Result = _1;
		m_completedRewards.Clear();
		if (_1 != null)
		{
			m_completedRewards.AddRange(_1);
		}
		OnTransactionComplete();
	}
}
