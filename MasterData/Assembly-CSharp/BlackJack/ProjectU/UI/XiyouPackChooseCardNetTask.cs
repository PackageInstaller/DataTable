using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class XiyouPackChooseCardNetTask : NetWorkTaskBase<XiyouPackChooseCardNetTask>
{
	private readonly List<int> m_indexList;

	public XiyouPackChooseCardNetTask(List<int> _1)
	{
		m_indexList = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouPackChooseCardReq(m_indexList);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiyouPackChooseCardAck += OnFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiyouPackChooseCardAck -= OnFinishAck;
	}

	private void OnFinishAck(int _1, List<int> _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
