using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetCliqueMissionRewardReqNetTask : NetWorkTaskBase
{
	private int m_missionID;

	public GetCliqueMissionRewardReqNetTask(int p1)
	{
		m_missionID = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnCliqueMissionGainReward += OnCliqueMissionGetRwd;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCliqueMissionGainReward -= OnCliqueMissionGetRwd;
		}
	}

	private void OnCliqueMissionGetRwd(int p1, int p2, List<BagItem> p3)
	{
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetCliqueMissionRewardReq(m_missionID);
	}
}
