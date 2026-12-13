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

	public GiftStoreBuyStoreItemNetTask(ConfigDataGiftStoreItemInfo _1, int _1, string _1 = "")
	{
		m_giftStoreItemGoodsCfg = _1;
		GoodsIDInStore = _1;
		CustomParams = _1;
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

	protected void OnGiftStoreBuyStoreItemAck(int _1, int _1, string _1, long _1)
	{
		Result = _1;
		m_goodsId = _1;
		InstanceId = _1;
		Stop();
	}
}
