using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleBattleFinishNetTask : NetWorkTaskBase<CTriditionalStyleBattleFinishNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	private readonly BattleRecord m_battleRecord;

	public List<BagItem> Rewards { get; private set; }

	public CTriditionalStyleBattleFinishNetTask(int _1, int _1, BattleRecord _1)
	{
		m_entryId = _1;
		m_levelId = _1;
		m_battleRecord = _1;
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

	private void OnAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
