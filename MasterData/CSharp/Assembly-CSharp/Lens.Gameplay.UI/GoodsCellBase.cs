using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Shop;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class GoodsCellBase : UIModule
{
	private const string TXT_NAME = "txt_name";

	private const string IMG_CURRENCY = "img_currency";

	private const string TXT_COST = "txt_cost";

	private const string STOCK_TEXT = "stockText";

	private const string SOLD_OUT_MASK = "soldOutMask";

	private const string TIME_REFRESH = "timeRefresh";

	private const string LOCK_ACTIVE = "lockActive";

	private const string CURRENCY_ACTIVE = "currencyActive";

	private const string ITEM_ICON = "itemIcon";

	private const string ITEM_BG = "itemBg";

	private const string TXT_REFRESH_TIME = "txt_refreshTime";

	private const string ON_CLICK = "onClick";

	private const string HERO_STAR_MASK = "heroStarMask";

	private const string SPECIAL_PRICE_ACTIVE = "specialPriceActive";

	private const string TXT_SPECIAL_PRICE = "txt_specialPrice";

	protected const string GO_ITEM = "go_item";

	private const string TXT_LOCK = "txt_lock";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LImageBinderWrap<string> m_imgCurrency;

	private LTextMeshProUGUIBinderWrap<string> m_txtCost;

	private LTextMeshProUGUIBinderWrap<string> m_stockText;

	private GameObjectBinderWrapBool m_soldOutMask;

	private GameObjectBinderWrapBool m_timeRefresh;

	private GameObjectBinderWrapBool m_lockActive;

	private GameObjectBinderWrapBool m_currencyActive;

	private LImageBinderWrap<string> m_itemIcon;

	private LImageBinderWrap<string> m_itemBg;

	private LTextMeshProUGUIBinderWrap<string> m_txtRefreshTime;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private GameObjectBinderWrapBool m_heroStarMask;

	private GameObjectBinderWrapBool m_specialPriceActive;

	private LTextMeshProUGUIBinderWrap<string> m_txtSpecialPrice;

	protected GameObjectBinderWrapBool m_goItem;

	private LTextMeshProUGUIBinderWrap<string> m_txtLock;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgCurrency = new LImageBinderWrap<string>("img_currency", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txt_cost", bind);
		m_stockText = new LTextMeshProUGUIBinderWrap<string>("stockText", bind);
		m_soldOutMask = new GameObjectBinderWrapBool("soldOutMask", bind);
		m_timeRefresh = new GameObjectBinderWrapBool("timeRefresh", bind);
		m_lockActive = new GameObjectBinderWrapBool("lockActive", bind);
		m_currencyActive = new GameObjectBinderWrapBool("currencyActive", bind);
		m_itemIcon = new LImageBinderWrap<string>("itemIcon", bind);
		m_itemBg = new LImageBinderWrap<string>("itemBg", bind);
		m_txtRefreshTime = new LTextMeshProUGUIBinderWrap<string>("txt_refreshTime", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_heroStarMask = new GameObjectBinderWrapBool("heroStarMask", bind);
		m_specialPriceActive = new GameObjectBinderWrapBool("specialPriceActive", bind);
		m_txtSpecialPrice = new LTextMeshProUGUIBinderWrap<string>("txt_specialPrice", bind);
		m_goItem = new GameObjectBinderWrapBool("go_item", bind);
		m_txtLock = new LTextMeshProUGUIBinderWrap<string>("txt_lock", bind);
		m_onClick.Add = OnItemClicked;
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyGoods, OnBuyGoods);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyPurchaseGoods, OnBuyGoods);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyGoods, OnBuyGoods);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyPurchaseGoods, OnBuyGoods);
	}

	protected void SetDisplay(string itemIcon, string name, string cost, string currencyIcon, bool showTimeRefresh = false, string refreshTime = null, bool soldOut = false, bool lockActive = false, string stockText = null, bool heroStarMask = false, bool currencyActive = true, bool showSpecialPrice = false, string specialPrice = null)
	{
		m_itemIcon.Value = itemIcon ?? string.Empty;
		m_txtName.Value = name ?? string.Empty;
		m_txtCost.Value = cost ?? string.Empty;
		m_imgCurrency.Value = currencyIcon ?? string.Empty;
		m_timeRefresh.Value = showTimeRefresh;
		m_txtRefreshTime.Value = refreshTime ?? string.Empty;
		SetDisplayState(soldOut, lockActive, stockText ?? string.Empty, heroStarMask);
		m_currencyActive.Value = currencyActive;
		m_specialPriceActive.Value = showSpecialPrice;
		m_txtSpecialPrice.Value = specialPrice ?? string.Empty;
	}

	protected void OnRefreshGoodsName(string newName)
	{
		m_txtName.Value = newName;
	}

	protected void SetItemBg(string bg)
	{
		m_itemBg.Value = bg ?? string.Empty;
	}

	protected void SetDisplayState(bool? soldOut = null, bool? lockActive = null, string stockText = null, bool? heroStarMask = null, string lockText = null)
	{
		if (soldOut.HasValue)
		{
			m_soldOutMask.Value = soldOut.Value;
		}
		if (lockActive.HasValue)
		{
			m_lockActive.Value = lockActive.Value;
		}
		if (stockText != null)
		{
			m_stockText.Value = stockText;
		}
		if (heroStarMask.HasValue)
		{
			m_heroStarMask.Value = heroStarMask.Value;
		}
		if (lockText != null)
		{
			m_txtLock.Value = lockText;
		}
	}

	protected void OnRefreshUnlockDesc(string unlockDesc)
	{
		m_txtLock.Value = unlockDesc;
	}

	protected void OnRefreshUnlockStatus(bool isUnlock)
	{
		m_lockActive.Value = !isUnlock;
	}

	protected void SetDiscount(string discount)
	{
		m_specialPriceActive.Value = discount != string.Empty;
		m_txtSpecialPrice.Value = discount ?? string.Empty;
	}

	protected void SetCountdownDisplay(bool show, string text)
	{
		m_timeRefresh.Value = show;
		m_txtRefreshTime.Value = text ?? string.Empty;
	}

	protected void SetCostDisplay(string cost)
	{
		m_txtCost.Value = cost ?? string.Empty;
	}

	protected void RefreshCostDisplayFromPurchaseSDK(string cost, bool showSpecialPrice = false, string specialPrice = null)
	{
		if (!string.IsNullOrEmpty(cost))
		{
			m_txtCost.Value = cost;
			m_specialPriceActive.Value = showSpecialPrice;
			m_txtSpecialPrice.Value = (showSpecialPrice ? (specialPrice ?? string.Empty) : string.Empty);
		}
	}

	protected virtual void OnItemClicked()
	{
	}

	protected void OnBuyGoods(EShopEvent id, VarList args)
	{
		int shopId = args.GetInt(0);
		int goodsId = args.GetInt(1);
		BuyGoodsSuccess(shopId, goodsId);
	}

	protected virtual void BuyGoodsSuccess(int shopId, int goodsId)
	{
	}

	protected void RefreshPetView(int itemType, int itemId, GameObjectBinderWrapBool starColorObj, GameObjectBinderWrapBool flashObj, GameObjectBinderWrapBool flashStarColorObj, GameObjectBinderWrapBool petCrownObj, LImageBinderWrap<string> petCrownImg)
	{
		starColorObj.Value = false;
		flashObj.Value = false;
		flashStarColorObj.Value = false;
		petCrownObj.Value = false;
		if (itemType == 5 || itemType == 30)
		{
			SetItemBg("UI/Atlas/ShopPage/tex_store_exchange_bg_rarity4.png");
			SetPetCrown(itemType, itemId, petCrownObj, petCrownImg);
			int num = 0;
			int num2 = 0;
			if (itemType == 30)
			{
				_ = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(itemId).petId;
				(int specialColor, int starColor, int isFlash) tuple = TDPetCustomizedTable.ResolvePetCustomizedVariant(itemId);
				num = tuple.starColor;
				num2 = tuple.isFlash;
			}
			if (num > 0 && num2 > 0)
			{
				flashStarColorObj.Value = true;
			}
			else if (num > 0)
			{
				starColorObj.Value = true;
			}
			else if (num2 > 0)
			{
				flashObj.Value = true;
			}
		}
	}

	private void SetPetCrown(int itemType, int itemId, GameObjectBinderWrapBool petCrownObj, LImageBinderWrap<string> petCrownImg)
	{
		petCrownObj.Value = false;
		if (itemType == 30)
		{
			string value = LuaShitManager.L_PetStore.DoFunc<int, string>("getPetCustomizedCrownPixelIcon", itemId);
			petCrownObj.Value = !string.IsNullOrEmpty(value);
			if (petCrownObj.Value)
			{
				petCrownImg.Value = value;
			}
		}
	}

	protected string GetPetName(int itemType, int itemId)
	{
		int key = itemId;
		int num = 0;
		int num2 = 0;
		if (itemType == 30)
		{
			key = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(itemId).petId;
			(num, num2, _) = TDPetCustomizedTable.ResolvePetCustomizedVariant(itemId);
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(key);
		if (num > 0)
		{
			if (data.GetPetNameSp(num - 1) != null)
			{
				return data.GetPetNameSp(num - 1).ToString();
			}
			MJLog.LogError("GoodsCellBase isSpecial = {0} nameSp is null", num);
			return "";
		}
		if (num2 > 0)
		{
			return data.GetPetNameColorful().ToString();
		}
		return data.name.ToString();
	}

	public override void Created()
	{
	}
}
