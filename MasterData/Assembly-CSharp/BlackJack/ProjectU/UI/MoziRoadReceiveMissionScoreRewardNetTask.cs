using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MoziRoadReceiveMissionScoreRewardNetTask : MoziRoadNetTaskBase<MoziRoadReceiveMissionScoreRewardNetTask>
{
	public List<BagItem> Rewards { get; private set; }

	public int RewardId { get; private set; }

	public MoziRoadReceiveMissionScoreRewardNetTask(int _1)
	{
		RewardId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMotseReceiveMissionScoreRewardReq(RewardId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMotseReceiveMissionScoreReward += OnReceiveMissonScoreRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMotseReceiveMissionScoreReward -= OnReceiveMissonScoreRewardAck;
	}

	private void OnReceiveMissonScoreRewardAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
