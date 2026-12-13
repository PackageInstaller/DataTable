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

	public AccumulateSelectCardReceiveRewardsNetTask(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1)
	{
		m_instanceId = _1;
		m_relatedId = _1;
		m_receiveRewardType = _1;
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

	private void OnAccumulateSelectCardReceiveRewardsAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
