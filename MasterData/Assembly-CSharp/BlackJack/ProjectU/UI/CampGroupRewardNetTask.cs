using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class CampGroupRewardNetTask : NetWorkTaskBase
{
	private int m_campGroupId;

	public List<BagItem> m_rewardItems;

	public CampGroupRewardNetTask(int p1)
	{
		m_campGroupId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnReceiveCampGroupReward += OnReceiveCampGroupReward;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnReceiveCampGroupReward -= OnReceiveCampGroupReward;
		}
	}

	protected void OnReceiveCampGroupReward(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		m_campGroupId = p2;
		m_rewardItems = p3;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendReceiveCampGroupReward(m_campGroupId);
	}
}
