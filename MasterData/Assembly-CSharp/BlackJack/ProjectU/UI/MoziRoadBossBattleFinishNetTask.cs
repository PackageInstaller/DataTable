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

	public MoziRoadBossBattleFinishNetTask(int _1, BattleRecord _1)
	{
		m_bossBattleId = _1;
		m_record = _1;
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

	private void OnBossBattleFinishAck(int _1, int _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, int _1)
	{
		Result = _1;
		AchievementRewards = _1;
		TreasureBoxRewards = _1;
		CommonRewards = _1;
		FinalScore = _1;
		OnTransactionComplete();
	}
}
