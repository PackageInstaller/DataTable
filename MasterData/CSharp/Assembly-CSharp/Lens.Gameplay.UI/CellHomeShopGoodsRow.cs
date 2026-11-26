using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellHomeShopGoodsRow : UIModule
{
	protected const string LIST_GOODS = "list_goods";

	protected LListBinderModuleWrap<CellHomeShopGoods> m_listGoods;

	private List<(int shopId, int goodsId)> m_shopGoodsList;

	private Action<int> m_onSelectItemAction;

	private int m_curSelectGoodsId;

	private bool m_isAnim;

	private bool m_isRefreshType;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listGoods = new LListBinderModuleWrap<CellHomeShopGoods>("list_goods", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listGoods.Dispose();
	}

	public override void Created()
	{
		m_listGoods.SetOnAddAction(OnCellGoodsAdd);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_listGoods.SetOnAddAction(null);
	}

	private void Refresh()
	{
		m_listGoods.Count = ((m_shopGoodsList != null) ? m_shopGoodsList.Count : 0);
	}

	private void OnCellGoodsAdd(GameObject go, int index, bool isAnim, CellHomeShopGoods cell)
	{
		if (cell != null && index >= 0 && index < m_shopGoodsList.Count)
		{
			var (shopId, goodsId) = m_shopGoodsList.get_Item(index);
			cell.SetDataFromGoods(goodsId, shopId, isMall: false, isNumSlider: true, hideDiscountWhenSoldOut: true);
			if (m_isRefreshType)
			{
				cell.SetToAnimationEnding();
			}
		}
	}

	public void SetCellData(List<(int shopId, int goodsId)> goodsList, int curSelectGoodsId, Action<int> onSelectItemAction = null, bool isAnim = false)
	{
		m_shopGoodsList = goodsList;
		m_curSelectGoodsId = curSelectGoodsId;
		m_onSelectItemAction = onSelectItemAction;
		m_isAnim = isAnim;
		Refresh();
	}

	public CellHomeShopGoods GetListCell(int index)
	{
		return (m_listGoods.bindData.obj as LList)?.GetCSharpItemById(index) as CellHomeShopGoods;
	}

	public CellHomeShopGoods GetListCellByGoodsId(int goodsId)
	{
		if (m_shopGoodsList == null)
		{
			return null;
		}
		Dictionary<GameObject, CellHomeShopGoods>.ValueCollection values = m_listGoods.ModuleTable.GetCells().Values;
		if (values.Count == 0)
		{
			return null;
		}
		foreach (CellHomeShopGoods item in values)
		{
			if (item.m_goodsId == goodsId)
			{
				return item;
			}
		}
		return null;
	}

	public int GetIndexByGoodsId(int goodsId)
	{
		if (m_shopGoodsList == null)
		{
			return -1;
		}
		for (int i = 0; i < m_shopGoodsList.Count; i++)
		{
			if (m_shopGoodsList.get_Item(i).Item2 == goodsId)
			{
				return i;
			}
		}
		return -1;
	}

	public void SetRefreshType(bool isRefreshType)
	{
		m_isRefreshType = isRefreshType;
		(m_listGoods.bindData.obj as LList).IsRefreshType = isRefreshType;
	}
}
