using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CollectionGetRewardReqNetTask : NetWorkTaskBase
{
	public List<BagItem> RewardList;

	private int m_collectionId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public CollectionGetRewardReqNetTask(int _1)
	{
		m_collectionId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendActivityCampReceiveCollectionRewardReq(m_collectionId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnActivityCampReceiveCollectionReward += OnActivityCampReceiveCollectionRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnActivityCampReceiveCollectionReward -= OnActivityCampReceiveCollectionRewardAck;
	}

	private void OnActivityCampReceiveCollectionRewardAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		RewardList = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
