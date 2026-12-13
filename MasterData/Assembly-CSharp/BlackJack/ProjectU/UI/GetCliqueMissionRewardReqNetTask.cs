using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetCliqueMissionRewardReqNetTask : NetWorkTaskBase
{
	private int m_missionID;

	public GetCliqueMissionRewardReqNetTask(int _1)
	{
		m_missionID = _1;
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

	private void OnCliqueMissionGetRwd(int _1, int _1, List<BagItem> _1)
	{
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetCliqueMissionRewardReq(m_missionID);
	}
}
