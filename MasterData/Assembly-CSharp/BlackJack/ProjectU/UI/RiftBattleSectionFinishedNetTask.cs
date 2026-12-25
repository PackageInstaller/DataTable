using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.UI;

public sealed class RiftBattleSectionFinishedNetTask : NetWorkTaskBase
{
	private int m_sectionId;

	private BattleRecord m_battleReport;

	private bool m_useWorldRiftTicket;

	private int m_starCount;

	private List<int> m_achievementIds;

	private List<int> m_battleTreasures;

	private List<BagItem> m_rewardBagItems;

	public List<BagItem> m_treasureRewards;

	public List<BagItem> m_achievementRewards;

	public List<BagItem> m_noviceSpeedRewards;

	public ProFriendAidRewardInfo m_friendAidRewardInfo;

	public int sectionId => m_sectionId;

	public List<BagItem> Rewards => m_rewardBagItems;

	public List<int> Achievements => m_achievementIds;

	public RiftBattleSectionFinishedNetTask(int p1, BattleRecord p2, bool p3 = false)
	{
		m_sectionId = p1;
		m_battleReport = p2;
		m_autoRetry = true;
		m_useWorldRiftTicket = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftBattleSectionFinished += OnRiftBattleSectionFinished;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftBattleSectionFinished -= OnRiftBattleSectionFinished;
		}
	}

	private void OnRiftBattleSectionFinished(int p1, int p2, int p3, List<int> p4, List<int> p5, List<BagItem> p6, List<BagItem> p7, List<BagItem> p8, List<BagItem> p9, ProFriendAidRewardInfo p10)
	{
		Result = p1;
		m_sectionId = p2;
		m_starCount = p3;
		m_achievementIds = p4;
		m_battleTreasures = p5;
		m_rewardBagItems = p6;
		m_treasureRewards = p7;
		m_achievementRewards = p8;
		m_noviceSpeedRewards = p9;
		m_friendAidRewardInfo = p10;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRiftBattleSectionFinishedReq(m_sectionId, m_battleReport, m_useWorldRiftTicket);
	}
}
