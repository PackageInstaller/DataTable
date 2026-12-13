using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArenaReceiveLevelRewardReqNetTask : ArenaNetTask
{
	private readonly int m_level;

	private readonly int m_battleMapId;

	public List<BagItem> Rewards { get; private set; }

	public ArenaReceiveLevelRewardReqNetTask(int _1, int _1)
	{
		m_level = _1;
		m_battleMapId = _1;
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

	protected void OnArenaReceiveReward(int _1, int _1, List<BagItem> _1)
	{
		Rewards = _1;
		OnMessageAck(_1);
	}
}
