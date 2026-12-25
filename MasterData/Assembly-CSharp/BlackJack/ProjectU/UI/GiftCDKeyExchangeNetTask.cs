using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class GiftCDKeyExchangeNetTask : NetWorkTaskBase
{
	private string m_cdStr;

	public int ResultDetail { get; protected set; }

	public GiftCDKeyExchangeNetTask(string p1)
	{
		m_autoRetry = false;
		m_cdStr = p1;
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

	private void OnGiftCDKeyExchangeAck(int p1, int p2)
	{
		Result = p1;
		ResultDetail = p2;
		OnTransactionComplete();
	}
}
