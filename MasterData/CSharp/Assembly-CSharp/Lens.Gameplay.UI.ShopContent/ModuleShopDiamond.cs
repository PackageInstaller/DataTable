using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Shop.ShopContent.GoodsCell;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Shop;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopDiamond : UIModule, IShopContentModule
{
	private const string L_GRID_VIEW_GOODS = "goodsList";

	private const string RECT_GOODS = "goodsListRect";

	private LGridView m_gridViewGoods;

	private TableComponent<GoodsCell_Diamond> m_tableComponent;

	private List<int> m_purchaseIds = new List<int>();

	private int m_shopId;

	public override void Created()
	{
		base.BindComponent();
		m_gridViewGoods = bind.GetComponent<LGridView>("goodsList");
		m_tableComponent = AddComponent<TableComponent<GoodsCell_Diamond>>();
		LGridView gridViewGoods = m_gridViewGoods;
		gridViewGoods.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewGoods.cellOnUseDelegate, new CellOnUseDelegate(OnAddGoodsCell));
		if (EventAdapter<EShopEvent>.instance == null)
		{
			EventAdapter<EShopEvent>.CreateInstance();
		}
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ChangeMainTab, OnMainTabChanged);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.GetRechargeDiamondInfo, GetDiamondInfo);
		m_gridViewGoods.totalCount = 0;
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		if (EventAdapter<EShopEvent>.instance != null)
		{
			EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ChangeMainTab, OnMainTabChanged);
			EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.GetRechargeDiamondInfo, GetDiamondInfo);
		}
		if (m_gridViewGoods != null)
		{
			LGridView gridViewGoods = m_gridViewGoods;
			gridViewGoods.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(gridViewGoods.cellOnUseDelegate, new CellOnUseDelegate(OnAddGoodsCell));
		}
	}

	public void GetDiamondInfo(EShopEvent id, VarList args)
	{
		RefreshGoodsList();
	}

	public void OnSumTabChanged(int sumTabId)
	{
		m_shopId = sumTabId;
		AudioManager.Play("Play_SFX_System_UI_Store_Diamond_Open");
		StoreManager.GetStore<ShopStore>().ReqGetRechargeDiamondInfo();
	}

	private void RefreshGoodsList()
	{
		m_purchaseIds.Clear();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDMallRechargeDiamond> item in TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetInstance())
		{
			list.Add(item.Value.purchaseSdkID);
		}
		list.Sort((int a, int b) => a.CompareTo(b));
		if (list != null && list.Count > 0)
		{
			m_purchaseIds.AddRange(list);
		}
		m_gridViewGoods.totalCount = m_purchaseIds.Count;
	}

	public void OnAddGoodsCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GoodsCell_Diamond goodsCell_Diamond = m_tableComponent.Spawn(cell.gameObject, id);
		if (id < m_purchaseIds.Count)
		{
			int purchaseSDKId = m_purchaseIds.get_Item(id);
			goodsCell_Diamond.SetData(purchaseSDKId, m_shopId, id);
		}
		m_gridViewGoods.SetTableComponent(bAdd: true, id, goodsCell_Diamond);
	}

	public void OnMainTabChanged(EShopEvent id, VarList args)
	{
	}
}
