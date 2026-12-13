using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RotaryTableRoundRewardReqNetTask : RotaryTableNetTaskBase<RotaryTableRoundRewardReqNetTask>
{
	private int m_activityId;

	private int m_round;

	public List<BagItem> rewardItems { get; private set; }

	public RotaryTableRoundRewardReqNetTask(int _1, int _1)
	{
		m_activityId = _1;
		m_round = _1;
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

	private void OnReceiveRoundRewardAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		rewardItems = _1;
		OnTransactionComplete();
	}
}
