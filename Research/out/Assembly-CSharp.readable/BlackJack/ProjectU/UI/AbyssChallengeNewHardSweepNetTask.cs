using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class AbyssChallengeNewHardSweepNetTask : NetWorkTaskBase<AbyssChallengeNewHardSweepNetTask>
{
	public int RoundId { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public List<BagItem> MCRewards { get; private set; }

	public AbyssChallengeNewHardSweepNetTask(int p1)
	{
		RoundId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendAbysslChallengeNewHardSweepReq(RoundId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnAbysslChallengeNewHardSweepAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnAbysslChallengeNewHardSweepAck -= OnAck;
	}

	private void OnAck(int p1, List<BagItem> p2, List<BagItem> p3)
	{
		Result = p1;
		Rewards = p2;
		MCRewards = p3;
		OnTransactionComplete();
	}
}
