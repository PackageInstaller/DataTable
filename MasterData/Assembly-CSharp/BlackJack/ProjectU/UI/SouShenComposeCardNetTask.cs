using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenComposeCardNetTask : NetWorkTaskBase
{
	private int m_cardId;

	public SouShenComposeCardNetTask(int _1)
	{
		m_autoRetry = false;
		m_cardId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenComposeCardReq(m_cardId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenComposeCardAck += OnNetTaskAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenComposeCardAck -= OnNetTaskAck;
	}

	private void OnNetTaskAck(int _1, int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
