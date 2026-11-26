using System;
using System.Collections.Generic;
using System.Globalization;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class GoodsCellGift : GoodsCellBase
{
	private double m_deadTime;

	private int m_countdownTimerId = -1;

	protected List<int> m_unlockProgress;

	private const string SHOP_TAG = "shopTag";

	private const string ACTIVE_CELL_TAG = "active_cellShopTag";

	private const string ROOT_ACTIVE = "active_root";

	private const string EMPTY_ACTIVE = "active_empty";

	private const string ACTIVE_STOCK = "active_stock";

	private const string NEWTAG_ACTIVE = "active_newTag";

	private const string ACTIVE_STATUS = "active_status";

	private const string CTRL_BTN_COST = "ctrl_btnCost";

	private const string CTRL_SOLD = "ctrl_sold";

	private const string ON_CLICK_COST = "onClick_cost";

	private UIBindingBinderWrap<ShopTagItem> m_shopTag;

	private GameObjectBinderWrapBool m_activeCellTag;

	private GameObjectBinderWrapBool m_rootActive;

	private GameObjectBinderWrapBool m_emptyActive;

	private GameObjectBinderWrapBool m_activeStock;

	private GameObjectBinderWrapBool m_newTagActive;

	private GameObjectBinderWrapBool m_activeStatus;

	private ShopTagItem m_shopTagModule;

	private LUIStateController m_ctrlBtnCost;

	private LUIStateController m_ctrlSold;

	private LButtonBinderWrap<UnityAction> m_onClickCost;

	private const string BtnCostStatusLock = "lock";

	private const string BtnCostStatusFree = "free";

	private const string BtnCostStatusRmb = "rmb";

	private readonly int CUSTOM_TERM_REFRESH_TIME = 6;

	public int GoodsId { get; private set; }

	public bool IsPurchase { get; private set; }

	public int ShopId { get; private set; }

	public int SlotId { get; private set; }

	private ShopStore mShopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_shopTag = new UIBindingBinderWrap<ShopTagItem>("shopTag", bind, this);
		m_activeCellTag = new GameObjectBinderWrapBool("active_cellShopTag", bind);
		m_rootActive = new GameObjectBinderWrapBool("active_root", bind);
		m_emptyActive = new GameObjectBinderWrapBool("active_empty", bind);
		m_activeStock = new GameObjectBinderWrapBool("active_stock", bind);
		m_newTagActive = new GameObjectBinderWrapBool("active_newTag", bind);
		m_activeStatus = new GameObjectBinderWrapBool("active_status", bind);
		m_ctrlBtnCost = bind.GetComponent<LUIStateController>("ctrl_btnCost");
		m_ctrlSold = bind.GetComponent<LUIStateController>("ctrl_sold");
		m_onClickCost = new LButtonBinderWrap<UnityAction>("onClick_cost", bind);
		m_onClickCost.Add = OnItemClicked;
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.GetMallSDKInfo, OnGetMallSDKInfo);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.GetSingleGoodsInfo, OnBuyGoodsRefresh);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		StopCountdown();
		m_onClickCost.Remove = OnItemClicked;
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.GetMallSDKInfo, OnGetMallSDKInfo);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.GetSingleGoodsInfo, OnBuyGoodsRefresh);
		m_shopTag.Dispose();
	}

	public override void Created()
	{
		m_shopTagModule = m_shopTag.Value;
		m_activeCellTag.Value = true;
	}

	public void SetData(int goodsPurchaseId, int shopId = 0, int slotId = 0)
	{
		StopCountdown();
		GoodsId = goodsPurchaseId;
		IsPurchase = true;
		ShopId = shopId;
		SlotId = slotId;
		m_rootActive.Value = goodsPurchaseId != -1;
		m_emptyActive.Value = goodsPurchaseId == -1;
		if (goodsPurchaseId == -1)
		{
			m_unlockProgress = null;
			return;
		}
		m_unlockProgress = null;
		(ulong, bool) goodsLatestTime = StoreManager.GetStore<ShopStore>().GetGoodsLatestTime(GoodsId);
		m_deadTime = ((goodsLatestTime.Item1 != 0) ? ((double)goodsLatestTime.Item1) : 0.0);
		ApplyPurchaseDisplay();
		if (m_deadTime > 0.0 && m_deadTime >= TimeUtility.NowServer)
		{
			StartCountdown();
		}
	}

	public void SetDataFromGoods(int goodsId, int shopId = 0, int slotId = 0, List<int> unlockProgress = null)
	{
		StopCountdown();
		GoodsId = goodsId;
		IsPurchase = false;
		ShopId = shopId;
		SlotId = slotId;
		m_rootActive.Value = goodsId != -1;
		m_emptyActive.Value = goodsId == -1;
		if (goodsId == -1)
		{
			m_unlockProgress = null;
			m_activeStatus.Value = false;
			return;
		}
		m_unlockProgress = unlockProgress;
		(ulong, bool) goodsLatestTime = StoreManager.GetStore<ShopStore>().GetGoodsLatestTime(GoodsId);
		m_deadTime = ((goodsLatestTime.Item1 != 0) ? ((double)goodsLatestTime.Item1) : 0.0);
		ApplyGoodsDisplay();
		if (m_deadTime > 0.0 && m_deadTime >= TimeUtility.NowServer)
		{
			StartCountdown();
		}
	}

	private void ApplyPurchaseDisplay()
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(GoodsId, showErrorTips: false);
		string itemIcon = ((data.icon != null && data.icon.Length != 0) ? data.icon[0] : string.Empty);
		string name = data.goodsName?.value ?? string.Empty;
		string goodsDisplayPrice = store.GetGoodsDisplayPrice(GoodsId);
		bool flag = m_deadTime > 0.0;
		string refreshTime = (flag ? GetCountdownText(m_deadTime) : string.Empty);
		int goodsStatus = store.GetGoodsStatus(ShopId, GoodsId);
		bool flag2 = goodsStatus == 1;
		bool flag3 = goodsStatus == 2;
		bool flag4 = false;
		string lockText = ((flag2 && !string.IsNullOrEmpty(data.commonCondition)) ? WorldAdapter.GetConditionTipDesc(data.commonCondition, isGroup: true) : string.Empty);
		PlayerMallGoods singleGoodsInfoByParams = store.GetSingleGoodsInfoByParams(ShopId, GoodsId);
		int remainPurchaseNum = Mathf.Max(0, data.goodsNum - (int)(singleGoodsInfoByParams?.currPurchaseNum ?? 0));
		string text = GetSPLimitType(remainPurchaseNum, data.goodsNum);
		if (text == string.Empty)
		{
			text = GetStockText(data.limitTxt, remainPurchaseNum, data.goodsNum);
		}
		bool value = IsStockLimited(data.limitTxt, data.goodsNum);
		bool flag5 = data.specialPrice > 0 && goodsDisplayPrice != TDWordsTable.GetValue("ui_mallshop_not_sdk_btntext");
		string specialPrice = string.Empty;
		if (flag5)
		{
			specialPrice = store.GetLinePriceByGoodsId(GoodsId);
		}
		SetDisplay(itemIcon, name, goodsDisplayPrice, null, flag, refreshTime, flag3, flag2, text, flag4, currencyActive: false, flag5, specialPrice);
		m_activeStock.Value = value;
		SetDisplayState(flag3, flag2, text ?? string.Empty, flag4, lockText);
		m_activeStatus.Value = flag2 | flag3 | flag4;
		SetGiftCellItemBg(data.rarity);
		RefreshTagStatus(data.specialTips);
		m_newTagActive.Value = data.redDots > 0 && !flag2 && !flag3 && store.GetReddotStatus(GoodsId);
		RefreshBtnCostControl();
		RefreshSoldControl();
	}

	private void ApplyGoodsDisplay()
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		TDMallGoods data = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(GoodsId, showErrorTips: false);
		PlayerMallGoods singleGoodsInfoByParams = store.GetSingleGoodsInfoByParams(ShopId, GoodsId);
		string goodsIcon = GetGoodsIcon(GoodsId, data);
		string name = data.goodsName?.value ?? string.Empty;
		string goodsCostDisplayWithEnoughColor = GetGoodsCostDisplayWithEnoughColor(data);
		string currencyIcon = GetCurrencyIcon(data);
		bool currencyActive = data.costId != null && data.costId.Count == 1 && data.costId.get_Item(0).Count >= 3 && data.costId.get_Item(0).get_Item(2) > 0;
		bool flag = m_deadTime > 0.0;
		string refreshTime = (flag ? GetCountdownText(m_deadTime) : string.Empty);
		int goodsStockNum = store.GetGoodsStockNum(ShopId, GoodsId);
		string text = GetSPLimitType(goodsStockNum, data.goodsNum);
		if (text == string.Empty)
		{
			text = GetStockText(data.limitTxt, goodsStockNum, data.goodsNum);
		}
		bool value = IsStockLimited(data.limitTxt, data.goodsNum);
		int num = ((data.costId != null && data.costId.Count > 0 && data.costId.get_Item(0) != null && data.costId.get_Item(0).Count >= 3) ? data.costId.get_Item(0).get_Item(2) : 0);
		bool flag2 = data.specialPrice > 0 && num > 0;
		string specialPrice = string.Empty;
		if (flag2)
		{
			specialPrice = Math.Ceiling((decimal)num * 10000m / (decimal)(10000 - data.specialPrice)).ToString(CultureInfo.InvariantCulture);
		}
		int goodsStatus = store.GetGoodsStatus(ShopId, GoodsId);
		bool flag3 = goodsStatus == 1;
		bool flag4 = goodsStatus == 2;
		bool flag5 = false;
		SetDisplay(goodsIcon, name, goodsCostDisplayWithEnoughColor, currencyIcon, flag, refreshTime, flag4, flag3, text, flag5, currencyActive, flag2, specialPrice);
		m_activeStock.Value = value;
		List<int> unlockProgress = BuildUnlockProgressList(singleGoodsInfoByParams?.unlockProgresses);
		string lockText = (flag3 ? GetLockText(data.unlockParam, data.unlockDesc, unlockProgress) : string.Empty);
		SetDisplayState(flag4, flag3, text ?? string.Empty, flag5, lockText);
		m_activeStatus.Value = flag3 | flag4 | flag5;
		SetGiftCellItemBg(data.rarity);
		RefreshTagStatus(data.specialTips);
		m_newTagActive.Value = data.redDots > 0 && !flag3 && !flag4 && store.GetReddotStatus(GoodsId);
		if ((data.redDots > 0) & flag4)
		{
			store.TryCleanReddotByClick(GoodsId);
		}
		RefreshBtnCostControl();
		RefreshSoldControl();
	}

	private void SetGiftCellItemBg(int rarity)
	{
		SetItemBg($"UI/Texture/SpecialShop/Frame/tex_store_gift_frame_{rarity}.png");
	}

	private void RefreshBtnCostControl()
	{
		m_ctrlBtnCost.SetToUIState(ResolveBtnCostStatusName());
	}

	private string ResolveBtnCostStatusName()
	{
		if (GoodsId < 0 || !m_rootActive.Value)
		{
			return "lock";
		}
		int goodsStatus = StoreManager.GetStore<ShopStore>().GetGoodsStatus(ShopId, GoodsId);
		if (goodsStatus == 1 || goodsStatus == 2)
		{
			return "lock";
		}
		return ResolveBtnCostFreeOrRmb();
	}

	private void RefreshSoldControl()
	{
		m_ctrlSold.SetToUIState(ResolveSoldStatusName());
	}

	private string ResolveSoldStatusName()
	{
		if (GoodsId < 0 || !m_rootActive.Value)
		{
			return "free";
		}
		return ResolveBtnCostFreeOrRmb();
	}

	private string ResolveBtnCostFreeOrRmb()
	{
		if (IsPurchase)
		{
			TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(GoodsId, showErrorTips: false);
			if (data.costPurchaseDiamondNum > 0)
			{
				return "rmb";
			}
			if (data.purchaseSdkID > 0)
			{
				return "rmb";
			}
			return "free";
		}
		TDMallGoods data2 = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(GoodsId, showErrorTips: false);
		if (data2.costId == null || data2.costId.Count == 0)
		{
			return "free";
		}
		List<int> list = data2.costId.get_Item(0);
		if (list == null || list.Count < 3)
		{
			return "free";
		}
		if (list.get_Item(2) > 0)
		{
			return "rmb";
		}
		return "free";
	}

	private static bool IsStockLimited(LangString limitTxt, int stockNum)
	{
		if (stockNum <= 0)
		{
			return false;
		}
		return !string.IsNullOrEmpty(limitTxt?.value);
	}

	private static List<int> BuildUnlockProgressList(uint[] progresses)
	{
		if (progresses == null || progresses.Length == 0)
		{
			return null;
		}
		List<int> list = new List<int>(progresses.Length);
		for (int i = 0; i < progresses.Length; i++)
		{
			list.Add((int)progresses[i]);
		}
		return list;
	}

	protected static bool IsCommonConditionComplete(string commonCondition)
	{
		if (string.IsNullOrEmpty(commonCondition))
		{
			return true;
		}
		return WorldAdapter.CheckConditionIsComplete(commonCondition, isGroup: true);
	}

	protected static bool IsLockedByUnlockParam(List<int> unlockParam, List<int> unlockProgress)
	{
		if (unlockParam == null || unlockParam.Count == 0)
		{
			return false;
		}
		if (unlockProgress == null)
		{
			return true;
		}
		for (int i = 0; i < unlockParam.Count; i++)
		{
			int num = unlockParam.get_Item(i);
			if (((i < unlockProgress.Count) ? unlockProgress.get_Item(i) : 0) < num)
			{
				return true;
			}
		}
		return false;
	}

	private static string GetLockText(List<int> unlockParam, List<LangString> unlockDesc, List<int> unlockProgress)
	{
		if (unlockParam == null || unlockDesc == null || unlockParam.Count == 0 || unlockDesc.Count == 0)
		{
			return string.Empty;
		}
		if (unlockProgress == null)
		{
			string text = unlockDesc.get_Item(0)?.value;
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			try
			{
				return string.Format(text, unlockParam.get_Item(0));
			}
			catch
			{
				return text;
			}
		}
		for (int i = 0; i < unlockParam.Count && i < unlockDesc.Count; i++)
		{
			int num = unlockParam.get_Item(i);
			if (((i < unlockProgress.Count) ? unlockProgress.get_Item(i) : 0) < num)
			{
				string text2 = unlockDesc.get_Item(i)?.value;
				if (string.IsNullOrEmpty(text2))
				{
					return string.Empty;
				}
				try
				{
					return string.Format(text2, num);
				}
				catch
				{
					return text2;
				}
			}
		}
		return string.Empty;
	}

	private static string GetGoodsIcon(int goodsId, TDMallGoods data)
	{
		if (data.icon != null && data.icon.Length != 0 && !string.IsNullOrEmpty(data.icon[0]))
		{
			return data.icon[0];
		}
		string text = data.item ?? string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		RewardData firstRewardData = RewardUtil.GetFirstRewardData(text);
		if (firstRewardData.itemType == 0 && firstRewardData.itemId == 0)
		{
			return string.Empty;
		}
		return RewardUtil.GetRewardIcon(firstRewardData);
	}

	private static string GetGoodsCostDisplayWithEnoughColor(TDMallGoods data)
	{
		List<List<int>> costId = data.costId;
		if (costId == null || costId.Count == 0)
		{
			return TDWordsTable.GetValue("ui_ModuleShopExchange_freeRedeem_btntext");
		}
		List<int> list = costId.get_Item(0);
		if (list == null || list.Count < 3)
		{
			return TDWordsTable.GetValue("ui_ModuleShopExchange_freeRedeem_btntext");
		}
		int num = list.get_Item(2);
		string key = num.ToString();
		string colorKey = "#FFF3D4";
		if (num > 0 && LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", list.get_Item(0), list.get_Item(1)) < num)
		{
			colorKey = "#FF5E63";
		}
		return GameUtil.FillColor(key, colorKey);
	}

	private static string GetCurrencyIcon(TDMallGoods data)
	{
		if (data.costId == null || data.costId.Count == 0 || data.costId.get_Item(0).Count < 2)
		{
			return string.Empty;
		}
		int num = data.costId.get_Item(0).get_Item(0);
		int num2 = data.costId.get_Item(0).get_Item(1);
		if (num == 0 && num2 == 0)
		{
			return string.Empty;
		}
		return RewardUtil.GetRewardIcon(new RewardData
		{
			itemType = num,
			itemId = num2,
			itemNum = 0
		});
	}

	public string GetSPLimitType(int remainPurchaseNum, int stockNum)
	{
		if (IsPurchase && TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(GoodsId, showErrorTips: false).refreshType == CUSTOM_TERM_REFRESH_TIME)
		{
			(ulong, bool) goodsLatestTime = StoreManager.GetStore<ShopStore>().GetGoodsLatestTime(GoodsId);
			if (goodsLatestTime.Item1 != 0 && !goodsLatestTime.Item2)
			{
				return string.Format(TDWordsTable.GetData("ui_mallshop_buytimes").words.value, remainPurchaseNum, stockNum);
			}
		}
		return string.Empty;
	}

	protected static string GetStockText(LangString limitTxt, int remainPurchaseNum, int stockNum)
	{
		if (limitTxt == null || limitTxt.value == null)
		{
			return string.Empty;
		}
		string value = limitTxt.value;
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		try
		{
			return string.Format(value, remainPurchaseNum, stockNum);
		}
		catch
		{
			return value;
		}
	}

	private static string GetCountdownText(double deadTime)
	{
		return TimeUtility.LeftCountdownShow(deadTime, TimeUtility.LeftCountdownShowType.MALL_WORD);
	}

	private void StopCountdown()
	{
		if (m_countdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_countdownTimerId);
			m_countdownTimerId = -1;
		}
	}

	private void StartCountdown()
	{
		if (m_countdownTimerId < 0)
		{
			m_countdownTimerId = TimerMgr.instance.Repeat(OnCountdownTick, 1f);
		}
	}

	private void OnCountdownTick(float _)
	{
		if (m_deadTime <= 0.0)
		{
			StopCountdown();
			return;
		}
		double nowServer = TimeUtility.NowServer;
		if (m_deadTime <= nowServer)
		{
			StopCountdown();
			SetCountdownDisplay(show: false, string.Empty);
		}
		else
		{
			SetCountdownDisplay(show: true, GetCountdownText(m_deadTime));
		}
	}

	protected override void OnItemClicked()
	{
		if (ShopId > 0 && GoodsId > 0)
		{
			ShopStore store = StoreManager.GetStore<ShopStore>();
			store.OpenBuyTipModel(GoodsId);
			store.ClickMallGiftStaticPoint(GoodsId);
			ClearNewTagReddot(store);
		}
	}

	private void ClearNewTagReddot(ShopStore shopStore)
	{
		if (m_newTagActive.Value && !IsFreeWithRemaining(shopStore))
		{
			m_newTagActive.Value = false;
			shopStore.TryCleanReddotByClick(GoodsId);
		}
	}

	private bool IsFreeWithRemaining(ShopStore shopStore)
	{
		if (IsPurchase)
		{
			TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(GoodsId, showErrorTips: false);
			if (data.redDots <= 0 || data.costPurchaseDiamondNum > 0 || data.purchaseSdkID > 0)
			{
				return false;
			}
			PlayerMallGoods singleGoodsInfoByParams = shopStore.GetSingleGoodsInfoByParams(ShopId, GoodsId);
			return Mathf.Max(0, data.goodsNum - (int)(singleGoodsInfoByParams?.currPurchaseNum ?? 0)) > 0;
		}
		TDMallGoods data2 = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(GoodsId, showErrorTips: false);
		if (data2.redDots <= 0)
		{
			return false;
		}
		if (data2.costId == null || data2.costId.Count == 0 || data2.costId.get_Item(0) == null || data2.costId.get_Item(0).Count < 3 || data2.costId.get_Item(0).get_Item(2) <= 0)
		{
			return shopStore.GetGoodsStockNum(ShopId, GoodsId) > 0;
		}
		return false;
	}

	protected override void BuyGoodsSuccess(int shopId, int goodsId)
	{
		if (shopId == ShopId && goodsId == GoodsId)
		{
			if (IsPurchase)
			{
				SetData(GoodsId, ShopId, SlotId);
			}
			else
			{
				SetDataFromGoods(GoodsId, ShopId, SlotId, m_unlockProgress);
			}
			ClearReddotIfFreeExhausted();
		}
	}

	private void OnBuyGoodsRefresh(EShopEvent id, VarList args)
	{
		if (args.GetInt(0) == GoodsId)
		{
			if (IsPurchase)
			{
				SetData(GoodsId, ShopId, SlotId);
			}
			else
			{
				SetDataFromGoods(GoodsId, ShopId, SlotId, m_unlockProgress);
			}
		}
	}

	private void ClearReddotIfFreeExhausted()
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		if (IsPurchase)
		{
			TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(GoodsId, showErrorTips: false);
			if (data.redDots > 0 && data.costPurchaseDiamondNum <= 0 && data.purchaseSdkID <= 0)
			{
				PlayerMallGoods singleGoodsInfoByParams = store.GetSingleGoodsInfoByParams(ShopId, GoodsId);
				if (Mathf.Max(0, data.goodsNum - (int)(singleGoodsInfoByParams?.currPurchaseNum ?? 0)) == 0)
				{
					store.TryCleanReddotByClick(GoodsId);
				}
			}
		}
		else
		{
			TDMallGoods data2 = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(GoodsId, showErrorTips: false);
			if (data2.redDots > 0 && (data2.costId == null || data2.costId.Count == 0 || data2.costId.get_Item(0) == null || data2.costId.get_Item(0).Count < 3 || data2.costId.get_Item(0).get_Item(2) <= 0) && store.GetGoodsStockNum(ShopId, GoodsId) == 0)
			{
				store.TryCleanReddotByClick(GoodsId);
			}
		}
	}

	private void RefreshTagStatus(List<string> tips)
	{
		int goodsStatus = mShopStore.GetGoodsStatus(ShopId, GoodsId);
		if (tips != null && tips.Count > 0 && goodsStatus != 2)
		{
			m_activeCellTag.Value = true;
			m_shopTagModule.SetTagType(tips.get_Item(0), (tips.Count > 1) ? tips.get_Item(1) : null);
		}
		else
		{
			m_activeCellTag.Value = false;
		}
	}

	public void OnGetMallSDKInfo(EShopEvent id, VarList args)
	{
		if (IsPurchase)
		{
			int num = args.GetInt(0);
			if (GoodsId == num)
			{
				TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(GoodsId, showErrorTips: false);
				string goodsDisplayPrice = mShopStore.GetGoodsDisplayPrice(GoodsId);
				bool flag = data.specialPrice > 0 && goodsDisplayPrice != TDWordsTable.GetValue("ui_mallshop_not_sdk_btntext");
				string specialPrice = (flag ? mShopStore.GetLinePriceByGoodsId(GoodsId) : string.Empty);
				RefreshCostDisplayFromPurchaseSDK(goodsDisplayPrice, flag, specialPrice);
			}
		}
	}
}
