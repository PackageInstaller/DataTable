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

	public TianDiZhanJiChallengeBattleFinishNetTask(int _1, BattleRecord _1)
	{
		m_levelId = _1;
		m_battleRecord = _1;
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

	private void OnTianDiZhanJiChallengeBattleFinishAck(int _1, TianDiZhanJiChallengeLevelInfo _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1)
	{
		Result = _1;
		LevelInfo = _1;
		LevelRewards = _1;
		AchievementRewards = _1;
		TreasureRewards = _1;
		ScoreRewards = _1;
		OnTransactionComplete();
	}
}
