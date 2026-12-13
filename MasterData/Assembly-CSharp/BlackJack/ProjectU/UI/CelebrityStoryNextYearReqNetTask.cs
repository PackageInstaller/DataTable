using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CelebrityStoryNextYearReqNetTask : NetWorkTaskBase<CelebrityStoryNextYearReqNetTask>
{
	private readonly int EntryId;

	public CelebrityStoryEventInfo DoEventInfo;

	public CelebrityStoryNextYearReqNetTask(int _1)
	{
		EntryId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCelebrityStoryNextYearReq(EntryId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCelebrityStoryNextYearAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCelebrityStoryNextYearAck -= OnAck;
	}

	private void OnAck(int _1, CelebrityStoryEventInfo _1)
	{
		Result = _1;
		DoEventInfo = _1;
		OnTransactionComplete();
	}
}
