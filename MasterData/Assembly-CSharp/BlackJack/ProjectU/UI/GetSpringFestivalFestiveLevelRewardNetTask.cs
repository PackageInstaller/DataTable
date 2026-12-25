using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetSpringFestivalFestiveLevelRewardNetTask : NetWorkTaskBase
{
	public int m_festivalLevel;

	public List<BagItem> m_rewardItems = new List<BagItem>();

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGetSpringFestivalFestiveLevelRewardAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetSpringFestivalFestiveLevelRewardAck -= OnItemUserAck;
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
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetSpringFestivalFestiveLevelRewardReq();
	}
}
