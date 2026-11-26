using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Shop;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopGift : UIModule, IShopContentModule
{
	private const string L_GRID_VIEW_GOODS = "goodsList";

	private const int MinGoodsSlotCount = 9;

	private LGridView m_gridViewGoods;

	private TableComponent<GoodsCellGift> m_tableComponent;

	private readonly List<int> m_goodsIds = new List<int>();

	private Dictionary<int, float> m_scrollPosByShopId = new Dictionary<int, float>();

	private int m_currentShopId;

	private ShopStore m_shopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_gridViewGoods = bind.GetComponent<LGridView>("goodsList");
		m_tableComponent = AddComponent<TableComponent<GoodsCellGift>>();
		if (m_gridViewGoods != null)
		{
			LGridView gridViewGoods = m_gridViewGoods;
			gridViewGoods.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewGoods.cellOnUseDelegate, new CellOnUseDelegate(OnAddGoodsCell));
		}
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
	}

	public override void UnBindComponent()
	{
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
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

	private void RefreshGoodsList(int shopId)
	{
		if (m_gridViewGoods != null && m_currentShopId > 0 && m_goodsIds.Count > 0)
		{
			m_scrollPosByShopId.set_Item(m_currentShopId, m_gridViewGoods.verticalNormalizedPosition);
		}
		m_currentShopId = shopId;
		m_goodsIds.Clear();
		if (TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopId, showErrorTips: false) == null)
		{
			return;
		}
		m_goodsIds.AddRange(m_shopStore.GetSortedGoodsIdsByOrderAndId(shopId));
		if (m_gridViewGoods == null)
		{
			return;
		}
		for (int i = m_goodsIds.Count; i < 9; i++)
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

	private void OnAddGoodsCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GoodsCellGift goodsCellGift = m_tableComponent.Spawn(cell.gameObject, id);
		if (id < m_goodsIds.Count)
		{
			int num = m_goodsIds.get_Item(id);
			if (num == -1)
			{
				goodsCellGift.SetDataFromGoods(-1, m_currentShopId, id);
			}
			else if (m_shopStore.IsGoodsThePurchaseGoods(num))
			{
				goodsCellGift.SetData(num, m_currentShopId, id);
			}
			else
			{
				goodsCellGift.SetDataFromGoods(num, m_currentShopId, id);
			}
		}
		m_gridViewGoods.SetTableComponent(bAdd: true, id, goodsCellGift);
	}
}
