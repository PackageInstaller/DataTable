using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DestinyCharacterAchievementUseTicketNetTask : NetWorkTaskBase
{
	public Action<int, int, int, List<BagItem>> EventOnGetAchieveRwdAck;

	private int m_ChrID;

	private int m_AcvID;

	public DestinyCharacterAchievementUseTicketNetTask(int p1, int p2)
	{
		m_ChrID = p1;
		m_AcvID = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnOnCharacterAchievementUseTicketAck += OnGetAcvRwdAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnOnCharacterAchievementUseTicketAck -= OnGetAcvRwdAck;
		}
	}

	private void OnGetAcvRwdAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		Stop();
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
		}
		else if (EventOnGetAchieveRwdAck != null)
		{
			EventOnGetAchieveRwdAck(p1, p2, p3, p4);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterAchievementUseTicketReq(m_ChrID, m_AcvID);
	}
}
