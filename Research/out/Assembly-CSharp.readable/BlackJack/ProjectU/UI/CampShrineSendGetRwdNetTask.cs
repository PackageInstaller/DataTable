using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class CampShrineSendGetRwdNetTask : NetWorkTaskBase
{
	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		obj.EventOnAccumulateReward += OnRecvAccReward;
		obj.EventOnDailyReward += OnRecvDailyReward;
		obj.EventOnLastReward += OnRecvLastReward;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnAccumulateReward -= OnRecvAccReward;
			projectUPlayerContext.EventOnDailyReward -= OnRecvDailyReward;
			projectUPlayerContext.EventOnLastReward -= OnRecvLastReward;
		}
	}

	private void OnRecvAccReward(int p1, List<BagItem> p2)
	{
		Stop();
	}

	private void OnRecvDailyReward(int p1, List<BagItem> p2, List<BagItem> p3)
	{
		Stop();
	}

	private void OnRecvLastReward(int p1, List<BagItem> p2, List<BagItem> p3)
	{
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetShrineRewardReq();
	}
}
