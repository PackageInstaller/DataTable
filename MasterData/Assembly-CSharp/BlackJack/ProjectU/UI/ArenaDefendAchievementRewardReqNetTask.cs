using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArenaDefendAchievementRewardReqNetTask : ArenaNetTask
{
	public List<BagItem> Rewards { get; private set; }

	public int AchievementId { get; private set; }

	public ArenaDefendAchievementRewardReqNetTask(int p1)
	{
		AchievementId = p1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendReceiveDefendAchievementReward(AchievementId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaReceiveDefendAchievementReward += OnArenaReceiveDefendAchievementReward;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaReceiveDefendAchievementReward -= OnArenaReceiveDefendAchievementReward;
	}

	protected void OnArenaReceiveDefendAchievementReward(int p1, int p2, List<BagItem> p3)
	{
		Rewards = p3;
		OnMessageAck(p1);
	}
}
