using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MoziRoadReceiveMissionScoreRewardNetTask : MoziRoadNetTaskBase<MoziRoadReceiveMissionScoreRewardNetTask>
{
	public List<BagItem> Rewards { get; private set; }

	public int RewardId { get; private set; }

	public MoziRoadReceiveMissionScoreRewardNetTask(int p1)
	{
		RewardId = p1;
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

	private void OnReceiveMissonScoreRewardAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		Rewards = p3;
		OnTransactionComplete();
	}
}
