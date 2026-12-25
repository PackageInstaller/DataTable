using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetSpringFestivalDecorateBoxNetTask : NetWorkTaskBase
{
	public List<BagItem> m_rewardItems = new List<BagItem>();

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGetSpringFestivalDecorateBoxRewardAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetSpringFestivalDecorateBoxRewardAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_rewardItems = p2;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetSpringFestivalDecorateBoxRewardReq();
	}
}
