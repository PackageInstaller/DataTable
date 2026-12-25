using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetChasmNodeRewardReqNetwork : NetWorkTaskBase
{
	private int m_chasmId;

	private int m_nodeId;

	public List<BagItem> RewardItems { get; private set; }

	public GetChasmNodeRewardReqNetwork(int p1, int p2)
		: base(10f, p2: true, p3: false)
	{
		m_chasmId = p1;
		m_nodeId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetChasmNodeRewardAck += OnGetChasmNodeRewardAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetChasmNodeRewardAck -= OnGetChasmNodeRewardAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return flag | projectUPlayerContext.SendGetChasmNodeRewardReq(m_chasmId, m_nodeId);
	}

	private void OnGetChasmNodeRewardAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		RewardItems = p2;
		OnTransactionComplete();
	}
}
