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

	public RiftBattleSectionFinishedNetTask(int _1, BattleRecord _1, bool _1 = false)
	{
		m_sectionId = _1;
		m_battleReport = _1;
		m_autoRetry = true;
		m_useWorldRiftTicket = _1;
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

	private void OnRiftBattleSectionFinished(int _1, int _1, int _1, List<int> _1, List<int> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, ProFriendAidRewardInfo _1)
	{
		Result = _1;
		m_sectionId = _1;
		m_starCount = _1;
		m_achievementIds = _1;
		m_battleTreasures = _1;
		m_rewardBagItems = _1;
		m_treasureRewards = _1;
		m_achievementRewards = _1;
		m_noviceSpeedRewards = _1;
		m_friendAidRewardInfo = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRiftBattleSectionFinishedReq(m_sectionId, m_battleReport, m_useWorldRiftTicket);
	}
}
