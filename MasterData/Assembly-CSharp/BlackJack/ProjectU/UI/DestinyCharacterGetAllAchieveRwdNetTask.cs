using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DestinyCharacterGetAllAchieveRwdNetTask : NetWorkTaskBase
{
	public Action<int, int, List<int>, List<BagItem>> EventOnGetAchieveAllRwdAck;

	private int m_ChrID;

	public DestinyCharacterGetAllAchieveRwdNetTask(int p1)
	{
		m_ChrID = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGetAllCharacterAchievementRewardAck += OnGetAcvAllRwdAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetAllCharacterAchievementRewardAck -= OnGetAcvAllRwdAck;
		}
	}

	private void OnGetAcvAllRwdAck(int p1, int p2, List<int> p3, List<BagItem> p4)
	{
		Stop();
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
		}
		else if (EventOnGetAchieveAllRwdAck != null)
		{
			EventOnGetAchieveAllRwdAck(p1, p2, p3, p4);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetAllCharacterAchievementRewardReq(m_ChrID);
	}
}
