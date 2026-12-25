using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouWayPointEventCompleteNetTask : NetWorkTaskBase<XiYouWayPointEventCompleteNetTask>
{
	private readonly int m_chooseIndex;

	private readonly List<int> m_paramList;

	public XiYouWayPointEventCompleteNetTask(int p1 = 0, List<int> p2 = null)
	{
		m_chooseIndex = p1;
		m_paramList = p2;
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

	private void OnAck(int p1, int p2, List<int> p3, XiyouEventInfo p4)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
