using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class CellPTShopGoods : GoodsCellBase
{
	private double m_deadTime;

	private int m_countdownTimerId = -1;

	private const string SHOP_TAG = "shopTag";

	private const string ACTIVE_CELL_TAG = "active_cellShopTag";

	private const string ROOT_ACTIVE = "active_root";

	private const string EMPTY_ACTIVE = "active_empty";

	private const string ACTIVE_STOCK = "active_stock";

	private const string NEWTAG_ACTIVE = "active_newTag";

	private const string ACTIVE_STATUS = "active_status";

	private const string ACTIVE_FX = "active_FX";

	private const string PET_CROWN_OBJ = "pet_crown_obj";

	private const string PET_CROWN_IMG = "pet_crown_img";

	private const string PET_STAR_COLOR_OBJ = "pet_star_color_obj";

	private const string PET_FLASH_OBJ = "pet_flash_obj";

	private const string PET_FLASH_STAR_OBJ = "pet_flash_star_obj";

	private const string CTRL_ITEM_ICON = "ctrl_item_icon";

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

	private LUIStateController m_itemIconSCon;

	private GameObjectBinderWrapBool m_petCrownObj;

	private LImageBinderWrap<string> m_petCrownImg;

	private GameObjectBinderWrapBool m_starColorObj;

	private GameObjectBinderWrapBool m_flashObj;

	private GameObjectBinderWrapBool m_flashStarObj;

	private UIBindingBinderWrap<CellconPetCardEffects> m_petCardEffects;

	private bool m_isGroupUnlock;

	private int m_unlockCountdownTimerId = -1;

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
		m_petCrownObj = new GameObjectBinderWrapBool("pet_crown_obj", bind);
		m_petCrownImg = new LImageBinderWrap<string>("pet_crown_img", bind);
		m_starColorObj = new GameObjectBinderWrapBool("pet_star_color_obj", bind);
		m_flashObj = new GameObjectBinderWrapBool("pet_flash_obj", bind);
		m_flashStarObj = new GameObjectBinderWrapBool("pet_flash_star_obj", bind);
		m_itemIconSCon = bind.GetComponent<LUIStateController>("ctrl_item_icon");
		m_petCardEffects = new UIBindingBinderWrap<CellconPetCardEffects>("pet_card_effects", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_shopTag.Dispose();
		m_petCardEffects.Dispose();
	}

	public override void Created()
	{
		m_shopTagModule = m_shopTag.Value;
		m_activeCellTag.Value = true;
	}

	public void SetDataFromGoods(int goodsId, int shopId, bool isGroupUnlock)
	{
		StopCountdown();
		m_goodsId = goodsId;
		m_shopId = shopId;
		m_isGroupUnlock = isGroupUnlock;
		m_rootActive.Value = goodsId != -1;
		m_emptyActive.Value = goodsId == -1;
		if (goodsId == -1)
		{
			m_activeStatus.Value = false;
			return;
		}
		ulong goodsEndtime = StoreManager.GetStore<ShopStore>().GetGoodsEndtime(m_goodsId);
		m_deadTime = ((goodsEndtime != 0) ? ((double)goodsEndtime) : 0.0);
		ApplyGoodsDisplay();
		if (m_deadTime > 0.0 && m_deadTime >= TimeUtility.NowServer)
		{
			StartCountdown();
		}
	}

	private void ApplyGoodsDisplay()
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(m_goodsId);
		ShopStore store = StoreManager.GetStore<ShopStore>();
		ShopItem singleShopItem = store.GetSingleShopItem(m_shopId, m_goodsId);
		string goodsIcon = GetGoodsIcon(m_goodsId, data);
		string name = data.goodsName?.value ?? string.Empty;
		string goodsCostDisplayWithEnoughColor = GetGoodsCostDisplayWithEnoughColor(data);
		string currencyIcon = GetCurrencyIcon(data);
		bool currencyActive = data.costId != null && data.costId.Count == 1 && data.costId.get_Item(0).Count >= 3 && data.costId.get_Item(0).get_Item(2) > 0;
		bool flag = m_deadTime > 0.0;
		string refreshTime = (flag ? GetCountdownText(m_deadTime) : string.Empty);
		int shopItemStockNum = store.GetShopItemStockNum(m_shopId, m_goodsId);
		string template = data.limitTxt.value;
		string text = store.CheckFirstMonthSpLimit(m_shopId, m_goodsId);
		if (text != string.Empty)
		{
			template = text;
		}
		string stockText = GetStockText(template, shopItemStockNum, data.goodsNum);
		bool value = IsStockLimited(data.limitTxt, data.goodsNum);
		bool flag2 = data.specialPrice > 0;
		string specialPrice = (flag2 ? data.specialPrice.ToString() : null);
		int num = 1;
		if (m_isGroupUnlock)
		{
			num = store.GetShopItemStatus(m_shopId, m_goodsId);
		}
		bool flag3 = num == 1;
		bool flag4 = num == 2;
		bool flag5 = false;
		var (num2, itemId) = RewardUtil.GetFirstPairFromRewardStr(data.item);
		if (num2 == 5 || num2 == 30)
		{
			name = GetPetName(num2, itemId);
		}
		SetDisplay(goodsIcon, name, goodsCostDisplayWithEnoughColor, currencyIcon, flag, refreshTime, flag4, flag3, stockText, flag5, currencyActive, flag2, specialPrice);
		m_activeStock.Value = value;
		List<int> unlockProgress = BuildUnlockProgressList(singleShopItem?.unlockProgresses);
		string lockText = (flag3 ? GetLockText(data.unlockParam, data.unlockDesc, unlockProgress) : string.Empty);
		SetDisplayState(flag4, flag3, stockText ?? string.Empty, flag5, lockText);
		SetItemBg($"UI/Atlas/ShopPage/tex_store_exchange_bg_rarity{data.rarity}.png");
		m_activeFx.Value = data.rarity > 2;
		RefreshTagStatus(data.specialTips);
		m_newTagActive.Value = data.redDots > 0 && store.GetNonMallShopReddotStatus(m_goodsId);
		if (!flag4)
		{
			flag3 = !OnCheckLockStatus(data, flag3, GetLockText(data.unlockParam, data.unlockDesc, unlockProgress));
		}
		m_activeStatus.Value = flag3 | flag4 | flag5;
		RefreshItemIconControl(num2);
		RefreshPetView(num2, itemId, m_starColorObj, m_flashObj, m_flashStarObj, m_petCrownObj, m_petCrownImg);
		int num3 = data.shiningflashfx;
		if (num3 > 0 && (flag3 | flag4))
		{
			num3 = 0;
		}
		m_petCardEffects.Value.SetEffectsByType(num3);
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

	private bool OnCheckLockStatus(TDGoods tdGoods, bool lockActive, string lockText)
	{
		TDShop tdShop = TDBaseTable<TDShopTable, TDShop, int>.GetData(m_shopId);
		bool m_isUnlock = !lockActive;
		string unlockDesc = lockText;
		ulong m_needCountDownTime = 0uL;
		bool isStageCountdown = false;
		int maxUnlockTime = GetMaxUnlockTime(tdGoods.timelimit, tdShop.timelimit);
		ulong startTime;
		ulong startTime3;
		if (!WorldAdapter.CheckConditionIsComplete(tdShop.unlockCondition, isGroup: true))
		{
			m_isUnlock = false;
			unlockDesc = GetRealUnlockDesc(tdShop, tdGoods);
		}
		else if (AzurWorld.CommonTimeManager.TryGetStartTime(tdShop.timelimit, out startTime) && (double)startTime > TimeUtility.NowServer)
		{
			m_isUnlock = false;
			m_needCountDownTime = startTime;
			isStageCountdown = true;
			unlockDesc = GetTimeUnlockTimeText(startTime);
		}
		else if (!string.IsNullOrEmpty(tdGoods.commonCondition))
		{
			m_isUnlock = WorldAdapter.CheckConditionIsComplete(tdGoods.commonCondition, isGroup: true);
			ulong startTime2;
			if (!m_isUnlock)
			{
				unlockDesc = GetRealUnlockDesc(tdShop, tdGoods);
			}
			else if (AzurWorld.CommonTimeManager.TryGetStartTime(maxUnlockTime, out startTime2) && (double)startTime2 > TimeUtility.NowServer)
			{
				m_needCountDownTime = startTime2;
				unlockDesc = GetTimeUnlockTimeText(m_needCountDownTime);
				m_isUnlock = false;
			}
		}
		else if (AzurWorld.CommonTimeManager.TryGetStartTime(maxUnlockTime, out startTime3) && (double)startTime3 > TimeUtility.NowServer)
		{
			m_isUnlock = false;
			m_needCountDownTime = startTime3;
			unlockDesc = GetTimeUnlockTimeText(m_needCountDownTime);
		}
		StopUnLockCountdown();
		OnRefreshUnlockDesc(unlockDesc);
		if (!m_isUnlock && m_needCountDownTime != 0)
		{
			m_unlockCountdownTimerId = TimerMgr.instance.Repeat((float _) =>
			{
				if (TimeUtility.NowServer >= (double)m_needCountDownTime)
				{
					StopUnLockCountdown();
					if (isStageCountdown)
					{
						m_isGroupUnlock = WorldAdapter.CheckConditionIsComplete(tdShop.unlockCondition, isGroup: true);
						ApplyGoodsDisplay();
					}
					else
					{
						m_isUnlock = true;
						OnRefreshUnlockStatus(m_isUnlock);
					}
				}
				else
				{
					OnRefreshUnlockDesc(GetTimeUnlockTimeText(m_needCountDownTime));
				}
			}, 0.1f);
		}
		OnRefreshUnlockStatus(m_isUnlock);
		return m_isUnlock;
	}

	private string GetTimeUnlockTimeText(double endTime)
	{
		return StringTool.Format(TDWordsTable.GetValue("shop_ptgoods_unlock_timelimit"), TimeUtility.LeftCountdownShow(endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD));
	}

	private int GetMaxUnlockTime(int limitTime1, int limitTime2)
	{
		AzurWorld.CommonTimeManager.TryGetStartTime(limitTime1, out var startTime);
		AzurWorld.CommonTimeManager.TryGetStartTime(limitTime2, out var startTime2);
		if (startTime <= startTime2)
		{
			return limitTime2;
		}
		return limitTime1;
	}

	private string GetRealUnlockDesc(TDShop tdShop, TDGoods tdGoods)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(tdShop.unlockCondition))
		{
			if (!WorldAdapter.CheckConditionIsComplete(tdShop.unlockCondition, isGroup: true))
			{
				if (tdShop.unlockConditionDesc != null)
				{
					result = tdShop.unlockConditionDesc.value;
				}
			}
			else if (CheckUnlockDescValid(tdGoods.unlockDesc))
			{
				result = tdGoods.unlockDesc.get_Item(0).value;
			}
		}
		else if (CheckUnlockDescValid(tdGoods.unlockDesc))
		{
			result = tdGoods.unlockDesc.get_Item(0).value;
		}
		return result;
	}

	private bool CheckUnlockDescValid(List<LangString> unlockDesc)
	{
		if (unlockDesc != null && unlockDesc.Count > 0 && unlockDesc.get_Item(0).value != unlockDesc.get_Item(0).langKey.ToString())
		{
			return unlockDesc.get_Item(0).value != "-1";
		}
		return false;
	}

	private void StopUnLockCountdown()
	{
		if (m_unlockCountdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_unlockCountdownTimerId);
			m_unlockCountdownTimerId = -1;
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

	private string GetGoodsIcon(int goodsId, TDGoods data)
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
		if (firstRewardData.itemType == 5 || firstRewardData.itemType == 30)
		{
			int key = firstRewardData.itemId;
			int isSpecial = 0;
			if (firstRewardData.itemType == 30)
			{
				key = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(firstRewardData.itemId).petId;
				isSpecial = TDPetCustomizedTable.ResolvePetCustomizedVariant(firstRewardData.itemId).specialColor;
			}
			TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(key);
			if (data2.rowOffset == 0)
			{
				return "";
			}
			return data2.GetPetIcon(isSpecial);
		}
		if (firstRewardData.itemType == 0 && firstRewardData.itemId == 0)
		{
			return string.Empty;
		}
		return RewardUtil.GetRewardIcon(firstRewardData);
	}

	public void RefreshCostDisplay()
	{
		if (m_goodsId > 0)
		{
			TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(m_goodsId);
			SetCostDisplay(GetGoodsCostDisplayWithEnoughColor(data));
		}
	}

	private string GetGoodsCostDisplayWithEnoughColor(TDGoods data)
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
		string colorKey = "#FFFFFF";
		if (num > 0 && LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", list.get_Item(0), list.get_Item(1)) < num)
		{
			colorKey = "#FF5E63";
		}
		return GameUtil.FillColor(key, colorKey);
	}

	private string GetCurrencyIcon(TDGoods data)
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

	private string GetStockText(string template, int remainPurchaseNum, int stockNum)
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

	private bool IsStockLimited(LangString limitTxt, int stockNum)
	{
		if (stockNum <= 0)
		{
			return false;
		}
		return !string.IsNullOrEmpty(limitTxt?.value);
	}

	private string GetCountdownText(double deadTime)
	{
		return TimeUtility.LeftCountdownShow(deadTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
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

	public override void Destroy()
	{
		StopCountdown();
		StopUnLockCountdown();
		base.Destroy();
	}

	protected override void OnItemClicked()
	{
		if (m_shopId > 0 && m_goodsId > 0)
		{
			ShopStore store = StoreManager.GetStore<ShopStore>();
			int shopItemSlotId = (int)store.GetShopItemSlotId(m_shopId, m_goodsId);
			store.OpenNoneMallBuyTipModel(m_shopId, m_goodsId, shopItemSlotId);
			ClearNewTagReddot(store);
		}
	}

	private void ClearNewTagReddot(ShopStore shopStore)
	{
		if (m_newTagActive.Value)
		{
			m_newTagActive.Value = false;
			int shopItemSlotId = (int)shopStore.GetShopItemSlotId(m_shopId, m_goodsId);
			shopStore.ReqShopGoodsTip(m_shopId, shopItemSlotId, m_goodsId);
		}
	}

	protected override void BuyGoodsSuccess(int shopId, int goodsId)
	{
		if (shopId == m_shopId && m_goodsId == goodsId)
		{
			SetDataFromGoods(m_goodsId, m_shopId, m_isGroupUnlock);
		}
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
}
