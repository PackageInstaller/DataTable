using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryReceiveScoreRewardsReqNetTask : NetWorkTaskBase<CloudGalleryReceiveScoreRewardsReqNetTask>
{
	public int m_rewardId;

	public List<BagItem> m_rewardItems;

	public CloudGalleryReceiveScoreRewardsReqNetTask(int _1)
	{
		m_rewardId = _1;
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

	protected void OnNetWorkAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_rewardItems = _1;
		OnTransactionComplete();
	}
}
