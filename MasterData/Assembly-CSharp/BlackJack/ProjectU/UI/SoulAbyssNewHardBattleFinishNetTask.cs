using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardBattleFinishNetTask : NetWorkTaskBase
{
	private int m_round;

	private bool m_isFirstHalf;

	private BattleRecord m_record;

	private List<BagItem> m_completedRewards = new List<BagItem>();

	private List<BagItem> m_achievementRewardRewards = new List<BagItem>();

	private List<int> m_achievementIds = new List<int>();

	public List<BagItem> AchievementRewardRewards => m_achievementRewardRewards;

	public List<int> AchievementIds => m_achievementIds;

	public List<BagItem> CompletedRewards => m_completedRewards;

	public SoulAbyssNewHardBattleFinishNetTask(int p1, bool p2, BattleRecord p3)
	{
		m_round = p1;
		m_isFirstHalf = p2;
		m_record = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendAbysslChallengeNewHardBattleFinishReq(m_round, m_isFirstHalf, m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnAbysslChallengeNewHardBattleFinishAck += OnBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnAbysslChallengeNewHardBattleFinishAck -= OnBattleFinishAck;
	}

	private void OnBattleFinishAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		if (p2 != null)
		{
			m_completedRewards.AddRange(p2);
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024EhD();
		m_achievementIds.Clear();
		if (abyssChallengeRoundInfo != null)
		{
			m_achievementIds.AddRange(abyssChallengeRoundInfo.FirstHalfAchievementIds);
		}
		OnTransactionComplete();
	}
}
