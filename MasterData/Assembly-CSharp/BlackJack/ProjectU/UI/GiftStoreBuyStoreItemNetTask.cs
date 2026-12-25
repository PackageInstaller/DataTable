using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GiftStoreBuyStoreItemNetTask : NetWorkTaskBase
{
	public ConfigDataGiftStoreItemInfo m_giftStoreItemGoodsCfg;

	private int m_goodsId;

	public int GoodsIDInStore;

	public string CustomParams { get; private set; }

	public long InstanceId { get; private set; }

	public int GoodsId => m_goodsId;

	public GiftStoreBuyStoreItemNetTask(ConfigDataGiftStoreItemInfo p1, int p2, string p3 = "")
	{
		m_giftStoreItemGoodsCfg = p1;
		GoodsIDInStore = p2;
		CustomParams = p3;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGiftStoreItemBuyAck += OnGiftStoreBuyStoreItemAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftStoreItemBuyAck -= OnGiftStoreBuyStoreItemAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGiftStoreItemBuyReq(m_giftStoreItemGoodsCfg.ID, CustomParams);
	}

	protected void OnGiftStoreBuyStoreItemAck(int p1, int p2, string p3, long p4)
	{
		Result = p1;
		m_goodsId = p2;
		InstanceId = p4;
		Stop();
	}
}
