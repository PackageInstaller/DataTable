namespace BlackJack.ProjectU.UI;

public class DefendRewardReqNetTask : ArenaNetTask
{
	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendArenaReceiveDefendReward();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnArenaReceiveDefendReward += OnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnArenaReceiveDefendReward -= OnMessageAck;
	}
}
