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

	public DestinyCharacterAchievementUseTicketNetTask(int _1, int _1)
	{
		m_ChrID = _1;
		m_AcvID = _1;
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

	private void OnGetAcvRwdAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		Stop();
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
		}
		else if (EventOnGetAchieveRwdAck != null)
		{
			EventOnGetAchieveRwdAck(_1, _1, _1, _1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterAchievementUseTicketReq(m_ChrID, m_AcvID);
	}
}
