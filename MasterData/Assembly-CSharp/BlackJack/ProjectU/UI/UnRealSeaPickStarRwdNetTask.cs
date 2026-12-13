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

	public UnRealSeaPickStarRwdNetTask(int _1, int _1)
	{
		m_activityId = _1;
		m_iStarRwdID = _1;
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

	private void OnUnrealSeaReceiveStarRewardAck(int _1, int _1, List<BagItem> _1)
	{
		if (EventOnUnrealSeaReceiveStarRewardAck != null)
		{
			EventOnUnrealSeaReceiveStarRewardAck(_1, _1, _1);
		}
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnrealSeaReceiveStarRewardReq(m_activityId, m_iStarRwdID);
	}
}
