namespace BlackJack.ProjectU.UI;

public class ActivityVoteGetChipNetTask : NetWorkTaskBase<ActivityVoteGetChipNetTask>
{
	private int m_id;

	public ActivityVoteGetChipNetTask(int _1)
	{
		m_id = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendVoteGetTicketReq(m_id);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnVoteGetTicketAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnVoteGetTicketAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
