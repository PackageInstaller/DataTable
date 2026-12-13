using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouWayPointEventCompleteNetTask : NetWorkTaskBase<XiYouWayPointEventCompleteNetTask>
{
	private readonly int m_chooseIndex;

	private readonly List<int> m_paramList;

	public XiYouWayPointEventCompleteNetTask(int _1 = 0, List<int> _1 = null)
	{
		m_chooseIndex = _1;
		m_paramList = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouWayPointCompleteEventReq(m_chooseIndex, m_paramList);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiyouWayPointCompleteEventAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiyouWayPointCompleteEventAck -= OnAck;
	}

	private void OnAck(int _1, int _1, List<int> _1, XiyouEventInfo _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
