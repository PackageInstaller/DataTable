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

	public NewBossChallengeBattleFinishReq(int _1, bool _1, BattleRecord _1)
	{
		m_levelId = _1;
		m_battleRecord = _1;
		m_isOverwrite = _1;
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

	protected void OnBossChallengeBattleFinishAck(int _1, int _1, bool _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1)
	{
		Result = _1;
		m_levelId = _1;
		m_isOverwrite = _1;
		IsWin = _1;
		RewardItems = _1;
		AchievementRewardItems = _1;
		TreasureBoxRewardItems = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBossChallengeExBattleFinishReq(m_levelId, m_isOverwrite, m_battleRecord);
	}
}
