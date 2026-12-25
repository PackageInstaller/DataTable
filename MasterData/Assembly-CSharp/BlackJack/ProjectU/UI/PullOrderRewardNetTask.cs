using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class PullOrderRewardNetTask : NetWorkTaskBase
{
	private string m_orderId;

	private long m_sequenceId;

	public OrderReward Reward;

	public PullOrderRewardNetTask(string p1)
	{
		m_orderId = p1;
		byte[] value = Guid.NewGuid().ToByteArray();
		m_sequenceId = BitConverter.ToInt64(value, 0);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnPullOrderRewardAck += OnPullOrderRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPullOrderRewardAck -= OnPullOrderRewardAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPullOrderRewardReq(m_orderId);
	}

	protected void OnPullOrderRewardAck(int p1, string p2, OrderReward p3)
	{
		Result = p1;
		Reward = p3;
		Stop();
	}
}
