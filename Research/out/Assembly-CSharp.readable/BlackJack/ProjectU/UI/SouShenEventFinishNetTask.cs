using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SouShenEventFinishNetTask : NetWorkTaskBase<SouShenEventFinishNetTask>
{
	private int m_eventId;

	public List<BagItem> CompletedRewards { get; set; }

	public SouShenEventFinishNetTask(int p1)
	{
		m_eventId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenExploreNormalEventFinishReq(m_eventId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenExploreNormalEventFinishAck += OnEventFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenExploreNormalEventFinishAck -= OnEventFinishAck;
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
