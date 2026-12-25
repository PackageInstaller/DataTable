using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BossChallengeBattleFinishReq : NetWorkTaskBase
{
	public int m_levelId;

	private BattleRecord m_battleRecord;

	public bool IsWin { get; private set; }

	public List<BagItem> ExtraRewardItems { get; private set; }

	public List<BagItem> RewardItems { get; private set; }

	public List<BagItem> AchievementRewardItems { get; private set; }

	public List<BagItem> TreasureBoxRewardItems { get; private set; }

	public List<BagItem> ScoreRewardItems { get; private set; }

	public int LevelScore { get; private set; }

	public BossChallengeBattleFinishReq(int p1, BattleRecord p2)
	{
		m_levelId = p1;
		m_battleRecord = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBossChallengeBattleFinishAck += OnBossChallengeBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBossChallengeBattleFinishAck -= OnBossChallengeBattleFinishAck;
		}
	}

	protected void OnBossChallengeBattleFinishAck(int p1, int p2, bool p3, int p4, List<BagItem> p5, List<BagItem> p6, List<BagItem> p7, List<BagItem> p8)
	{
		Result = p1;
		m_levelId = p2;
		IsWin = p3;
		RewardItems = p5;
		LevelScore = p4;
		AchievementRewardItems = p6;
		TreasureBoxRewardItems = p7;
		ScoreRewardItems = p8;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBossChallengeBattleFinishReq(m_levelId, m_battleRecord);
	}
}
