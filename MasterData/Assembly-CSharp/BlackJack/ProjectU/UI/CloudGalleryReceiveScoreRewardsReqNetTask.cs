using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryReceiveScoreRewardsReqNetTask : NetWorkTaskBase<CloudGalleryReceiveScoreRewardsReqNetTask>
{
	public int m_rewardId;

	public List<BagItem> m_rewardItems;

	public CloudGalleryReceiveScoreRewardsReqNetTask(int p1)
	{
		m_rewardId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCloudGalleryReceiveScoreRewardAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCloudGalleryReceiveScoreRewardAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendCloudGalleryReceiveScoreRewardsReq(m_rewardId);
	}

	protected void OnNetWorkAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		m_rewardItems = p3;
		OnTransactionComplete();
	}
}
