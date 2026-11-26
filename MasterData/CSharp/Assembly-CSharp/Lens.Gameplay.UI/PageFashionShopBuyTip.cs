using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.ShopContent;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PageFashionShopBuyTip")]
public class PageFashionShopBuyTip : Page, ITopBarRefreshable
{
	private struct CellData
	{
		public int goodsId;

		public int slotId;

		public int curShopId;

		public bool soldOutMask;

		public bool lockActive;

		public int stockNum;

		public double deadTime;

		public bool isPurchase;

		public List<int> resBarItemTplIdList;

		public bool payByCash;
	}

	private const string ON_CLICK_CLOSE = "onClickClose";

	private const string MODULE_CURRENCY = "module_currency";

	private const string ACTIVE_LOCKED_BTN = "active_lockedBtn";

	private const string TXT_UNLOCK_TIPS = "txt_unlockTips";

	private const string ACTIVE_SOLD_OUT_BTN = "active_soldOutBtn";

	private const string ACTIVE_LEFT_TIME = "active_leftTime";

	private const string TXT_LEFT_TIME = "txt_leftTime";

	private const string ON_CLICK_BG = "onClickBg";

	private const string IMG_LIHUI = "img_lihui";

	private const string TXT_SKIN_NAME = "txt_skinName";

	private const string TXT_CHA_NAME = "txt_chaName";

	private const string SHOP_TAG_MODEL = "shopTagModel";

	private const string ACTIVE_FASHION = "active_fashion";

	private const string FASHION_PANEL = "fashionPanel";

	private const string ACTIVE_GIFT = "active_gift";

	private const string ACTIVE_SP_ITEM = "active_spItem";

	private const string SCROLL_LIST_SP_ITEM = "scrollList_spItem";

	private const string SCROLL_LIST_GOODS = "scrollList_goods";

	private const string ACTIVE_BUY_ROOT = "active_buyRoot";

	private const string TXT_LINE_NUM = "txt_lineNum";

	private const string BUY_BTN_MODULE = "buyBtnModule";

	private const string ACTIVE_ITEM_TYPE = "active_itemType";

	private const string TXT_ITEM_TYPE = "txt_itemType";

	private const string ACTIVE_BTNICONROOT = "active_btnIconRoot";

	private const string ACTIVE_CELL_SHOP_TAG = "active_cellShopTag";

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private GameObjectBinderWrapBool m_activeLockedBtn;

	private LTextMeshProUGUIBinderWrap<string> m_txtUnlockTips;

	private GameObjectBinderWrapBool m_activeSoldOutBtn;

	private GameObjectBinderWrapBool m_activeLeftTime;

	private LTextMeshProUGUIBinderWrap<string> m_txtLeftTime;

	private LButtonBinderWrap<UnityAction> m_onClickBg;

	private LImageBinderWrap<string> m_imgLihui;

	private LTextMeshProUGUIBinderWrap<string> m_txtSkinName;

	private LTextMeshProUGUIBinderWrap<string> m_txtChaName;

	private UIBindingBinderWrap<ShopTagItem> m_shopTagModel;

	private GameObjectBinderWrapBool m_activeFashion;

	private UIBindingBinderWrap<ModuleFashionReward> m_fashionPanel;

	private GameObjectBinderWrapBool m_activeGift;

	private GameObjectBinderWrapBool m_activeSpItem;

	private LGridViewBinderModuleWrap<CellFashionIconReward> m_scrollListSpItem;

	private LGridViewBinderModuleWrap<CellIconBag> m_scrollListGoods;

	private GameObjectBinderWrapBool m_activeBuyRoot;

	private LButtonBinderWrap<UnityAction> m_onClickBuy;

	private LTextMeshProUGUIBinderWrap<string> m_txtLineNum;

	private GameObjectBinderWrapBool m_activeItemType;

	private LTextMeshProUGUIBinderWrap<string> m_txtItemType;

	private GameObjectBinderWrapBool m_activeBtnIconRoot;

	private GameObjectBinderWrapBool m_activeCellShopTag;

	private CellData m_itemData;

	private TDMallPayGoods m_purchaseConfig;

	private List<RewardData> m_rewardsList;

	private int m_countdownTimerId = -1;

	private ModuleFashionReward fashionPanel;

	private ModuleBtn m_moduleBtnBuy;

	private bool m_needShowSpecialActive;

	private double m_lastClickTime;

	private int m_spItemType;

	private int m_spItemId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
		m_activeLockedBtn = new GameObjectBinderWrapBool("active_lockedBtn", bind);
		m_txtUnlockTips = new LTextMeshProUGUIBinderWrap<string>("txt_unlockTips", bind);
		m_activeSoldOutBtn = new GameObjectBinderWrapBool("active_soldOutBtn", bind);
		m_activeLeftTime = new GameObjectBinderWrapBool("active_leftTime", bind);
		m_txtLeftTime = new LTextMeshProUGUIBinderWrap<string>("txt_leftTime", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClickBg", bind);
		m_imgLihui = new LImageBinderWrap<string>("img_lihui", bind);
		m_txtSkinName = new LTextMeshProUGUIBinderWrap<string>("txt_skinName", bind);
		m_txtChaName = new LTextMeshProUGUIBinderWrap<string>("txt_chaName", bind);
		m_shopTagModel = new UIBindingBinderWrap<ShopTagItem>("shopTagModel", bind, this);
		m_activeFashion = new GameObjectBinderWrapBool("active_fashion", bind);
		m_fashionPanel = new UIBindingBinderWrap<ModuleFashionReward>("fashionPanel", bind, this);
		m_activeGift = new GameObjectBinderWrapBool("active_gift", bind);
		m_activeSpItem = new GameObjectBinderWrapBool("active_spItem", bind);
		m_scrollListSpItem = new LGridViewBinderModuleWrap<CellFashionIconReward>("scrollList_spItem", bind, this);
		m_scrollListGoods = new LGridViewBinderModuleWrap<CellIconBag>("scrollList_goods", bind, this);
		m_activeBuyRoot = new GameObjectBinderWrapBool("active_buyRoot", bind);
		m_txtLineNum = new LTextMeshProUGUIBinderWrap<string>("txt_lineNum", bind);
		m_moduleBtnBuy = AddModule<ModuleBtn, GameObject>(this, bind.Get<UIBinding>("buyBtnModule")?.gameObject);
		m_activeItemType = new GameObjectBinderWrapBool("active_itemType", bind);
		m_txtItemType = new LTextMeshProUGUIBinderWrap<string>("txt_itemType", bind);
		m_activeBtnIconRoot = new GameObjectBinderWrapBool("active_btnIconRoot", bind);
		m_activeCellShopTag = new GameObjectBinderWrapBool("active_cellShopTag", bind);
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("refreshAttr", OnEnvetRefreshCurrency);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_shopTagModel.Dispose();
		m_fashionPanel.Dispose();
		m_scrollListSpItem.Dispose();
		m_scrollListGoods.Dispose();
		m_moduleBtnBuy = null;
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("refreshAttr", OnEnvetRefreshCurrency);
	}

	private void OnEnvetRefreshCurrency()
	{
		RefreshBuyButton();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ReadOptions();
		InitFromData();
	}

	public override void OnClose()
	{
		base.OnClose();
		StopCountdown();
	}

	private void ReadOptions()
	{
		if (options is ShopBuyTipOptions shopBuyTipOptions)
		{
			m_itemData.goodsId = shopBuyTipOptions.goodsId;
			m_itemData.slotId = shopBuyTipOptions.slotId;
			m_itemData.curShopId = shopBuyTipOptions.curShopId;
			m_itemData.soldOutMask = shopBuyTipOptions.soldOutMask;
			m_itemData.lockActive = shopBuyTipOptions.lockActive;
			m_itemData.stockNum = shopBuyTipOptions.stockNum;
			m_itemData.deadTime = shopBuyTipOptions.deadTime;
			m_itemData.isPurchase = shopBuyTipOptions.isPurchase;
			m_itemData.resBarItemTplIdList = shopBuyTipOptions.resBarItemTplIdList;
			m_itemData.payByCash = shopBuyTipOptions.payByCash;
		}
	}

	public void InitFromData()
	{
		m_purchaseConfig = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_itemData.goodsId);
		m_imgLihui.Value = ((m_purchaseConfig.buyTipLPic != null && m_purchaseConfig.buyTipLPic.Length != 0) ? m_purchaseConfig.buyTipLPic[0] : "");
		m_txtUnlockTips.Value = m_purchaseConfig.unlockDesc.get_Item(0).value;
		bool flag = m_purchaseConfig.specialTips != null && m_purchaseConfig.specialTips.Count > 0;
		m_activeCellShopTag.Value = flag;
		if (flag)
		{
			if (m_purchaseConfig.originalPriceGoodsId > 0)
			{
				ulong goodsEndtime = StoreManager.GetStore<ShopStore>().GetGoodsEndtime(m_itemData.goodsId);
				if (goodsEndtime == 0L)
				{
					m_shopTagModel.Value.SetTagType(m_purchaseConfig.specialTips.get_Item(0), (m_purchaseConfig.specialTips.Count > 1) ? m_purchaseConfig.specialTips.get_Item(1) : null);
				}
				else
				{
					m_shopTagModel.Value.SetTagType(m_purchaseConfig.specialTips.get_Item(0), (m_purchaseConfig.specialTips.Count > 1) ? m_purchaseConfig.specialTips.get_Item(1) : null, TimeUtility.LeftCountdownShow(goodsEndtime, TimeUtility.LeftCountdownShowType.LEFT_DAYS_CEIL));
				}
			}
			else
			{
				m_shopTagModel.Value.SetTagType(m_purchaseConfig.specialTips.get_Item(0), (m_purchaseConfig.specialTips.Count > 1) ? m_purchaseConfig.specialTips.get_Item(1) : null);
			}
		}
		m_activeBuyRoot.Value = !m_itemData.lockActive && !m_itemData.soldOutMask;
		m_activeLockedBtn.Value = m_itemData.lockActive;
		m_activeSoldOutBtn.Value = m_itemData.soldOutMask;
		RefreshBuyButton();
		InitInfoBuyType();
		InitCountDownInfo();
	}

	private void InitCurrencyList()
	{
		if (m_itemData.resBarItemTplIdList != null && m_itemData.resBarItemTplIdList.Count > 0)
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(m_itemData.resBarItemTplIdList);
			return;
		}
		int resourceIdByItemId = GameUtil.GetResourceIdByItemId(901);
		if (resourceIdByItemId > 0)
		{
			List<int> resourcesByResList = new List<int> { resourceIdByItemId };
			AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(resourcesByResList);
		}
	}

	public override void Created()
	{
		m_onClickClose.Add = OnClickClose;
		m_onClickBg.Add = OnClickClose;
		fashionPanel = m_fashionPanel.Value;
		m_scrollListSpItem.SetOnAddAction(OnRefreshSpItemCell);
		m_scrollListGoods.SetOnAddAction(OnRefreshGiftCell);
	}

	public void InitInfoBuyType()
	{
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(m_purchaseConfig.item))
		{
			m_spItemId = rewardData.itemId;
			if (rewardData.itemType == 37)
			{
				TDPetSkin data = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(rewardData.itemId, showErrorTips: false);
				TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.kiboId);
				m_txtSkinName.Value = data.name.value;
				m_txtChaName.Value = data2.name.value;
				m_activeGift.Value = true;
				InitNormalGift();
				m_spItemType = 37;
				break;
			}
			if (rewardData.itemType == 39)
			{
				TDHeroClothing data3 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(rewardData.itemId);
				TDHero data4 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data3.hero);
				m_txtSkinName.Value = data3.name.value;
				m_txtChaName.Value = data4.name.value;
				m_activeFashion.Value = true;
				InitFashionSpecial();
				m_spItemType = 39;
				break;
			}
			if (rewardData.itemType == 34)
			{
				TDClothingItem data5 = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(rewardData.itemId);
				string value = string.Format(TDWordsTable.GetValue("ui_clothing_get_name"), data5.nameM.value, data5.nameF.value);
				m_txtSkinName.Value = value;
				m_txtChaName.Value = value;
				m_activeGift.Value = true;
				InitNormalGift();
				m_activeItemType.Value = true;
				m_txtItemType.Value = data5.typeDesc.value;
				m_spItemType = 34;
				break;
			}
			if (rewardData.itemType == 40)
			{
				TDHomeDormItem data6 = TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(rewardData.itemId);
				m_txtSkinName.Value = data6.name.value;
				m_txtChaName.Value = data6.name.value;
				m_activeSpItem.Value = true;
				InitSpItemGift();
				m_spItemType = 40;
				break;
			}
			if (rewardData.itemType == 41)
			{
				TDVehicle data7 = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(rewardData.itemId);
				m_txtSkinName.Value = data7.name.value;
				m_txtChaName.Value = data7.name.value;
				m_activeFashion.Value = true;
				InitFashionSpecial();
				m_spItemType = 41;
				break;
			}
		}
	}

	public void InitNormalGift()
	{
		m_rewardsList = RewardUtil.GetRewardDataList(m_purchaseConfig.item);
		m_scrollListGoods.Count = m_rewardsList.Count;
	}

	private void OnRefreshGiftCell(GameObject obj, int index, bool flag, CellIconBag cell)
	{
		string rewardName = RewardUtil.GetRewardName(m_rewardsList.get_Item(index));
		cell.SetGeneralContentWithCustomNumText(m_rewardsList.get_Item(index).itemType, m_rewardsList.get_Item(index).itemId, rewardName);
	}

	public void InitSpItemGift()
	{
		m_rewardsList = RewardUtil.GetRewardDataList(m_purchaseConfig.item);
		m_scrollListSpItem.Count = m_rewardsList.Count;
	}

	private void OnRefreshSpItemCell(GameObject obj, int index, bool flag, CellFashionIconReward cell)
	{
		cell.SetItemData(m_rewardsList.get_Item(index), m_needShowSpecialActive && index == 1, NeedShowGiftTag(index));
	}

	public bool NeedShowGiftTag(int index)
	{
		return m_purchaseConfig.giftTagIndex.Contains(index + 1);
	}

	public void InitFashionSpecial()
	{
		fashionPanel.SetData(m_itemData.goodsId);
	}

	public void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void RefreshBuyButton()
	{
		decimal num = 0m;
		ShopStore store = StoreManager.GetStore<ShopStore>();
		if (m_itemData.payByCash)
		{
			num = store.GetGoodsRealPrice(m_itemData.goodsId);
			m_txtLineNum.Value = ((m_purchaseConfig.specialPrice > 0) ? store.GetLinePriceByGoodsId(m_itemData.goodsId) : "");
		}
		else
		{
			num = m_purchaseConfig.costPurchaseDiamondNum;
			m_txtLineNum.Value = ((m_purchaseConfig.costDiamondOriginal > 0) ? m_purchaseConfig.costDiamondOriginal.ToString() : "");
		}
		m_activeBtnIconRoot.Value = !m_itemData.payByCash;
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("txtName", TDWordsTable.GetValue("notice_pageSpecialShopBuyTip_02"));
		luaTable.Set<string, Action>("callback", OnClickBuy);
		luaTable.Set("itemNumTxt", m_itemData.payByCash ? store.GetGoodsDisplayPrice(m_itemData.goodsId) : num.ToString("0"));
		luaTable.Set("itemType", 10);
		luaTable.Set("itemId", 901);
		if (!m_itemData.payByCash)
		{
			luaTable.Set("itemNum", m_purchaseConfig.costPurchaseDiamondNum);
			luaTable.Set("colorKey", "#F45757");
		}
		ModuleBtn moduleBtnBuy = m_moduleBtnBuy;
		if (moduleBtnBuy != null)
		{
			LuaTable scriptObject = moduleBtnBuy.scriptObject;
			if (scriptObject != null)
			{
				scriptObject.DoAction("setData", luaTable);
			}
		}
	}

	private void OnClickBuy()
	{
		double nowServer = TimeUtility.NowServer;
		if (nowServer < m_lastClickTime)
		{
			return;
		}
		m_lastClickTime = nowServer + 3.0;
		ShopStore shopStore = StoreManager.GetStore<ShopStore>();
		if (!shopStore.IsShopStillOnline(m_itemData.curShopId) || !shopStore.CheckGoodsBuyStatusAndTip(m_itemData.curShopId, m_itemData.goodsId))
		{
			return;
		}
		bool ownCharacter = true;
		Action action = () =>
		{
			if (ownCharacter)
			{
				if (m_itemData.payByCash)
				{
					shopStore.RechargeClickStaticPoint(m_itemData.goodsId);
					shopStore.BuyPurchaseGoods(m_itemData.curShopId, m_itemData.goodsId, 1, () =>
					{
						OnClickClose();
					});
				}
				else if (ChargeUtil.CheckPaidDiamondNoDebt() && shopStore.IsEnoughTiedDiamond(m_purchaseConfig.costPurchaseDiamondNum, () =>
				{
					OnClickClose();
				}))
				{
					shopStore.ReqPayPurchaseGoodsByDiamond(m_itemData.curShopId, m_itemData.goodsId, 1, () =>
					{
						OnClickClose();
					});
				}
			}
		};
		string text = string.Empty;
		if (m_spItemType == 39)
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(m_spItemId);
			if (!LuaShitManager.L_HeroStore.DoFunc<int, bool>("getHasHero", data.hero))
			{
				text = string.Format(TDWordsTable.GetValue("pay_heroclothing_not_hero"));
			}
		}
		if (m_spItemType == 40)
		{
			TDHomeDormItem data2 = TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(m_spItemId);
			if (!LuaShitManager.L_HeroStore.DoFunc<int, bool>("getHasHero", data2.heroId))
			{
				text = string.Format(TDWordsTable.GetValue("pay_heroclothing_not_hero"));
			}
		}
		if (m_spItemType == 37)
		{
			TDPetSkin data3 = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(m_spItemId, showErrorTips: false);
			bool gainPet = AzurWorld.petMgr.GetGainPet(data3.kiboId);
			bool gainPetGroup = AzurWorld.petMgr.GetGainPetGroup(data3.kiboId);
			if (!gainPet & gainPetGroup)
			{
				text = string.Format(TDWordsTable.GetValue("pay_petskin_not_pet_evolution"));
			}
			else if (!gainPet && !gainPetGroup)
			{
				text = string.Format(TDWordsTable.GetValue("pay_petskin_not_pet"));
			}
		}
		if (text != string.Empty)
		{
			ownCharacter = false;
			GameUtil.ShowCommonTip(new PageCommonTipParams
			{
				txtContent = text,
				confirmCallback = () =>
				{
					ownCharacter = true;
				},
				pageClosedCallback = action
			});
		}
		else
		{
			action();
		}
	}

	private void InitCountDownInfo()
	{
		if (m_itemData.deadTime > 0.0)
		{
			SetCountdownDisplay(show: true, GetCountdownText(m_itemData.deadTime));
			m_countdownTimerId = TimerMgr.instance.Repeat(OnCountdownTick, 1f);
		}
		else
		{
			m_activeLeftTime.Value = false;
		}
	}

	private void OnCountdownTick(float _)
	{
		double nowServer = TimeUtility.NowServer;
		if (m_itemData.deadTime <= nowServer)
		{
			StopCountdown();
			SetCountdownDisplay(show: false, string.Empty);
			OnClickClose();
		}
		else
		{
			SetCountdownDisplay(show: true, GetCountdownText(m_itemData.deadTime));
		}
	}

	private static string GetCountdownText(double deadTime)
	{
		return TimeUtility.LeftCountdownShow(deadTime, TimeUtility.LeftCountdownShowType.MALL_WORD);
	}

	protected void SetCountdownDisplay(bool show, string text)
	{
		m_activeLeftTime.Value = show;
		m_txtLeftTime.Value = text ?? string.Empty;
	}

	private void StopCountdown()
	{
		if (m_countdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_countdownTimerId);
			m_countdownTimerId = -1;
		}
	}

	public void OnRefreshTopBar()
	{
		InitCurrencyList();
	}
}
