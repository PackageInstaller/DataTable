using System.Collections.Generic;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MoziRoadBossBattleFinishNetTask : BattleFinishedNetTask
{
	private int m_bossBattleId;

	private BattleRecord m_record;

	public List<BagItem> AchievementRewards { get; private set; }

	public List<BagItem> TreasureBoxRewards { get; private set; }

	public List<BagItem> CommonRewards { get; private set; }

	public int FinalScore { get; private set; }

	public MoziRoadBossBattleFinishNetTask(int p1, BattleRecord p2)
	{
		m_bossBattleId = p1;
		m_record = p2;
		m_autoRetry = true;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMotseBossBattleFinishReq(m_bossBattleId, m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMotseBossBattleFinish += OnBossBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMotseBossBattleFinish -= OnBossBattleFinishAck;
	}

	private void OnBossBattleFinishAck(int p1, int p2, List<BagItem> p3, List<BagItem> p4, List<BagItem> p5, int p6)
	{
		Result = p1;
		AchievementRewards = p4;
		TreasureBoxRewards = p5;
		CommonRewards = p3;
		FinalScore = p6;
		OnTransactionComplete();
	}
}
