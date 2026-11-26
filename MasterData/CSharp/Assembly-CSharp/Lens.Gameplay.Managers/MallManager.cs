using System;
using Azur.Gameplay.Core.Play;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Shop;

namespace Lens.Gameplay.Managers;

public class MallManager : BasePlay
{
	protected override void OnCreate()
	{
		StoreManager.GetStore<ShopStore>();
	}

	protected override void OnDispose()
	{
	}

	public ShopStore GetShopStore()
	{
		return StoreManager.GetStore<ShopStore>();
	}

	public bool IsEnterMall()
	{
		return GetShopStore().m_enterMall;
	}

	public bool ShowFashionObtainPage(int itemType, int itemId, Action onClose = null)
	{
		return GetShopStore().ShowSingleDressUpObtainDialog(itemType, itemId, onClose);
	}
}
