using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class AbyssChallengeNewHardSweepAccumulateRewardNetTask : NetWorkTaskBase<AbyssChallengeNewHardSweepAccumulateRewardNetTask>
{
	public int RoundId { get; private set; }

	public int SweepTimes { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public AbyssChallengeNewHardSweepAccumulateRewardNetTask(int _1, int _1)
	{
		RoundId = _1;
		SweepTimes = _1;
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

	private void OnAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
