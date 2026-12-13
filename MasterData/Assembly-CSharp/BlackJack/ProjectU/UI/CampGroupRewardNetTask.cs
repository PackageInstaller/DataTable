using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class CampGroupRewardNetTask : NetWorkTaskBase
{
	private int m_campGroupId;

	public List<BagItem> m_rewardItems;

	public CampGroupRewardNetTask(int _1)
	{
		m_campGroupId = _1;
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

	protected void OnReceiveCampGroupReward(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_campGroupId = _1;
		m_rewardItems = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendReceiveCampGroupReward(m_campGroupId);
	}
}
