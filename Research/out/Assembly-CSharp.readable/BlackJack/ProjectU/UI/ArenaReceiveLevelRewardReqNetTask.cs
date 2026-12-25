using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArenaReceiveLevelRewardReqNetTask : ArenaNetTask
{
	private readonly int m_level;

	private readonly int m_battleMapId;

	public List<BagItem> Rewards { get; private set; }

	public ArenaReceiveLevelRewardReqNetTask(int p1, int p2)
	{
		m_level = p1;
		m_battleMapId = p2;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaReceiveLevelReward(m_level, m_battleMapId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaReceiveLevelReward += OnArenaReceiveReward;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaReceiveLevelReward -= OnArenaReceiveReward;
	}

	protected void OnArenaReceiveReward(int p1, int p2, List<BagItem> p3)
	{
		Rewards = p3;
		OnMessageAck(p1);
	}
}
