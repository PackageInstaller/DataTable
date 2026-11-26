using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopExchange : UIModule, IShopContentModule
{
	private const string L_GRID_VIEW_GOODS = "goodsList";

	private LGridView m_gridViewGoods;

	private TableComponent<GoodsCellExchange> m_tableComponent;

	private List<int> m_goodsIds = new List<int>();

	private bool m_isMall = true;

	private Dictionary<int, float> m_scrollPosByShopId = new Dictionary<int, float>();

	private int m_currentShopId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_gridViewGoods = bind.GetComponent<LGridView>("goodsList");
		m_tableComponent = AddComponent<TableComponent<GoodsCellExchange>>();
		if (m_gridViewGoods != null)
		{
			LGridView gridViewGoods = m_gridViewGoods;
			gridViewGoods.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewGoods.cellOnUseDelegate, new CellOnUseDelegate(OnAddGoodsCell));
		}
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ScGetListShopItems, OnScGetGoodsList);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnResourceChanged);
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("refreshAttr", OnResourceChanged);
	}

	public override void UnBindComponent()
	{
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ScGetListShopItems, OnScGetGoodsList);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnResourceChanged);
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("refreshAttr", OnResourceChanged);
		if (m_gridViewGoods != null && m_currentShopId > 0)
		{
			m_scrollPosByShopId.set_Item(m_currentShopId, m_gridViewGoods.verticalNormalizedPosition);
		}
		base.UnBindComponent();
		if (m_gridViewGoods != null)
		{
			LGridView gridViewGoods = m_gridViewGoods;
			gridViewGoods.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(gridViewGoods.cellOnUseDelegate, new CellOnUseDelegate(OnAddGoodsCell));
		}
	}

	public override void Created()
	{
	}

	public void OnSumTabChanged(int sumTabId)
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		m_isMall = store.IsShopMall(sumTabId);
		if (m_gridViewGoods != null && m_currentShopId > 0 && m_currentShopId != sumTabId)
		{
			m_scrollPosByShopId.set_Item(m_currentShopId, m_gridViewGoods.verticalNormalizedPosition);
		}
		m_currentShopId = sumTabId;
		m_goodsIds.Clear();
		if (m_gridViewGoods != null)
		{
			m_gridViewGoods.totalCount = 0;
			m_gridViewGoods.ReloadData();
		}
	}

	private void OnScGetGoodsList(EShopEvent id, VarList args)
	{
		if (args != null && m_currentShopId > 0 && args.GetInt(0) == m_currentShopId)
		{
			RefreshGoodsList(m_currentShopId);
		}
	}

	private void OnResourceChanged(EBagEvent id, VarList args)
	{
		RefreshAllGoodsCostDisplay();
	}

	private void OnResourceChanged()
	{
		RefreshAllGoodsCostDisplay();
	}

	private void RefreshAllGoodsCostDisplay()
	{
		if (m_tableComponent == null)
		{
			return;
		}
		foreach (GoodsCellExchange item in m_tableComponent)
		{
			item.RefreshCostDisplay();
		}
	}

	private void RefreshGoodsList(int shopId)
	{
		if (m_gridViewGoods != null && m_currentShopId > 0 && m_goodsIds.Count > 0)
		{
			m_scrollPosByShopId.set_Item(m_currentShopId, m_gridViewGoods.verticalNormalizedPosition);
		}
		RefreshFuncRedDot(shopId);
		m_currentShopId = shopId;
		m_goodsIds.Clear();
		if (m_isMall)
		{
			if (TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopId, showErrorTips: false) == null)
			{
				return;
			}
		}
		else if (TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId, showErrorTips: false).rowOffset == 0)
		{
			return;
		}
		ShopStore store = StoreManager.GetStore<ShopStore>();
		if (shopId > 0 && store != null)
		{
			if (m_isMall)
			{
				m_goodsIds.AddRange(store.GetSortedGoodsIdsByOrderAndId(shopId));
			}
			else
			{
				m_goodsIds.AddRange(store.GetSortedShopGoodsIds(shopId));
			}
		}
		if (m_gridViewGoods == null)
		{
			return;
		}
		for (int i = m_goodsIds.Count; i < 12; i++)
		{
			m_goodsIds.Add(-1);
		}
		m_gridViewGoods.totalCount = m_goodsIds.Count;
		m_gridViewGoods.ReloadData();
		if (!m_scrollPosByShopId.TryGetValue(shopId, out var savedPos))
		{
			return;
		}
		TimerMgr.instance.Once((float _) =>
		{
			if (m_gridViewGoods != null)
			{
				m_gridViewGoods.verticalNormalizedPosition = savedPos;
			}
		}, 0.02f);
	}

	private void RefreshFuncRedDot(int shopId)
	{
		switch ((EShopType)shopId)
		{
		case EShopType.Abbys:
			StoreManager.GetStore<AbbysStore>().IsBrowsedAbbysShop = true;
			AzurWorld.RedDotMgr.RefreshRedDot("Abbys_AbbysMainShop_ShopEnter");
			AzurWorld.RedDotMgr.MarkDirty("DungeonEntrustAbbys");
			break;
		case EShopType.EntrustMultiCoop:
			ShopStore.GetStore().SetEntrustShopBrowsed();
			break;
		}
	}

	private void OnAddGoodsCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GoodsCellExchange goodsCellExchange = m_tableComponent.Spawn(cell.gameObject, id);
		if (id < m_goodsIds.Count)
		{
			goodsCellExchange.SetDataFromGoods(m_goodsIds.get_Item(id), m_currentShopId, m_isMall);
		}
		m_gridViewGoods.SetTableComponent(bAdd: true, id, goodsCellExchange);
	}
}
