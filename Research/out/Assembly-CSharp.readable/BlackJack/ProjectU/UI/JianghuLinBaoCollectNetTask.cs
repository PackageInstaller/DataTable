using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JianghuLinBaoCollectNetTask : NetWorkTaskBase
{
	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<BagItem> RewardList { get; private set; }

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCliqueChallengeLinBaoMatCollectReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeLinBaoMatCollectAck += OnSweepAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeLinBaoMatCollectAck -= OnSweepAck;
	}

	private void OnSweepAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		RewardList = new List<BagItem>(p2);
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
