using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaDialogueFinishNetTask : NetWorkTaskBase
{
	public Action<int, int, List<BagItem>> EventOnUnrealSeaDlgRecRewardAck;

	private int m_activityId;

	private int m_iID;

	public UnRealSeaDialogueFinishNetTask(int p1, int p2)
	{
		m_activityId = p1;
		m_iID = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnUnrealSeaDialogSectionAck += OnUnrealSeaDlgRecRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUnrealSeaDialogSectionAck -= OnUnrealSeaDlgRecRewardAck;
		}
	}

	private void OnUnrealSeaDlgRecRewardAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (EventOnUnrealSeaDlgRecRewardAck != null)
		{
			EventOnUnrealSeaDlgRecRewardAck(p1, p3, p4);
		}
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnrealSeaDialogReq(m_activityId, m_iID);
	}
}
