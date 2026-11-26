using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleFurnitureShopCostBtn : UIModule
{
	private const string ACTIVE_TIME = "active_time";

	private const string TXT_TIME = "txt_time";

	private const string LIST_COST_TAB = "list_cost_tab";

	private const string ACTIVE_COST_TAB = "active_cost_tab";

	private const string MODULE_BUY_BTN = "module_buy_btn";

	private const string ACTIVE_SOLD_OUT = "active_sold_out";

	private const string ACTIVE_BUY_BTN = "active_buy_btn";

	private GameObjectBinderWrapBool m_activeTime;

	private LTextMeshProUGUIBinderWrap<string> m_txtTime;

	private LListBinderModuleWrap<CellFurnitureShopCostTab> m_listCostTab;

	private GameObjectBinderWrapBool m_activeCostTab;

	private UIBindingBinderWrap<ModuleGoodsBuyBtn> m_moduleBuyBtn;

	private GameObjectBinderWrapBool m_activeSoldOut;

	private GameObjectBinderWrapBool m_activeBuyBtn;

	private int m_shopId;

	private int m_goodsId;

	private bool m_isSoldOut;

	private double m_limitEndTimeStamp;

	private FurnitureShopCostData m_costData;

	private TimerComponent m_timer;

	private Action<FurnitureShopCostData> m_onClickCallback;

	private DataConst.PurchaseType m_payType;

	private List<FurnitureShopCostData> m_costTabList = new List<FurnitureShopCostData>();

	private ShopStore m_shopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeTime = new GameObjectBinderWrapBool("active_time", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_listCostTab = new LListBinderModuleWrap<CellFurnitureShopCostTab>("list_cost_tab", bind, this);
		m_activeCostTab = new GameObjectBinderWrapBool("active_cost_tab", bind);
		m_moduleBuyBtn = new UIBindingBinderWrap<ModuleGoodsBuyBtn>("module_buy_btn", bind, this);
		m_activeSoldOut = new GameObjectBinderWrapBool("active_sold_out", bind);
		m_activeBuyBtn = new GameObjectBinderWrapBool("active_buy_btn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listCostTab.Dispose();
		m_moduleBuyBtn.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_listCostTab.SetOnAddAction(OnRefreshCell);
		m_moduleBuyBtn.Value.OnClickCallback = OnBtnClickBuy;
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyGoods, OnBuyGoods);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyPurchaseGoods, OnBuyGoods);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	private void OnBtnClickBuy(FurnitureShopCostData data)
	{
		if (m_onClickCallback != null || data != null)
		{
			m_onClickCallback(data);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyGoods, OnBuyGoods);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyPurchaseGoods, OnBuyGoods);
		m_timer?.ClearTimer();
		m_onClickCallback = null;
	}

	private void OnBuyGoods(EShopEvent id, VarList args)
	{
		int num = args.GetInt(0);
		int num2 = args.GetInt(1);
		if (num == m_shopId && num2 == m_goodsId)
		{
			UpdateSoldOutStatus();
		}
	}

	public void UpdateSoldOutStatus()
	{
		bool soldOut = m_shopStore.GetGoodsStatus(m_shopId, m_goodsId) == 2;
		SetSoldOut(soldOut);
	}

	private void OnRefreshCell(GameObject obj, int index, bool flag, CellFurnitureShopCostTab cell)
	{
		if (index >= 0 && index < m_costTabList.Count)
		{
			FurnitureShopCostData furnitureShopCostData = m_costTabList.get_Item(index);
			cell.SetCellData(furnitureShopCostData);
			cell.SetSelected(m_payType == furnitureShopCostData.type);
			cell.OnTabCallback = OnClickSwitchCostTab;
		}
	}

	private void OnClickSwitchCostTab(FurnitureShopCostData data)
	{
		m_costData = data;
		m_payType = data.type;
		RefreshBtnBuyInfoUI(data);
		RefreshListSelect();
	}

	private void RefreshListSelect()
	{
		foreach (CellFurnitureShopCostTab item in m_listCostTab.ModuleTable)
		{
			item.SetSelected(m_payType == item.GetPurchaseType());
		}
	}

	private void StartLimitRemainTimer()
	{
		StopLimitRemainTimer();
		if (m_limitEndTimeStamp > TimeUtility.NowServer)
		{
			m_timer.AddTimer("OnTimerUpdateLimitRemainTime", OnTimerUpdateLimitRemainTime, 1f);
			OnTimerUpdateLimitRemainTime();
		}
	}

	private void OnTimerUpdateLimitRemainTime(float dt = 0f)
	{
		if (!(m_limitEndTimeStamp <= 0.0))
		{
			string leftTimeString = TimeUtility.GetLeftTimeString2(m_limitEndTimeStamp);
			SetLimitTimeUI(leftTimeString);
			if (m_limitEndTimeStamp <= TimeUtility.NowServer)
			{
				StopLimitRemainTimer();
			}
		}
	}

	private void SetLimitTimeUI(string timeStr)
	{
		if (bind != null)
		{
			m_txtTime.Value = timeStr;
		}
	}

	private void StopLimitRemainTimer()
	{
		m_timer?.RemoveTimer("OnTimerUpdateLimitRemainTime");
	}

	public void SetLimitEndTime(string endTime)
	{
		if (!string.IsNullOrEmpty(endTime))
		{
			m_limitEndTimeStamp = LuaShitManager.TimeUtil.DoFunc<string, double>("getDateTimeStamp", endTime, LuaCallMode.Direct);
		}
		RefreshLimitEndTime();
	}

	public void SetLimitEndTime(double endTimeStamp)
	{
		m_limitEndTimeStamp = endTimeStamp;
		RefreshLimitEndTime();
	}

	private void RefreshLimitEndTime()
	{
		if (!m_isSoldOut)
		{
			StartLimitRemainTimer();
			if (bind != null)
			{
				m_activeTime.Value = m_limitEndTimeStamp > TimeUtility.NowServer;
			}
		}
	}

	public void SetModuleData(int shopId, int goodsId, double endTimeStamp = 0.0, Action<FurnitureShopCostData> callback = null)
	{
		m_shopId = shopId;
		m_goodsId = goodsId;
		m_onClickCallback = callback;
		m_limitEndTimeStamp = endTimeStamp;
		Refresh();
	}

	private void Refresh()
	{
		if (TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId, showErrorTips: false) != null)
		{
			m_payType = DataConst.PurchaseType.money;
			RefreshMallPayGoods();
		}
		else
		{
			m_payType = DataConst.PurchaseType.diamond;
			RefreshMallGoods();
		}
		RefreshLimitEndTime();
	}

	private void RefreshMallPayGoods()
	{
		if (bind == null)
		{
			return;
		}
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId, showErrorTips: false);
		bool flag = m_shopStore.GetGoodsStatus(m_shopId, m_goodsId) == 2;
		SetSoldOut(flag);
		if (!flag)
		{
			decimal goodsRealPrice = m_shopStore.GetGoodsRealPrice(m_goodsId);
			int costPurchaseDiamondNum = data.costPurchaseDiamondNum;
			m_activeCostTab.Value = false;
			m_costTabList.Clear();
			m_costTabList.Add(new FurnitureShopCostData
			{
				type = DataConst.PurchaseType.money,
				costNum = (int)goodsRealPrice
			});
			if (costPurchaseDiamondNum > 0)
			{
				m_costTabList.Add(new FurnitureShopCostData
				{
					type = DataConst.PurchaseType.diamond,
					costNum = costPurchaseDiamondNum,
					costId = 1
				});
				m_activeCostTab.Value = true;
				m_listCostTab.Count = m_costTabList.Count;
			}
			m_costData = m_costTabList.get_Item(0);
			RefreshBtnBuyInfoUI(m_costData);
		}
	}

	private void RefreshBtnBuyInfoUI(FurnitureShopCostData data)
	{
		m_moduleBuyBtn.Value.SetModuleData(m_goodsId, data);
	}

	private void RefreshMallGoods()
	{
		if (bind != null)
		{
			TDMallGoods data = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(m_goodsId, showErrorTips: false);
			bool flag = m_shopStore.GetGoodsStatus(m_shopId, m_goodsId) == 2;
			SetSoldOut(flag);
			if (!flag)
			{
				RewardData costData = GetCostData(data.costId);
				m_activeCostTab.Value = false;
				m_costData = new FurnitureShopCostData
				{
					type = DataConst.PurchaseType.diamond,
					costNum = costData.itemNum,
					costId = costData.itemId
				};
				RefreshBtnBuyInfoUI(m_costData);
			}
		}
	}

	public void SetSoldOut(bool isSoldOut)
	{
		m_isSoldOut = isSoldOut;
		RefreshSoldOut();
	}

	private void RefreshSoldOut()
	{
		if (bind != null)
		{
			m_activeSoldOut.Value = m_isSoldOut;
			m_activeBuyBtn.Value = !m_isSoldOut;
			m_activeTime.Value = !m_isSoldOut;
			m_activeCostTab.Value = !m_isSoldOut;
		}
	}

	private RewardData GetCostData(List<List<int>> costs)
	{
		if (costs != null && costs.Count > 0 && costs.get_Item(0).Count > 2)
		{
			List<int> list = costs.get_Item(0);
			return new RewardData
			{
				itemType = list.get_Item(0),
				itemId = list.get_Item(1),
				itemNum = list.get_Item(2)
			};
		}
		return default;
	}
}
