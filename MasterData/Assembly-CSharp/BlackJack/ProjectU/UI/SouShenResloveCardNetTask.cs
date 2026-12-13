using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class SouShenResloveCardNetTask : NetWorkTaskBase
{
	private List<int> m_cardIdList;

	public SouShenResloveCardNetTask(List<int> _1)
	{
		m_cardIdList = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenCardDecomposeReq(m_cardIdList);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventSouShenCardDecomposeAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventSouShenCardDecomposeAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
