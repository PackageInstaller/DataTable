using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CelebrityStoryStartReqNetTask : NetWorkTaskBase<CelebrityStoryStartReqNetTask>
{
	private readonly int EntryId;

	private readonly List<int> OriginIds;

	private readonly Dictionary<int, int> Props;

	public CelebrityStoryEventInfo DoEventInfo;

	public CelebrityStoryStartReqNetTask(int _1, List<int> _1, Dictionary<int, int> _1)
	{
		EntryId = _1;
		OriginIds = _1;
		Props = _1;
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

	private void OnAck(int _1, CelebrityStoryEventInfo _1)
	{
		Result = _1;
		DoEventInfo = _1;
		OnTransactionComplete();
	}
}
