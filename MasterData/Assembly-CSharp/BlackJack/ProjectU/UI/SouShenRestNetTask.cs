using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenRestNetTask : NetWorkTaskBase
{
	private int m_composeCnt;

	public SouShenRestNetTask(int p1)
	{
		m_composeCnt = p1;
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

	private void OnSouShenCardComposeAck(int p1)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
