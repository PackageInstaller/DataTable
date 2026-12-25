using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArenaVictoryPointsRewardGainReqNetTask : ArenaNetTask
{
	public readonly int m_rewardIndex;

	public List<BagItem> BagRewards { get; protected set; }

	public ArenaVictoryPointsRewardGainReqNetTask(int p1)
	{
		m_rewardIndex = p1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaVictoryPointsRewardGainReq(m_rewardIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaVictoryPointsRewardGainAck += OnArenaVictoryPointsRewardGain;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaVictoryPointsRewardGainAck -= OnArenaVictoryPointsRewardGain;
	}

	protected void OnArenaVictoryPointsRewardGain(int p1, List<BagItem> p2)
	{
		BagRewards = p2;
		OnMessageAck(p1);
	}
}
