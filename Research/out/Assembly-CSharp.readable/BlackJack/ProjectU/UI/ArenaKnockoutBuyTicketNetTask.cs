namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutBuyTicketNetTask : NetWorkTaskBase
{
	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBuyTicketAck += OnBuyTicketAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBuyTicketAck -= OnBuyTicketAck;
	}

	private void OnBuyTicketAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendJettonBuyReq();
	}
}
