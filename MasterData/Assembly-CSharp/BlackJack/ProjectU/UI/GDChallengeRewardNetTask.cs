using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDChallengeRewardNetTask : NetWorkTaskBase<GDChallengeRewardNetTask>
{
	private int m_rewardIndex;

	private List<int> m_reqRewardIndexes = new List<int>();

	public List<BagItem> Reward = new List<BagItem>();

	public GDChallengeRewardNetTask(int _1)
	{
		m_rewardIndex = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGDTribulationChallengeGetRewardReq(m_rewardIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGDTribulationChallengeGetRewardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGDTribulationChallengeGetRewardAck -= OnAck;
	}

	private void OnAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		Reward.AddRange(_1);
		OnTransactionComplete();
	}
}
