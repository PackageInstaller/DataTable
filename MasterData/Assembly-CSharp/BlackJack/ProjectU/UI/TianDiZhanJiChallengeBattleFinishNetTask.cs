using System.Collections.Generic;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeBattleFinishNetTask : BattleFinishedNetTask
{
	private int m_levelId;

	private BattleRecord m_battleRecord;

	public List<BagItem> LevelRewards { get; private set; }

	public List<BagItem> AchievementRewards { get; private set; }

	public List<BagItem> TreasureRewards { get; private set; }

	public List<BagItem> ScoreRewards { get; private set; }

	public TianDiZhanJiChallengeLevelInfo LevelInfo { get; private set; }

	public TianDiZhanJiChallengeBattleFinishNetTask(int p1, BattleRecord p2)
	{
		m_levelId = p1;
		m_battleRecord = p2;
		m_autoRetry = true;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnTianDiZhanJiBattleFinishAck += OnTianDiZhanJiChallengeBattleFinishAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnTianDiZhanJiBattleFinishAck -= OnTianDiZhanJiChallengeBattleFinishAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (m_playerContext != null)
		{
			flag = m_playerContext.SendTianDiZhanJiBattleFinishReq(m_levelId, m_battleRecord);
		}
		return flag;
	}

	private void OnTianDiZhanJiChallengeBattleFinishAck(int p1, TianDiZhanJiChallengeLevelInfo p2, List<BagItem> p3, List<BagItem> p4, List<BagItem> p5, List<BagItem> p6)
	{
		Result = p1;
		LevelInfo = p2;
		LevelRewards = p3;
		AchievementRewards = p4;
		TreasureRewards = p5;
		ScoreRewards = p6;
		OnTransactionComplete();
	}
}
