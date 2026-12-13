using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenRestNetTask : NetWorkTaskBase
{
	private int m_composeCnt;

	public SouShenRestNetTask(int _1)
	{
		m_composeCnt = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenGuildHallRestReq(m_composeCnt);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventSouShenRestAck += OnSouShenCardComposeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventSouShenRestAck -= OnSouShenCardComposeAck;
	}

	private void OnSouShenCardComposeAck(int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
