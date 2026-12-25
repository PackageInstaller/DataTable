using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeBattleFinishReq : NetWorkTaskBase
{
	public int m_levelId;

	private bool m_isOverwrite;

	private BattleRecord m_battleRecord;

	public bool IsWin { get; private set; }

	public List<BagItem> ExtraRewardItems { get; private set; }

	public List<BagItem> RewardItems { get; private set; }

	public List<BagItem> AchievementRewardItems { get; private set; }

	public List<BagItem> TreasureBoxRewardItems { get; private set; }

	public NewBossChallengeBattleFinishReq(int p1, bool p2, BattleRecord p3)
	{
		m_levelId = p1;
		m_battleRecord = p3;
		m_isOverwrite = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBossChallengeExBattleFinishAck += OnBossChallengeBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBossChallengeExBattleFinishAck -= OnBossChallengeBattleFinishAck;
		}
	}

	protected void OnBossChallengeBattleFinishAck(int p1, int p2, bool p3, bool p4, List<BagItem> p5, List<BagItem> p6, List<BagItem> p7)
	{
		Result = p1;
		m_levelId = p2;
		m_isOverwrite = p4;
		IsWin = p3;
		RewardItems = p5;
		AchievementRewardItems = p6;
		TreasureBoxRewardItems = p7;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBossChallengeExBattleFinishReq(m_levelId, m_isOverwrite, m_battleRecord);
	}
}
