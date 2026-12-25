using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaPickStarRwdNetTask : NetWorkTaskBase
{
	public Action<int, int, List<BagItem>> EventOnUnrealSeaReceiveStarRewardAck;

	private int m_activityId;

	private int m_iStarRwdID;

	public UnRealSeaPickStarRwdNetTask(int p1, int p2)
	{
		m_activityId = p1;
		m_iStarRwdID = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnUnrealSeaReceiveStarRewardAck += OnUnrealSeaReceiveStarRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUnrealSeaReceiveStarRewardAck -= OnUnrealSeaReceiveStarRewardAck;
		}
	}

	private void OnUnrealSeaReceiveStarRewardAck(int p1, int p2, List<BagItem> p3)
	{
		if (EventOnUnrealSeaReceiveStarRewardAck != null)
		{
			EventOnUnrealSeaReceiveStarRewardAck(p1, p2, p3);
		}
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnrealSeaReceiveStarRewardReq(m_activityId, m_iStarRwdID);
	}
}
