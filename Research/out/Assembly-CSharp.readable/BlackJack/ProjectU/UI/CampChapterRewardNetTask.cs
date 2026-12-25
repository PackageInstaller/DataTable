using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class CampChapterRewardNetTask : NetWorkTaskBase
{
	private int m_chapterId;

	public List<BagItem> m_rewardItems;

	public CampChapterRewardNetTask(int p1)
	{
		m_chapterId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnReceiveWorldChapterReward += OnReceiveWorldChapterReward;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnReceiveWorldChapterReward -= OnReceiveWorldChapterReward;
		}
	}

	protected void OnReceiveWorldChapterReward(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		m_chapterId = p2;
		m_rewardItems = p3;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendReceiveWorldChapterReward(m_chapterId);
	}
}
