using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CelebrityStoryStartReqNetTask : NetWorkTaskBase<CelebrityStoryStartReqNetTask>
{
	private readonly int EntryId;

	private readonly List<int> OriginIds;

	private readonly Dictionary<int, int> Props;

	public CelebrityStoryEventInfo DoEventInfo;

	public CelebrityStoryStartReqNetTask(int p1, List<int> p2, Dictionary<int, int> p3)
	{
		EntryId = p1;
		OriginIds = p2;
		Props = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCelebrityStoryStartReq(EntryId, OriginIds, Props);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCelebrityStoryStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCelebrityStoryStartAck -= OnAck;
	}

	private void OnAck(int p1, CelebrityStoryEventInfo p2)
	{
		Result = p1;
		DoEventInfo = p2;
		OnTransactionComplete();
	}
}
