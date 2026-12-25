using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class AccumulateSelectCardReceiveRewardsNetTask : NetWorkTaskBase<AccumulateSelectCardReceiveRewardsNetTask>
{
	private ulong m_instanceId;

	private int m_relatedId;

	private AccumulateSelectCardReceiveRewardType m_receiveRewardType;

	public List<BagItem> Rewards { get; private set; }

	public AccumulateSelectCardReceiveRewardsNetTask(ulong p1, int p2, AccumulateSelectCardReceiveRewardType p3)
	{
		m_instanceId = p1;
		m_relatedId = p2;
		m_receiveRewardType = p3;
	}

	protected override bool StartNetWorking()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return base.StartNetWorking() & projectUPlayerContext.SendAccumulateSelectCardReceiveRewardsReq(m_instanceId, m_relatedId, m_receiveRewardType);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnAccumulateSelectCardReceiveRewardsAck += OnAccumulateSelectCardReceiveRewardsAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnAccumulateSelectCardReceiveRewardsAck -= OnAccumulateSelectCardReceiveRewardsAck;
		}
	}

	private void OnAccumulateSelectCardReceiveRewardsAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Rewards = p2;
		OnTransactionComplete();
	}
}
