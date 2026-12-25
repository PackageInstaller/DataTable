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

	public MoziRoadStoryBattleFinishNetTask(int p1, BattleRecord p2)
	{
		m_levelId = p1;
		m_record = p2;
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

	private void OnStoryBattleFinishAck(int p1, int p2, List<BagItem> p3, List<BagItem> p4, List<BagItem> p5)
	{
		Result = p1;
		Rewards = p3;
		AchievementRewards = p4;
		TreasureBoxRewards = p5;
		OnTransactionComplete();
	}
}
