using System.Collections.Generic;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenDrawCardNetTask : NetWorkTaskBase
{
	private int m_composeCnt;

	public List<int> Cards { get; private set; }

	public SouShenDrawCardNetTask(int p1)
	{
		m_autoRetry = false;
		m_composeCnt = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenCardComposeReq(m_composeCnt);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenCardComposeAck += OnSouShenCardComposeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenCardComposeAck -= OnSouShenCardComposeAck;
	}

	private void OnSouShenCardComposeAck(int p1, List<int> p2)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		Cards = p2;
		OnTransactionComplete();
	}
}
