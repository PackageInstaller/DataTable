using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellShopRecommendGoodsGift : GoodsCellBase
{
	private double m_deadTime;

	private int m_countdownTimerId = -1;

	protected List<int> m_unlockProgress;

	private const string SHOP_TAG = "shopTag";

	private const string ACTIVE_CELL_TAG = "active_cellShopTag";

	private UIBindingBinderWrap<ShopTagItem> m_shopTag;

	private GameObjectBinderWrapBool m_activeCellTag;

	private ShopTagItem m_shopTagModule;

	public int GoodsId { get; private set; }

	public bool IsPurchase { get; private set; }

	public int ShopId { get; private set; }

	public int SlotId { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_shopTag = new UIBindingBinderWrap<ShopTagItem>("shopTag", bind, this);
		m_activeCellTag = new GameObjectBinderWrapBool("active_cellShopTag", bind);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.GetMallSDKInfo, OnGetMallSDKInfo);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_shopTag.Dispose();
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.GetMallSDKInfo, OnGetMallSDKInfo);
	}

	public void OnGetMallSDKInfo(EShopEvent id, VarList args)
	{
		int num = args.GetInt(0);
		if (GoodsId == num)
		{
			ShopStore store = StoreManager.GetStore<ShopStore>();
			SetCostDisplay(store.GetGoodsDisplayPrice(GoodsId));
		}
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
		m_unlockProgress = null;
		ulong goodsEndtime = StoreManager.GetStore<ShopStore>().GetGoodsEndtime(GoodsId);
		m_deadTime = ((goodsEndtime != 0) ? ((double)goodsEndtime) : 0.0);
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
		m_unlockProgress = unlockProgress;
		ulong goodsEndtime = StoreManager.GetStore<ShopStore>().GetGoodsEndtime(GoodsId);
		m_deadTime = ((goodsEndtime != 0) ? ((double)goodsEndtime) : 0.0);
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
		string lockText = ((flag2 && !string.IsNullOrEmpty(data.commonCondition)) ? WorldAdapter.GetConditionTipDesc(data.commonCondition, isGroup: true) : string.Empty);
		PlayerMallGoods singleGoodsInfoByParams = store.GetSingleGoodsInfoByParams(ShopId, GoodsId);
		int remainPurchaseNum = Mathf.Max(0, data.goodsNum - (int)(singleGoodsInfoByParams?.currPurchaseNum ?? 0));
		string stockText = GetStockText(data.limitTxt, remainPurchaseNum, data.goodsNum);
		SetDisplay(itemIcon, name, goodsDisplayPrice, null, flag, refreshTime, flag3, flag2, stockText, heroStarMask: false, currencyActive: false);
		SetDisplayState(flag3, flag2, stockText ?? string.Empty, false, lockText);
		SetItemBg($"UI/Atlas/ShopPageSpecial/tex_mall_bg_{data.rarity}.png");
		RefreshTagStatus(data.specialTips);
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
		string text = GetStockText(remainPurchaseNum: store.GetGoodsStockNum(ShopId, GoodsId), limitTxt: data.limitTxt, stockNum: data.goodsNum);
		bool flag2 = data.specialPrice > 0;
		string specialPrice = (flag2 ? data.specialPrice.ToString() : null);
		int goodsStatus = store.GetGoodsStatus(ShopId, GoodsId);
		bool flag3 = goodsStatus == 1;
		bool flag4 = goodsStatus == 2;
		SetDisplay(goodsIcon, name, goodsCostDisplayWithEnoughColor, currencyIcon, flag, refreshTime, flag4, flag3, text, heroStarMask: false, currencyActive, flag2, specialPrice);
		List<int> unlockProgress = BuildUnlockProgressList(singleGoodsInfoByParams?.unlockProgresses);
		string lockText = (flag3 ? GetLockText(data.unlockParam, data.unlockDesc, unlockProgress) : string.Empty);
		SetDisplayState(flag4, flag3, text ?? string.Empty, false, lockText);
		SetItemBg($"UI/Atlas/ShopPageSpecial/tex_mall_bg_{data.rarity}.png");
		RefreshTagStatus(data.specialTips);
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
		string text = num.ToString();
		if (num > 0 && LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", list.get_Item(0), list.get_Item(1)) < num)
		{
			return GameUtil.FillColor(text, "#FFA6A6");
		}
		return text;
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

	private void OnDestroy()
	{
		StopCountdown();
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
			CheckJumToLogingiftShop(shopId, goodsId);
			ClearReddotIfFreeExhausted();
		}
	}

	private void CheckJumToLogingiftShop(int shopId, int goodsId)
	{
		TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopId);
		if (!(data == null) && data.serverMallType == 2)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_buySuccess"));
			StoreManager.GetStore<ShopStore>().JumpToMallStore(shopId);
		}
	}

	private void ClearNewTagReddot(ShopStore shopStore)
	{
		if (shopStore.IsGoodsNeedShowReddot(GoodsId) && shopStore.IsMallGoodsReddotEligible(ShopId, GoodsId) && shopStore.GetReddotStatus(GoodsId) && !IsFreeWithRemaining(shopStore))
		{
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
		if (tips != null && tips.Count > 0)
		{
			m_activeCellTag.Value = true;
			m_shopTagModule.SetTagType(tips.get_Item(0), (tips.Count > 1) ? tips.get_Item(1) : null);
		}
		else
		{
			m_activeCellTag.Value = false;
		}
	}
}
