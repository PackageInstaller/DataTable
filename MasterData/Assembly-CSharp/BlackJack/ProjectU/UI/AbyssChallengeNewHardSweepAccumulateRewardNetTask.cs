using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class AbyssChallengeNewHardSweepAccumulateRewardNetTask : NetWorkTaskBase<AbyssChallengeNewHardSweepAccumulateRewardNetTask>
{
	public int RoundId { get; private set; }

	public int SweepTimes { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public AbyssChallengeNewHardSweepAccumulateRewardNetTask(int p1, int p2)
	{
		RoundId = p1;
		SweepTimes = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendAbysslChallengeNewHardSweepRewardReq(RoundId, SweepTimes);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnAbysslChallengeNewHardSweepRewardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnAbysslChallengeNewHardSweepRewardAck -= OnAck;
	}

	private void OnAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Rewards = p2;
		OnTransactionComplete();
	}
}
