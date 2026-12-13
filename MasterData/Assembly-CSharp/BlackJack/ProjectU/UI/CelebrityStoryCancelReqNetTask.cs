namespace BlackJack.ProjectU.UI;

public class CelebrityStoryCancelReqNetTask : NetWorkTaskBase<CelebrityStoryCancelReqNetTask>
{
	private readonly int EntryId;

	public CelebrityStoryCancelReqNetTask(int _1)
	{
		EntryId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCelebrityStoryCancelReq(EntryId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCelebrityStoryCancelAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCelebrityStoryCancelAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
