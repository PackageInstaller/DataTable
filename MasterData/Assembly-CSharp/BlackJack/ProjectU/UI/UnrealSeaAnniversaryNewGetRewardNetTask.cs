using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class UnrealSeaAnniversaryNewGetRewardNetTask : NetWorkTaskBase<UnrealSeaAnniversaryNewGetRewardNetTask>
{
	private int m_activityId;

	private int m_newsId;

	public List<BagItem> Rewards { get; private set; }

	public UnrealSeaAnniversaryNewGetRewardNetTask(int p1, int p2)
	{
		m_autoRetry = false;
		m_activityId = p1;
		m_newsId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnUnrealSeaAnniversaryNewGetRewardAck += OnUnrealSeaAnniversaryNewGetRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnUnrealSeaAnniversaryNewGetRewardAck -= OnUnrealSeaAnniversaryNewGetRewardAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnrealSeaAnniversaryNewGetRewardReq(m_activityId, m_newsId);
	}

	private void OnUnrealSeaAnniversaryNewGetRewardAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		Rewards = p3;
		OnTransactionComplete();
	}
}
