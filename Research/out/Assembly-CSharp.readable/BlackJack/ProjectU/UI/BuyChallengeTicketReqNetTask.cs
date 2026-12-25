namespace BlackJack.ProjectU.UI;

public class BuyChallengeTicketReqNetTask : ArenaNetTask
{
	public BuyChallengeTicketReqNetTask()
	{
		m_autoRetry = false;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendBuyArenaTicketReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBuyArenaTicketAck += OnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBuyArenaTicketAck -= OnMessageAck;
	}
}
