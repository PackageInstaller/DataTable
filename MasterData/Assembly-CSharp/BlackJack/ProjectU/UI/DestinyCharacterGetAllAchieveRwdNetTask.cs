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

	public DestinyCharacterGetAllAchieveRwdNetTask(int _1)
	{
		m_ChrID = _1;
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

	private void OnGetAcvAllRwdAck(int _1, int _1, List<int> _1, List<BagItem> _1)
	{
		Stop();
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
		}
		else if (EventOnGetAchieveAllRwdAck != null)
		{
			EventOnGetAchieveAllRwdAck(_1, _1, _1, _1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetAllCharacterAchievementRewardReq(m_ChrID);
	}
}
