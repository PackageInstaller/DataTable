using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class CellFurnitureShopItem : UIModule
{
	private const string ACTIVE_GOODS_MODULE = "activeGoodsModule";

	private const string ACTIVE_PURCHASE_MODULE = "activePurchaseModule";

	private GameObjectBinderWrapBool m_activeGoodsModule;

	private GameObjectBinderWrapBool m_activePurchaseModule;

	private const string GOODS_MODULE = "goodsModule";

	private const string PURCHASE_MODULE = "purchaseModule";

	private LDynamicModule m_goodsModule;

	private LDynamicModule m_purchaseModule;

	private CellFurnitureGoods m_moduleGoods;

	private CellFurnitureGoodsPurchase m_modulePurchase;

	private int m_index = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goodsModule = bind.GetComponent<LDynamicModule>("goodsModule");
		m_purchaseModule = bind.GetComponent<LDynamicModule>("purchaseModule");
		m_activeGoodsModule = new GameObjectBinderWrapBool("activeGoodsModule", bind);
		m_activePurchaseModule = new GameObjectBinderWrapBool("activePurchaseModule", bind);
	}

	public override void Created()
	{
		if (m_goodsModule != null)
		{
			m_goodsModule.AddToggleModuleDef("CellFurnitureGoods", "UI/Pages/Home/Dorm/HomeFurnitureShop/cellFurnitureGoods");
		}
		if (m_purchaseModule != null)
		{
			m_purchaseModule.AddToggleModuleDef("CellFurnitureGoodsPurchase", "UI/Pages/Home/Dorm/HomeFurnitureShop/cellFurnitureGoodsPurchase");
		}
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			Refresh();
		}
	}

	private void Refresh()
	{
		if (options is CellFurnitureShopItemParams cellFurnitureShopItemParams)
		{
			if (cellFurnitureShopItemParams.isPurchase)
			{
				SetGiftPackData(cellFurnitureShopItemParams);
			}
			else
			{
				SetSingleItemData(cellFurnitureShopItemParams);
			}
			m_activeGoodsModule.Value = !cellFurnitureShopItemParams.isPurchase;
			m_activePurchaseModule.Value = cellFurnitureShopItemParams.isPurchase;
		}
	}

	private void SetGiftPackData(CellFurnitureShopItemParams data)
	{
		m_purchaseModule.SetCurrentModuleByKey(this, "CellFurnitureGoodsPurchase", ELPrefabLoadType.ForceSync, (CellFurnitureGoodsPurchase module) =>
		{
			m_modulePurchase = module;
			m_modulePurchase.SetOptions(data);
		});
		m_goodsModule.SetCurrentModule(null);
	}

	private void SetSingleItemData(CellFurnitureShopItemParams data)
	{
		m_goodsModule.SetCurrentModuleByKey(this, "CellFurnitureGoods", ELPrefabLoadType.ForceSync, (CellFurnitureGoods module) =>
		{
			m_moduleGoods = module;
			m_moduleGoods.SetOptions(data);
		});
		m_purchaseModule.SetCurrentModule(null);
	}

	public int GetIndex()
	{
		return m_index;
	}

	public void SetIndex(int index)
	{
		m_index = index;
	}

	public int GetSlotId()
	{
		if (options is CellFurnitureShopItemParams cellFurnitureShopItemParams)
		{
			return cellFurnitureShopItemParams.slotId;
		}
		return -1;
	}

	public override void OnClose()
	{
		base.OnClose();
	}
}
