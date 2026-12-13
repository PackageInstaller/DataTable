using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class GiftCDKeyExchangeNetTask : NetWorkTaskBase
{
	private string m_cdStr;

	public int ResultDetail { get; protected set; }

	public GiftCDKeyExchangeNetTask(string _1)
	{
		m_autoRetry = false;
		m_cdStr = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftCDKeyExchangeAck += OnGiftCDKeyExchangeAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftCDKeyExchangeAck -= OnGiftCDKeyExchangeAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGiftCDKeyExchangeReq(m_cdStr);
	}

	private void OnGiftCDKeyExchangeAck(int _1, int _1)
	{
		Result = _1;
		ResultDetail = _1;
		OnTransactionComplete();
	}
}
