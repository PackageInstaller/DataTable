using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class CampChapterRewardNetTask : NetWorkTaskBase
{
	private int m_chapterId;

	public List<BagItem> m_rewardItems;

	public CampChapterRewardNetTask(int _1)
	{
		m_chapterId = _1;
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

	protected void OnReceiveWorldChapterReward(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_chapterId = _1;
		m_rewardItems = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendReceiveWorldChapterReward(m_chapterId);
	}
}
