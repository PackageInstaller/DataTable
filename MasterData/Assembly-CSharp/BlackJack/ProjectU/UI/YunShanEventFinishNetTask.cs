using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class YunShanEventFinishNetTask : NetWorkTaskBase
{
	private int m_eventId;

	public List<BagItem> CompletedRewards { get; set; }

	public YunShanEventFinishNetTask(int p1)
	{
		m_eventId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendYunShanEventFinishReq(m_eventId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnYunShanEventFinishAck += OnEventFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnYunShanEventFinishAck -= OnEventFinishAck;
	}

	private void OnEventFinishAck(int p1, int p2, List<BagItem> p3)
	{
		if (p2 == m_eventId)
		{
			Result = p1;
			CompletedRewards = p3;
			OnTransactionComplete();
		}
	}
}
