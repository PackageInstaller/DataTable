using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouWayPointRewardGetNetTask : NetWorkTaskBase<XiYouWayPointRewardGetNetTask>
{
	private readonly List<XiyouGetRewardReqParam> m_paramList;

	public XiYouWayPointRewardGetNetTask(List<XiyouGetRewardReqParam> p1)
	{
		m_paramList = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouWayPointGetRewardReq(m_paramList);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiyouWayPointGetRewardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiyouWayPointGetRewardAck -= OnAck;
	}

	private void OnAck(int p1, List<XiyouGetRewardReqParam> p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
