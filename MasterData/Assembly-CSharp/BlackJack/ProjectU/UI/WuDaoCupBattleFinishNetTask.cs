using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupBattleFinishNetTask : NetWorkTaskBase<WuDaoCupBattleFinishNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	private readonly BattleRecord m_battleRecord;

	public List<BagItem> Rewards { get; private set; }

	public List<BagItem> AchievementRewards { get; private set; }

	public WuDaoCupBattleFinishNetTask(int _1, int _1, BattleRecord _1)
	{
		m_entryId = _1;
		m_levelId = _1;
		m_battleRecord = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendWuDaoCupBattleFinishReq(m_entryId, m_levelId, m_battleRecord);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnWuDaoCupBattleFinishAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnWuDaoCupBattleFinishAck -= OnAck;
	}

	private void OnAck(int _1, List<BagItem> _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		AchievementRewards = _1;
		OnTransactionComplete();
	}
}
