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

	public GetChasmNodeRewardReqNetwork(int _1, int _1)
		: base(10f, true, false)
	{
		m_chasmId = _1;
		m_nodeId = _1;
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

	private void OnGetChasmNodeRewardAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		RewardItems = _1;
		OnTransactionComplete();
	}
}
