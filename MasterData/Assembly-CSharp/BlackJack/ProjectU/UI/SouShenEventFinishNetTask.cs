using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SouShenEventFinishNetTask : NetWorkTaskBase<SouShenEventFinishNetTask>
{
	private int m_eventId;

	public List<BagItem> CompletedRewards { get; set; }

	public SouShenEventFinishNetTask(int _1)
	{
		m_eventId = _1;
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

	private void OnEventFinishAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 == m_eventId)
		{
			Result = _1;
			CompletedRewards = _1;
			OnTransactionComplete();
		}
	}
}
