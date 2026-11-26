using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class GoodsCellExchange : GoodsCellBase
{
	private bool m_isMall = true;

	private double m_resetTime;

	private double m_endTime;

	private double m_countdownTime;

	private bool m_showTimeRefresh;

	private int m_countdownTimerId = -1;

	private List<List<int>> m_costId;

	private bool m_isNumSlider;

	private bool m_hideDiscountWhenSoldOut;

	private readonly int SHOW_REFRESH_TIME = 3;

	private const string SHOP_TAG = "shopTag";

	private const string ACTIVE_CELL_TAG = "active_cellShopTag";

	private const string ROOT_ACTIVE = "active_root";

	private const string EMPTY_ACTIVE = "active_empty";

	private const string ACTIVE_STOCK = "active_stock";

	private const string NEWTAG_ACTIVE = "active_newTag";

	private const string ACTIVE_STATUS = "active_status";

	private const string ACTIVE_FX = "active_FX";

	private const string CTRL_BTN_COST = "ctrl_btnCost";

	private const string CTRL_SOLD = "ctrl_sold";

	private const string CTRL_ITEM_ICON = "ctrl_item_icon";

	private const string PET_CROWN_OBJ = "pet_crown_obj";

	private const string PET_CROWN_IMG = "pet_crown_img";

	private const string PET_STAR_COLOR_OBJ = "pet_star_color_obj";

	private const string PET_FLASH_OBJ = "pet_flash_obj";

	private const string PET_FLASH_STAR_OBJ = "pet_flash_star_obj";

	private const string ANIM = "anim";

	private const string PET_CARD_EFFECTS = "pet_card_effects";

	private UIBindingBinderWrap<ShopTagItem> m_shopTag;

	private GameObjectBinderWrapBool m_activeCellTag;

	private GameObjectBinderWrapBool m_rootActive;

	private GameObjectBinderWrapBool m_emptyActive;

	private GameObjectBinderWrapBool m_activeStock;

	private GameObjectBinderWrapBool m_newTagActive;

	private GameObjectBinderWrapBool m_activeStatus;

	private GameObjectBinderWrapBool m_activeFx;

	private ShopTagItem m_shopTagModule;

	private LUIStateController m_ctrlBtnCost;

	private LUIStateController m_ctrlSold;

	private LUIStateController m_itemIconSCon;

	private GameObjectBinderWrapBool m_petCrownObj;

	private LImageBinderWrap<string> m_petCrownImg;

	private GameObjectBinderWrapBool m_starColorObj;

	private GameObjectBinderWrapBool m_flashObj;

	private GameObjectBinderWrapBool m_flashStarObj;

	private Animation m_anim;

	private UIBindingBinderWrap<CellconPetCardEffects> m_petCardEffects;

	private const string BtnCostStatusFree = "free";

	private const string BtnCostStatusCoins = "coins";

	private const string ItemNormal = "normal";

	private const string ItemPet = "pet";

	public int m_goodsId { get; private set; }

	public int m_shopId { get; private set; }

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
		m_activeFx = new GameObjectBinderWrapBool("active_FX", bind);
		m_ctrlBtnCost = bind.GetComponent<LUIStateController>("ctrl_btnCost");
		m_ctrlSold = bind.GetComponent<LUIStateController>("ctrl_sold");
		m_itemIconSCon = bind.GetComponent<LUIStateController>("ctrl_item_icon");
		m_petCrownObj = new GameObjectBinderWrapBool("pet_crown_obj", bind);
		m_petCrownImg = new LImageBinderWrap<string>("pet_crown_img", bind);
		m_starColorObj = new GameObjectBinderWrapBool("pet_star_color_obj", bind);
		m_flashObj = new GameObjectBinderWrapBool("pet_flash_obj", bind);
		m_flashStarObj = new GameObjectBinderWrapBool("pet_flash_star_obj", bind);
		m_anim = bind.GetComponent<Animation>("anim");
		m_petCardEffects = new UIBindingBinderWrap<CellconPetCardEffects>("pet_card_effects", bind, this);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		StopCountdown();
		m_shopTag.Dispose();
		m_petCardEffects.Dispose();
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
	}

	public override void Created()
	{
		m_shopTagModule = m_shopTag.Value;
		m_activeCellTag.Value = true;
	}

	public void SetDataFromGoods(int goodsId, int shopId = 0, bool isMall = true, bool isNumSlider = false, bool hideDiscountWhenSoldOut = false)
	{
		StopCountdown();
		m_goodsId = goodsId;
		m_shopId = shopId;
		m_isMall = isMall;
		m_isNumSlider = isNumSlider;
		m_hideDiscountWhenSoldOut = hideDiscountWhenSoldOut;
		m_rootActive.Value = goodsId != -1;
		m_emptyActive.Value = goodsId == -1;
		if (goodsId == -1)
		{
			m_activeStatus.Value = false;
			m_activeFx.Value = false;
			return;
		}
		ShopStore store = StoreManager.GetStore<ShopStore>();
		m_resetTime = (m_isMall ? store.GetGoodsResetTime(m_goodsId) : store.GetShopItemDeadTime(m_shopId, m_goodsId));
		m_endTime = (m_isMall ? store.GetGoodsEndtime(m_goodsId) : store.GetShopItemEndTime(m_shopId, m_goodsId));
		double num;
		if (m_resetTime > 0.0)
		{
			num = ((m_endTime > 0.0) ? Math.Min(m_endTime, m_resetTime) : m_resetTime);
		}
		else
		{
			num = m_endTime;
		}
		m_countdownTime = ((num > 0.0) ? num : 0.0);
		ApplyGoodsDisplay();
		if (m_showTimeRefresh && m_countdownTime > 0.0 && m_countdownTime >= TimeUtility.NowServer)
		{
			StartCountdown();
		}
	}

	private void ApplyGoodsDisplay()
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		uint[] progresses = null;
		int num = 0;
		string[] icon;
		string item;
		string name;
		List<List<int>> costId;
		int rarity;
		int goodsNum;
		LangString limitTxt;
		int specialPrice;
		List<string> specialTips;
		int redDots;
		List<int> unlockParam;
		List<LangString> unlockDesc;
		int refreshType;
		int num2;
		if (m_isMall)
		{
			TDMallGoods data = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(m_goodsId, showErrorTips: false);
			PlayerMallGoods singleGoodsInfoByParams = store.GetSingleGoodsInfoByParams(m_shopId, m_goodsId);
			icon = data.icon;
			item = data.item;
			name = data.goodsName?.value ?? string.Empty;
			costId = data.costId;
			rarity = data.rarity;
			goodsNum = data.goodsNum;
			limitTxt = data.limitTxt;
			specialPrice = data.specialPrice;
			specialTips = data.specialTips;
			redDots = data.redDots;
			unlockParam = data.unlockParam;
			unlockDesc = data.unlockDesc;
			progresses = singleGoodsInfoByParams?.unlockProgresses;
			num = data.shiningflashfx;
			refreshType = data.refreshType;
			num2 = 0;
		}
		else
		{
			TDGoods data2 = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(m_goodsId, showErrorTips: false);
			icon = data2.icon;
			item = data2.item;
			name = data2.goodsName?.value ?? string.Empty;
			costId = data2.costId;
			rarity = data2.rarity;
			goodsNum = data2.goodsNum;
			limitTxt = data2.limitTxt;
			specialPrice = data2.specialPrice;
			specialTips = data2.specialTips;
			redDots = data2.redDots;
			unlockParam = data2.unlockParam;
			unlockDesc = data2.unlockDesc;
			num = data2.shiningflashfx;
			refreshType = data2.refreshType;
			num2 = data2.monthlyRefreshFirstSkip;
		}
		m_costId = costId;
		string goodsIconFromFields = GetGoodsIconFromFields(icon, item);
		string costDisplayFromFields = GetCostDisplayFromFields(costId);
		string currencyIconFromFields = GetCurrencyIconFromFields(costId);
		bool currencyActive = !IsFreeCost(costId);
		m_showTimeRefresh = (refreshType == SHOW_REFRESH_TIME && num2 == 1 && m_resetTime > 0.0 && store.IsInFirstMonthShowLimitTime(m_shopId, m_goodsId)) || m_endTime > 0.0;
		string refreshTime = (m_showTimeRefresh ? GetCountdownText(m_countdownTime) : string.Empty);
		int remainPurchaseNum = (m_isMall ? store.GetGoodsStockNum(m_shopId, m_goodsId) : store.GetShopItemStockNum(m_shopId, m_goodsId));
		string template = limitTxt.value;
		if (!m_isMall)
		{
			string text = store.CheckFirstMonthSpLimit(m_shopId, m_goodsId);
			if (text != string.Empty)
			{
				template = text;
			}
		}
		string stockText = GetStockText(template, remainPurchaseNum, goodsNum);
		bool value = IsStockLimited(limitTxt, goodsNum);
		int num3 = ((!IsFreeCost(costId)) ? costId.get_Item(0).get_Item(2) : 0);
		bool flag = specialPrice > 0 && num3 > 0;
		string specialPrice2 = string.Empty;
		if (flag)
		{
			specialPrice2 = DataNumUtil.GetNumString((long)Math.Ceiling((decimal)num3 * 10000m / (decimal)(10000 - specialPrice)));
		}
		int num4 = (m_isMall ? store.GetGoodsStatus(m_shopId, m_goodsId) : store.GetShopItemStatus(m_shopId, m_goodsId));
		bool flag2 = num4 == 2;
		bool flag3 = ResolveLockActive(store, num4, flag2);
		RewardData firstRewardData = RewardUtil.GetFirstRewardData(item);
		RefreshItemIconControl(firstRewardData.itemType);
		bool item2 = store.CheckHeroMaxStar(firstRewardData.itemType, firstRewardData.itemId).isMax;
		if (firstRewardData.itemType == 5 || firstRewardData.itemType == 30)
		{
			name = GetPetName(firstRewardData.itemType, firstRewardData.itemId);
		}
		SetDisplay(goodsIconFromFields, name, costDisplayFromFields, currencyIconFromFields, m_showTimeRefresh, refreshTime, flag2, flag3, stockText, item2, currencyActive, flag, specialPrice2);
		m_activeStock.Value = value;
		List<int> unlockProgress = BuildUnlockProgressList(progresses);
		string lockText = ResolveLockText(flag3, unlockParam, unlockDesc, unlockProgress);
		SetDisplayState(flag2, flag3, stockText ?? string.Empty, item2, lockText);
		m_activeStatus.Value = flag3 | flag2 | item2;
		SetItemBg($"UI/Atlas/ShopPage/tex_store_exchange_bg_rarity{rarity}.png");
		m_activeFx.Value = rarity > 2;
		bool isShow = !flag3 && !(m_hideDiscountWhenSoldOut & flag2);
		RefreshTagStatus(specialTips, isShow);
		m_newTagActive.Value = redDots > 0 && !flag3 && !flag2 && (m_isMall ? store.GetReddotStatus(m_goodsId) : store.GetShopGoodsReddotStatus(m_shopId, m_goodsId));
		if ((redDots > 0) & flag2)
		{
			if (m_isMall)
			{
				store.TryCleanReddotByClick(m_goodsId);
			}
			else
			{
				int shopItemSlotId = (int)store.GetShopItemSlotId(m_shopId, m_goodsId);
				store.ReqShopGoodsTip(m_shopId, shopItemSlotId, m_goodsId);
			}
		}
		if (num > 0 && (flag3 | flag2))
		{
			num = 0;
		}
		RefreshPetView(firstRewardData.itemType, firstRewardData.itemId, m_starColorObj, m_flashObj, m_flashStarObj, m_petCrownObj, m_petCrownImg);
		RefreshBtnCostControl();
		RefreshSoldControl();
		if (m_petCardEffects.Value != null)
		{
			m_petCardEffects.Value.SetEffectsByType(num);
		}
	}

	private void RefreshBtnCostControl()
	{
		m_ctrlBtnCost.SetToUIState(ResolveBtnCostStatusName());
	}

	private string ResolveBtnCostStatusName()
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		int num = (m_isMall ? store.GetGoodsStatus(m_shopId, m_goodsId) : store.GetShopItemStatus(m_shopId, m_goodsId));
		bool flag = num == 2;
		bool flag2 = ResolveLockActive(store, num, flag);
		if (IsFreeCost(m_costId) && !flag && !flag2)
		{
			return "free";
		}
		return "coins";
	}

	private bool ResolveLockActive(ShopStore shopStore, int goodsStatus, bool soldOut)
	{
		if (m_isMall)
		{
			return goodsStatus == 1;
		}
		return shopStore.GetShopItemLockActive(m_shopId, m_goodsId);
	}

	private string ResolveLockText(bool lockActive, List<int> unlockParam, List<LangString> unlockDesc, List<int> unlockProgress)
	{
		if (!lockActive)
		{
			return string.Empty;
		}
		if (!m_isMall)
		{
			return GetFirstUnlockDesc(unlockDesc);
		}
		return GetLockText(unlockParam, unlockDesc, unlockProgress);
	}

	private void RefreshSoldControl()
	{
		m_ctrlSold.SetToUIState(ResolveSoldStatusName());
	}

	private string ResolveSoldStatusName()
	{
		if (m_goodsId < 0 || !m_rootActive.Value)
		{
			return "free";
		}
		if (!IsFreeCost(m_costId))
		{
			return "coins";
		}
		return "free";
	}

	private void RefreshItemIconControl(int itemType)
	{
		if (itemType == 5 || itemType == 30)
		{
			m_itemIconSCon.SetToUIState("pet");
		}
		else
		{
			m_itemIconSCon.SetToUIState("normal");
		}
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

	private void RefreshTagStatus(List<string> tips, bool isShow = true)
	{
		if (isShow && tips != null && tips.Count > 0)
		{
			m_activeCellTag.Value = true;
			m_shopTagModule.SetTagType(tips.get_Item(0), (tips.Count > 1) ? tips.get_Item(1) : null);
		}
		else
		{
			m_activeCellTag.Value = false;
		}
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

	private static string GetFirstUnlockDesc(List<LangString> unlockDesc)
	{
		if (unlockDesc == null || unlockDesc.Count == 0)
		{
			return string.Empty;
		}
		string text = unlockDesc.get_Item(0)?.value;
		if (!string.IsNullOrEmpty(text) && !(text == "-1"))
		{
			return text;
		}
		return string.Empty;
	}

	private static string GetGoodsIconFromFields(string[] icon, string item)
	{
		if (icon != null && icon.Length != 0 && !string.IsNullOrEmpty(icon[0]))
		{
			return icon[0];
		}
		if (string.IsNullOrEmpty(item))
		{
			return string.Empty;
		}
		RewardData firstRewardData = RewardUtil.GetFirstRewardData(item);
		if (firstRewardData.itemType == 15)
		{
			TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(firstRewardData.itemId);
			if (data.texture.Length == 0)
			{
				return string.Empty;
			}
			return data.texture[0];
		}
		if (firstRewardData.itemType == 33)
		{
			TDAccessory data2 = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(firstRewardData.itemId).accessoryId);
			if (data2.texture.Length == 0)
			{
				return string.Empty;
			}
			return data2.texture[0];
		}
		if (firstRewardData.itemType == 5 || firstRewardData.itemType == 30)
		{
			int key = firstRewardData.itemId;
			int isSpecial = 0;
			if (firstRewardData.itemType == 30)
			{
				key = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(firstRewardData.itemId).petId;
				isSpecial = TDPetCustomizedTable.ResolvePetCustomizedVariant(firstRewardData.itemId).specialColor;
			}
			TDPet data3 = TDBaseTable<TDPetTable, TDPet, int>.GetData(key);
			if (data3.rowOffset == 0)
			{
				return "";
			}
			return data3.GetPetIcon(isSpecial);
		}
		if (firstRewardData.itemType == 0 && firstRewardData.itemId == 0)
		{
			return string.Empty;
		}
		return RewardUtil.GetRewardIcon(firstRewardData);
	}

	private static bool IsFreeCost(List<List<int>> costId)
	{
		if (costId == null || costId.Count == 0)
		{
			return true;
		}
		List<int> list = costId.get_Item(0);
		if (list == null || list.Count < 3)
		{
			return true;
		}
		return list.get_Item(2) <= 0;
	}

	public void RefreshCostDisplay()
	{
		if (m_goodsId > 0)
		{
			SetCostDisplay(GetCostDisplayFromFields(m_costId));
		}
	}

	private static string GetCostDisplayFromFields(List<List<int>> costId)
	{
		if (IsFreeCost(costId))
		{
			return TDWordsTable.GetValue("ui_pageMallBuyTip_freeRedeem_btntext");
		}
		List<int> list = costId.get_Item(0);
		int num = list.get_Item(2);
		string numString = DataNumUtil.GetNumString(num);
		string colorKey = "#FFFFFF";
		if (num > 0 && AzurWorld.ItemMgr.GetItemNum(list.get_Item(0), list.get_Item(1)) < num)
		{
			colorKey = "#FF5E63";
		}
		return GameUtil.FillColor(numString, colorKey);
	}

	private static string GetCurrencyIconFromFields(List<List<int>> costId)
	{
		if (costId == null || costId.Count == 0 || costId.get_Item(0).Count < 2)
		{
			return string.Empty;
		}
		int num = costId.get_Item(0).get_Item(0);
		int num2 = costId.get_Item(0).get_Item(1);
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

	private static string GetStockText(string template, int remainPurchaseNum, int stockNum)
	{
		if (string.IsNullOrEmpty(template))
		{
			return string.Empty;
		}
		try
		{
			return string.Format(template, remainPurchaseNum, stockNum);
		}
		catch
		{
			return template;
		}
	}

	private static bool IsStockLimited(LangString limitTxt, int stockNum)
	{
		if (stockNum <= 0)
		{
			return false;
		}
		return !string.IsNullOrEmpty(limitTxt?.value);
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
		if (m_countdownTime <= 0.0)
		{
			StopCountdown();
			return;
		}
		double nowServer = TimeUtility.NowServer;
		if (m_countdownTime <= nowServer)
		{
			StopCountdown();
			SetCountdownDisplay(show: false, string.Empty);
		}
		else
		{
			SetCountdownDisplay(show: true, GetCountdownText(m_countdownTime));
		}
	}

	protected override void OnItemClicked()
	{
		if (m_shopId > 0 && m_goodsId > 0)
		{
			ShopStore store = StoreManager.GetStore<ShopStore>();
			if (m_isMall)
			{
				store.OpenBuyTipModel(m_goodsId);
				store.ClickMallGiftStaticPoint(m_goodsId);
			}
			else
			{
				int shopItemSlotId = (int)store.GetShopItemSlotId(m_shopId, m_goodsId);
				store.OpenNoneMallBuyTipModel(m_shopId, m_goodsId, shopItemSlotId, null, m_isNumSlider);
				store.ClickNoneMallGiftStaticPoint(m_goodsId);
			}
			ClearNewTagReddot(store);
		}
	}

	private void ClearNewTagReddot(ShopStore shopStore)
	{
		if (m_newTagActive.Value && !IsFreeWithRemaining(shopStore))
		{
			m_newTagActive.Value = false;
			if (m_isMall)
			{
				shopStore.TryCleanReddotByClick(m_goodsId);
				return;
			}
			int shopItemSlotId = (int)shopStore.GetShopItemSlotId(m_shopId, m_goodsId);
			shopStore.ReqShopGoodsTip(m_shopId, shopItemSlotId, m_goodsId);
		}
	}

	private bool IsFreeWithRemaining(ShopStore shopStore)
	{
		if (!IsFreeCost(m_costId))
		{
			return false;
		}
		return (m_isMall ? shopStore.GetGoodsStockNum(m_shopId, m_goodsId) : shopStore.GetShopItemStockNum(m_shopId, m_goodsId)) > 0;
	}

	protected override void BuyGoodsSuccess(int shopId, int goodsId)
	{
		if (shopId == m_shopId && m_goodsId == goodsId)
		{
			SetDataFromGoods(m_goodsId, m_shopId, m_isMall, m_isNumSlider, m_hideDiscountWhenSoldOut);
			ClearReddotIfFreeExhausted();
		}
	}

	private void ClearReddotIfFreeExhausted()
	{
		if (!IsFreeCost(m_costId))
		{
			return;
		}
		ShopStore store = StoreManager.GetStore<ShopStore>();
		if ((m_isMall ? store.GetGoodsStockNum(m_shopId, m_goodsId) : store.GetShopItemStockNum(m_shopId, m_goodsId)) <= 0)
		{
			if (m_isMall)
			{
				store.TryCleanReddotByClick(m_goodsId);
				return;
			}
			int shopItemSlotId = (int)store.GetShopItemSlotId(m_shopId, m_goodsId);
			store.ReqShopGoodsTip(m_shopId, shopItemSlotId, m_goodsId);
		}
	}

	public void SetToAnimationEnding()
	{
		if (!m_anim)
		{
			return;
		}
		m_anim.Play("anim_shop_cell_sp_in");
		foreach (object item in m_anim)
		{
			if (item is AnimationState { weight: >0f } animationState)
			{
				animationState.enabled = true;
				float length = animationState.length;
				animationState.time = length;
			}
		}
		m_anim.Sample();
		m_anim.Stop();
	}

	private void OnPlayerAttributesChanged(EPlayerEvent id, VarList args)
	{
		RefreshCostDisplay();
	}
}
