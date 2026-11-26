using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellPTShopGoodsGroupContent : UIModule
{
	private const string ALPHA_GROUP = "alpha_group";

	protected CanvasGroupBinderWrapFloat m_alphaGroup;

	private const string LIST_GOODS = "list_goods";

	private LList m_listGoods;

	private TableComponent<CellPTShopGoods> m_cellGoods;

	private List<int> m_goodsList;

	private int m_startIndex;

	private int m_shopId;

	private bool m_isUnlock;

	private bool m_isHide;

	private int m_unlockCountdownTimerId = -1;

	private ulong m_needCountDownTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_alphaGroup = new CanvasGroupBinderWrapFloat("alpha_group", bind);
		m_listGoods = bind.GetComponent<LList>("list_goods");
	}

	public override void Created()
	{
		m_cellGoods = AddComponent<TableComponent<CellPTShopGoods>>();
		LList listGoods = m_listGoods;
		listGoods.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listGoods.onAddHandler, new Action<GameObject, int, bool>(OnListAddGoods));
		m_goodsList = new List<int>(10);
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc<LuaTable>("refreshAttr", OnResourceChanged);
	}

	public override void OnClose()
	{
		LList listGoods = m_listGoods;
		listGoods.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listGoods.onAddHandler, new Action<GameObject, int, bool>(OnListAddGoods));
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc<LuaTable>("refreshAttr", OnResourceChanged);
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_isHide)
		{
			m_alphaGroup.Value = 1f;
		}
		m_isHide = false;
	}

	public override void OnHide()
	{
		base.OnHide();
		m_isHide = true;
	}

	public int GetShopId()
	{
		return m_shopId;
	}

	public void OnRefreshData(int index, int shopId, List<int> goodsIdList, int startIndex, int count, bool isShopUnlock)
	{
		m_shopId = shopId;
		m_goodsList = goodsIdList;
		m_startIndex = startIndex;
		m_isUnlock = isShopUnlock;
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(m_shopId);
		OnCheckLockStatus(data);
		m_listGoods.totalCount = count;
		m_listGoods.ReloadData();
	}

	private void OnListAddGoods(GameObject go, int index, bool isAnim)
	{
		CellPTShopGoods cellPTShopGoods = m_cellGoods.Spawn(go, index);
		m_listGoods.SetTableComponent(bAdd: true, index, cellPTShopGoods);
		cellPTShopGoods.SetDataFromGoods(m_goodsList.get_Item(m_startIndex + index), m_shopId, m_isUnlock);
	}

	private void OnResourceChanged(LuaTable playerAttr)
	{
		foreach (CellPTShopGoods cellGood in m_cellGoods)
		{
			cellGood.RefreshCostDisplay();
		}
	}

	private void OnCheckLockStatus(TDShop tdShop)
	{
		m_isUnlock = true;
		_ = string.Empty;
		ulong startTime2;
		if (!string.IsNullOrEmpty(tdShop.unlockCondition))
		{
			m_isUnlock = WorldAdapter.CheckConditionIsComplete(tdShop.unlockCondition, isGroup: true);
			ulong startTime;
			if (!m_isUnlock)
			{
				if (tdShop.unlockConditionDesc != null)
				{
					_ = tdShop.unlockConditionDesc.value;
				}
			}
			else if (AzurWorld.CommonTimeManager.TryGetStartTime(tdShop.timelimit, out startTime) && (double)startTime > TimeUtility.NowServer)
			{
				m_needCountDownTime = startTime;
				TimeUtility.LeftCountdownShow(m_needCountDownTime);
				m_isUnlock = false;
			}
		}
		else if (AzurWorld.CommonTimeManager.TryGetStartTime(tdShop.timelimit, out startTime2) && (double)startTime2 > TimeUtility.NowServer)
		{
			m_isUnlock = false;
			if (tdShop.unlockConditionDesc != null)
			{
				_ = tdShop.unlockConditionDesc.value;
				return;
			}
			m_needCountDownTime = startTime2;
			TimeUtility.LeftCountdownShow(m_needCountDownTime);
		}
	}
}
