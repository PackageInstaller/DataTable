using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class RiftReviewBattleSectionFinishedNetTask : NetWorkTaskBase
{
	private int m_sectionId;

	private BattleRecord m_battleReport;

	private List<int> m_achievementIds;

	private List<BagItem> m_rewardBagItems;

	public List<BagItem> m_treasureRewards;

	public List<BagItem> m_achievementRewards;

	public int sectionId => m_sectionId;

	public List<BagItem> Rewards => m_rewardBagItems;

	public List<int> Achievements => m_achievementIds;

	public RiftReviewBattleSectionFinishedNetTask(int p1, BattleRecord p2)
	{
		m_sectionId = p1;
		m_battleReport = p2;
		m_autoRetry = true;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftReviewBattleSectionFinished += OnRiftBattleSectionFinished;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftReviewBattleSectionFinished -= OnRiftBattleSectionFinished;
		}
	}

	private void OnRiftBattleSectionFinished(int p1, int p2, List<int> p3, List<int> p4, List<BagItem> p5, List<BagItem> p6, List<BagItem> p7)
	{
		Result = p1;
		m_sectionId = p2;
		m_achievementIds = p3;
		m_rewardBagItems = p5;
		m_treasureRewards = p6;
		m_achievementRewards = p7;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRiftReviewBattleSectionFinishedReq(m_sectionId, m_battleReport);
	}
}
