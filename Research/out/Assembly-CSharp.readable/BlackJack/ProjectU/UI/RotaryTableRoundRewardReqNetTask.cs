using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RotaryTableRoundRewardReqNetTask : RotaryTableNetTaskBase<RotaryTableRoundRewardReqNetTask>
{
	private int m_activityId;

	private int m_round;

	public List<BagItem> rewardItems { get; private set; }

	public RotaryTableRoundRewardReqNetTask(int p1, int p2)
	{
		m_activityId = p1;
		m_round = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendDiceRoundRewardClaimReq(m_activityId, m_round);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnReceiveDiceRoundRewardAck += OnReceiveRoundRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnReceiveDiceRoundRewardAck -= OnReceiveRoundRewardAck;
	}

	private void OnReceiveRoundRewardAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		rewardItems = p2;
		OnTransactionComplete();
	}
}
