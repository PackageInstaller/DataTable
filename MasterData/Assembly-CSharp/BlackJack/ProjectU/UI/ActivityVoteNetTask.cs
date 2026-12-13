using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class ActivityVoteNetTask : NetWorkTaskBase<ActivityVoteNetTask>
{
	private int m_id;

	private Dictionary<int, int> m_itemInfos;

	public ActivityVoteNetTask(int _1, Dictionary<int, int> _1)
	{
		m_id = _1;
		m_itemInfos = _1;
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

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
