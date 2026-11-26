using Lens.Gameplay.UI.Shop;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class ShopParser : IServerParser
{
	private ShopStore mShopStore => StoreManager.GetStore<ShopStore>();

	public void OnSocket_6072(int errorCode, SCShopInfoSync rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.HandleBuyNoneMallShopItem(rsp);
		}
	}

	public void OnSocket_6075(int errorCode, SCShopGoodsTipSync rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.HandleShopGoodsTipSync(rsp);
		}
	}

	public void OnSocket_6076(int errorCode, ShopRefreshTimeNtf rsp)
	{
		if (errorCode == 0)
		{
			mShopStore.RegisterShopRedExternal(rsp.datas);
		}
	}

	public void Dispose()
	{
	}
}
