using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class AbyssChallengeNewHardSweepNetTask : NetWorkTaskBase<AbyssChallengeNewHardSweepNetTask>
{
	public int RoundId { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public List<BagItem> MCRewards { get; private set; }

	public AbyssChallengeNewHardSweepNetTask(int _1)
	{
		RoundId = _1;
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

	private void OnAck(int _1, List<BagItem> _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		MCRewards = _1;
		OnTransactionComplete();
	}
}
