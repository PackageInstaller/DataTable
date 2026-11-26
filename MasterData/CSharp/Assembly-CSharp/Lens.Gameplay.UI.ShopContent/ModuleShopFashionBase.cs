using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Shop;
using UnityEngine;

namespace Lens.Gameplay.UI.ShopContent;

public abstract class ModuleShopFashionBase<TCell> : UIModule, IShopContentModule where TCell : GoodsCell_Fashion
{
	private const string L_GRID_VIEW_GOODS = "goodsList";

	private const string EMPTY_ACTIVE = "active_emptyShop";

	private const string SHOP_ACTIVE = "active_shopList";

	private const string RECT_GOODS = "goodsListRect";

	private const int MIN_GOODS_SLOT_COUNT = 4;

	protected const string GOODS_SCROLL_LIST = "goodsScrollList";

	protected LList m_wideList;

	private TableComponent<GoodsCell_VehicleFashion> m_tableVehicleComponent;

	private LGridView m_gridViewGoods;

	private RectTransform m_rectGoods;

	private TableComponent<TCell> m_tableComponent;

	private readonly List<int> m_goodsIds = new List<int>();

	private GameObjectBinderWrapBool m_emptyActive;

	private GameObjectBinderWrapBool m_shopActive;

	private int m_shopId;

	public override void Created()
	{
		base.BindComponent();
		m_gridViewGoods = bind.GetComponent<LGridView>("goodsList");
		m_rectGoods = bind.GetComponent<RectTransform>("goodsListRect");
		m_tableComponent = AddComponent<TableComponent<TCell>>();
		m_emptyActive = new GameObjectBinderWrapBool("active_emptyShop", bind);
		m_shopActive = new GameObjectBinderWrapBool("active_shopList", bind);
		if (m_gridViewGoods != null)
		{
			LGridView gridViewGoods = m_gridViewGoods;
			gridViewGoods.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewGoods.cellOnUseDelegate, new CellOnUseDelegate(OnAddGoodsCell));
		}
		m_wideList = bind.GetComponent<LList>("goodsScrollList");
		if (m_wideList != null)
		{
			LList wideList = m_wideList;
			wideList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(wideList.onAddHandler, new Action<GameObject, int, bool>(OnAddWideCell));
		}
		m_tableVehicleComponent = AddComponent<TableComponent<GoodsCell_VehicleFashion>>();
		if (EventAdapter<EShopEvent>.instance == null)
		{
			EventAdapter<EShopEvent>.CreateInstance();
		}
		EventAdapter<EShopEvent>.instance?.RegisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		if (m_gridViewGoods != null)
		{
			LGridView gridViewGoods = m_gridViewGoods;
			gridViewGoods.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(gridViewGoods.cellOnUseDelegate, new CellOnUseDelegate(OnAddGoodsCell));
		}
		if (m_wideList != null)
		{
			LList wideList = m_wideList;
			wideList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(wideList.onAddHandler, new Action<GameObject, int, bool>(OnAddWideCell));
		}
		EventAdapter<EShopEvent>.instance?.UnregisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
	}

	public void OnSumTabChanged(int sumTabId)
	{
		m_shopId = sumTabId;
	}

	private void OnScGetGoodsList(EShopEvent id, VarList args)
	{
		if (args != null && m_shopId > 0 && args.GetInt(0) == m_shopId)
		{
			RefreshGoodsList(m_shopId);
		}
	}

	private void RefreshGoodsList(int shopId)
	{
		m_goodsIds.Clear();
		ShopStore shopStore = StoreManager.GetStore<ShopStore>();
		List<int> shopFullGoodsList = shopStore.GetShopFullGoodsList(shopId);
		m_emptyActive.Value = shopFullGoodsList.Count == 0;
		m_shopActive.Value = shopFullGoodsList.Count != 0;
		if (shopFullGoodsList.Count == 0)
		{
			return;
		}
		shopFullGoodsList.Sort((int a, int b) =>
		{
			TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(a, showErrorTips: false);
			TDMallPayGoods data2 = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(b, showErrorTips: false);
			int goodLeftBuyTime = shopStore.GetGoodLeftBuyTime(a);
			int goodLeftBuyTime2 = shopStore.GetGoodLeftBuyTime(b);
			int num2 = (goodLeftBuyTime == 0).CompareTo(goodLeftBuyTime2 == 0);
			if (num2 != 0)
			{
				return num2;
			}
			return (data.order != data2.order) ? data.order.CompareTo(data2.order) : a.CompareTo(b);
		});
		m_goodsIds.AddRange(shopFullGoodsList);
		for (int num = m_goodsIds.Count; num < 4; num++)
		{
			m_goodsIds.Add(-1);
		}
		if (m_gridViewGoods != null)
		{
			m_gridViewGoods.totalCount = m_goodsIds.Count;
			m_gridViewGoods.ReloadData();
		}
		else if (m_wideList != null)
		{
			m_wideList.totalCount = m_goodsIds.Count;
			m_wideList.ReloadData();
		}
	}

	private void OnAddGoodsCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		TCell val = m_tableComponent.Spawn(cell.gameObject, id);
		if (id < m_goodsIds.Count)
		{
			int goodsPurchaseId = m_goodsIds.get_Item(id);
			val.SetData(goodsPurchaseId, m_shopId);
		}
		m_gridViewGoods.SetTableComponent(bAdd: true, id, val);
	}

	private void OnAddWideCell(GameObject go, int index, bool isAnim)
	{
		GoodsCell_VehicleFashion goodsCell_VehicleFashion = m_tableVehicleComponent.Spawn(go, index);
		if (index < m_goodsIds.Count)
		{
			int goodsPurchaseId = m_goodsIds.get_Item(index);
			goodsCell_VehicleFashion.SetData(goodsPurchaseId, m_shopId);
		}
		m_wideList.SetTableComponent(bAdd: true, index, goodsCell_VehicleFashion);
	}
}
