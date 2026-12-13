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

	public RiftReviewBattleSectionFinishedNetTask(int _1, BattleRecord _1)
	{
		m_sectionId = _1;
		m_battleReport = _1;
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

	private void OnRiftBattleSectionFinished(int _1, int _1, List<int> _1, List<int> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1)
	{
		Result = _1;
		m_sectionId = _1;
		m_achievementIds = _1;
		m_rewardBagItems = _1;
		m_treasureRewards = _1;
		m_achievementRewards = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRiftReviewBattleSectionFinishedReq(m_sectionId, m_battleReport);
	}
}
