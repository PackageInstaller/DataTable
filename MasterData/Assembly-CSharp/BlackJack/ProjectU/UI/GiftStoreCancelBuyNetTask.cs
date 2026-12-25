using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GiftStoreCancelBuyNetTask : NetWorkTaskBase
{
	private int m_giftStoreItemId;

	public GiftStoreCancelBuyNetTask(int p1)
	{
		m_giftStoreItemId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGiftStoreItemCancelBuyAck += OnGiftStoreCancelBuyStoreItemAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftStoreItemCancelBuyAck -= OnGiftStoreCancelBuyStoreItemAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGiftStoreCancelBuyReq(m_giftStoreItemId);
	}

	protected void OnGiftStoreCancelBuyStoreItemAck(int p1, int p2)
	{
		Result = p1;
		Stop();
	}
}
