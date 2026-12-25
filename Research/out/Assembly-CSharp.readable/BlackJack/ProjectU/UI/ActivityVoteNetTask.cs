using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class ActivityVoteNetTask : NetWorkTaskBase<ActivityVoteNetTask>
{
	private int m_id;

	private Dictionary<int, int> m_itemInfos;

	public ActivityVoteNetTask(int p1, Dictionary<int, int> p2)
	{
		m_id = p1;
		m_itemInfos = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendVoteDoOnceReq(m_id, m_itemInfos);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnVoteDoOnceAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnVoteDoOnceAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
