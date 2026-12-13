using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MoziRoadReceiveScoreRewardNetTask : MoziRoadNetTaskBase<MoziRoadReceiveScoreRewardNetTask>
{
	private int m_id;

	public List<BagItem> Rewards { get; private set; }

	public MoziRoadReceiveScoreRewardNetTask(int _1)
	{
		m_id = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMotseReceiveScoreRewardReq(m_id);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMotseReceiveScoreReward += OnReceiveScoreRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMotseReceiveScoreReward -= OnReceiveScoreRewardAck;
	}

	private void OnReceiveScoreRewardAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
