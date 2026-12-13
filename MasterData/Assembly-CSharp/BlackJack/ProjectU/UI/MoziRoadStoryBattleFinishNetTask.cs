using System.Collections.Generic;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MoziRoadStoryBattleFinishNetTask : BattleFinishedNetTask
{
	private int m_levelId;

	private BattleRecord m_record;

	public List<BagItem> Rewards { get; private set; }

	public List<BagItem> AchievementRewards { get; private set; }

	public List<BagItem> TreasureBoxRewards { get; private set; }

	public MoziRoadStoryBattleFinishNetTask(int _1, BattleRecord _1)
	{
		m_levelId = _1;
		m_record = _1;
		m_autoRetry = true;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMotseStoryBattleFinish(m_levelId, m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMotseStoryBattleFinish += OnStoryBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMotseStoryBattleFinish -= OnStoryBattleFinishAck;
	}

	private void OnStoryBattleFinishAck(int _1, int _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		AchievementRewards = _1;
		TreasureBoxRewards = _1;
		OnTransactionComplete();
	}
}
