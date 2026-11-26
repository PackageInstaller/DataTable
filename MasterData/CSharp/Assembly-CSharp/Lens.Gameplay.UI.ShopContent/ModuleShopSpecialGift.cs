using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopSpecialGift : UIModule, IShopContentModule
{
	protected const string ON_CLICK_QUESTION = "onClick_question";

	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_DES = "txt_des";

	protected const string ACTIVE_GIFT_BTN_BUY = "active_giftBtnBuy";

	protected const string ACTIVE_PURCHASED = "active_purchased";

	protected const string ON_CLICK_BUY = "onClick_buy";

	protected const string ACTIVE_SHOP_TAG = "active_shop_tag";

	protected const string MODULE_SHOP_TAG = "module_shop_tag";

	protected const string ACTIVE_LIMIT_TIME = "active_limit_time";

	protected const string TXT_TIME = "txt_time";

	protected const string TXT_MONEY = "txt_money";

	protected LButtonBinderWrap<UnityAction> m_onClickQuestion;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDes;

	protected GameObjectBinderWrapBool m_activeGiftBtnBuy;

	protected GameObjectBinderWrapBool m_activePurchased;

	protected LButtonBinderWrap<UnityAction> m_onClickBuy;

	protected GameObjectBinderWrapBool m_activeShopTag;

	protected UIBindingBinderWrap<ShopTagItem> m_moduleShopTag;

	protected GameObjectBinderWrapBool m_activeLimitTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMoney;

	protected const string GOODS_LIST = "goodsList";

	protected RectTransform m_goodsList;

	private TableComponent<GoodsCellSpecialGift> m_tableComponent;

	private readonly List<TDMallShopGiftpackLogin> m_goodsEntries = new List<TDMallShopGiftpackLogin>();

	private int m_currentShopId = -1;

	private int m_goodsPurchaseId;

	private bool m_isPurchased;

	private ShopStore shopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_goodsList = bind.GetComponent<RectTransform>("goodsList");
		m_onClickQuestion = new LButtonBinderWrap<UnityAction>("onClick_question", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtDes = new LTextMeshProUGUIBinderWrap<string>("txt_des", bind);
		m_activeGiftBtnBuy = new GameObjectBinderWrapBool("active_giftBtnBuy", bind);
		m_activePurchased = new GameObjectBinderWrapBool("active_purchased", bind);
		m_onClickBuy = new LButtonBinderWrap<UnityAction>("onClick_buy", bind);
		m_activeShopTag = new GameObjectBinderWrapBool("active_shop_tag", bind);
		m_moduleShopTag = new UIBindingBinderWrap<ShopTagItem>("module_shop_tag", bind, this);
		m_activeLimitTime = new GameObjectBinderWrapBool("active_limit_time", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_txtMoney = new LTextMeshProUGUIBinderWrap<string>("txt_money", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleShopTag.Dispose();
	}

	public override void Created()
	{
		m_tableComponent = AddComponent<TableComponent<GoodsCellSpecialGift>>();
		m_onClickQuestion.Add = OnClickQuestion;
		m_onClickBuy.Add = OnClickBuy;
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.NovicePackSync, OnNovicePackSync);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyPurchaseGoods, OnBuyPurchaseGoods);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.GetMallSDKInfo, OnGetMallSDKInfo);
	}

	public override void OnClose()
	{
		m_onClickQuestion.Remove = OnClickQuestion;
		m_onClickBuy.Remove = OnClickBuy;
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.NovicePackSync, OnNovicePackSync);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyPurchaseGoods, OnBuyPurchaseGoods);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.GetMallSDKInfo, OnGetMallSDKInfo);
	}

	public void OnSumTabChanged(int sumTabId)
	{
		RefreshGoodsList(sumTabId);
	}

	private void RefreshGoodsList(int shopId)
	{
		m_currentShopId = shopId;
		m_goodsEntries.Clear();
		TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopId, showErrorTips: false);
		if (!(data == null))
		{
			m_txtTitle.Value = TDWordsTable.GetValue("ui_shop_giftpack_login_name_101");
			m_txtDes.Value = TDWordsTable.GetValue("ui_shop_giftpack_login_desc");
			m_goodsPurchaseId = 0;
			List<int> shopFullGoodsList = shopStore.GetShopFullGoodsList(shopId);
			if (shopFullGoodsList != null && shopFullGoodsList.Count > 0)
			{
				m_goodsPurchaseId = shopFullGoodsList.get_Item(0);
			}
			RefreshByNovicePackInfo();
			InitTimeShow(data);
			RefreshShopTag();
			RefreshMoneyText();
			List<TDMallShopGiftpackLogin> dataByGroupId = TDMallShopGiftpackLoginTable.GetDataByGroupId(ParseSharpSeparatedIntAt(data.param, 1));
			if (dataByGroupId != null && dataByGroupId.Count != 0)
			{
				m_goodsEntries.AddRange(dataByGroupId);
				RefreshCells();
			}
		}
	}

	private void RefreshPurchaseState()
	{
		m_activeGiftBtnBuy.Value = !m_isPurchased;
		m_activePurchased.Value = m_isPurchased;
	}

	private void RefreshCells()
	{
		if (!(m_goodsList == null))
		{
			for (int i = 0; i < m_goodsList.childCount && i < m_goodsEntries.Count; i++)
			{
				GameObject go = m_goodsList.GetChild(i).gameObject;
				TDMallShopGiftpackLogin tDMallShopGiftpackLogin = m_goodsEntries.get_Item(i);
				SpecialGiftState cellState = GetCellState(tDMallShopGiftpackLogin);
				m_tableComponent.Spawn(go, i).SetData(tDMallShopGiftpackLogin, cellState);
			}
		}
	}

	private SpecialGiftState GetCellState(TDMallShopGiftpackLogin entry)
	{
		NovicePackInfo novicePackInfo = shopStore?.NovicePackInfo;
		if (novicePackInfo == null)
		{
			return SpecialGiftState.Locked;
		}
		if (novicePackInfo.status == NovicePackStatus.NpsUnbought)
		{
			return SpecialGiftState.Locked;
		}
		uint day = (uint)entry.day;
		uint id = (uint)entry.id;
		if (novicePackInfo.alreadyFetcheds != null)
		{
			uint[] alreadyFetcheds = novicePackInfo.alreadyFetcheds;
			for (int i = 0; i < alreadyFetcheds.Length; i++)
			{
				if (alreadyFetcheds[i] == id)
				{
					return SpecialGiftState.Done;
				}
			}
		}
		if (novicePackInfo.loginDays < day)
		{
			return SpecialGiftState.Locked;
		}
		if (novicePackInfo.status == NovicePackStatus.NpsBought)
		{
			return SpecialGiftState.Ready;
		}
		return SpecialGiftState.Locked;
	}

	private void OnClickQuestion()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("groupId", 510);
		UIManager.Open("pageCommonIntroduction", luaOptions);
	}

	private void OnClickBuy()
	{
		if (m_goodsPurchaseId > 0 && m_currentShopId > 0)
		{
			shopStore?.OpenBuyTipModel(m_goodsPurchaseId);
			shopStore.ClickMallGiftStaticPoint(m_goodsPurchaseId);
		}
	}

	private void OnNovicePackSync(EShopEvent id, VarList args)
	{
		if (m_currentShopId > 0)
		{
			RefreshByNovicePackInfo();
			RefreshCells();
		}
	}

	private void OnBuyPurchaseGoods(EShopEvent id, VarList args)
	{
		if (args != null && args.count >= 2)
		{
			int num = args.GetInt(0);
			int num2 = args.GetInt(1);
			if (num == m_currentShopId && num2 == m_goodsPurchaseId)
			{
				RefreshByNovicePackInfo();
				RefreshCells();
			}
		}
	}

	private void RefreshByNovicePackInfo()
	{
		NovicePackInfo novicePackInfo = shopStore?.NovicePackInfo;
		m_isPurchased = novicePackInfo != null && novicePackInfo.status == NovicePackStatus.NpsBought;
		RefreshPurchaseState();
	}

	private void InitTimeShow(TDMallShop shopData)
	{
		if (shopData.timelimit > 0 && AzurWorld.CommonTimeManager.TryGetStartTime(shopData.timelimit, out var startTime) && AzurWorld.CommonTimeManager.TryGetEndTime(shopData.timelimit, out var endTime))
		{
			string timeTxt = TimeUtility.GetTimeStringWithFormat(startTime) + "-" + TimeUtility.GetTimeStringWithFormat(endTime);
			SetTimeTxt(timeTxt);
			OnShowDateTime();
		}
		else
		{
			OnHideDateTime();
		}
	}

	private void SetTimeTxt(string txt)
	{
		if (bind != null)
		{
			m_txtTime.Value = txt;
		}
	}

	private void OnHideDateTime()
	{
		SetTimeTxt("");
		m_activeLimitTime.Value = false;
	}

	private void OnShowDateTime()
	{
		m_activeLimitTime.Value = true;
	}

	private void RefreshShopTag()
	{
		if (m_goodsPurchaseId > 0)
		{
			TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsPurchaseId, showErrorTips: false);
			if (data != null)
			{
				RefreshSpecialTips(data.specialTips);
				return;
			}
		}
		RefreshSpecialTips(null);
	}

	private void OnGetMallSDKInfo(EShopEvent id, VarList args)
	{
		if (m_goodsPurchaseId > 0 && args.GetInt(0) == m_goodsPurchaseId)
		{
			RefreshMoneyText();
		}
	}

	private void RefreshMoneyText()
	{
		if (bind != null)
		{
			if (m_goodsPurchaseId > 0)
			{
				string goodsDisplayPrice = shopStore.GetGoodsDisplayPrice(m_goodsPurchaseId);
				m_txtMoney.Value = TDWordsTable.Get("ui_shop_giftpack_login_buybtn_desc", goodsDisplayPrice);
			}
			else
			{
				m_txtMoney.Value = "";
			}
		}
	}

	private void RefreshSpecialTips(List<string> specialTips)
	{
		if (specialTips != null && specialTips.Count > 0)
		{
			m_activeShopTag.Value = true;
			m_moduleShopTag.Value.SetTagType(specialTips.get_Item(0), (specialTips.Count > 1) ? specialTips.get_Item(1) : null);
		}
		else
		{
			m_activeShopTag.Value = false;
		}
	}

	public void onEvent_refreshSpecialGift()
	{
		if (m_currentShopId > 0)
		{
			RefreshGoodsList(m_currentShopId);
		}
	}

	public static List<int> ParseSharpSeparatedIntList(string str)
	{
		List<int> list = new List<int>();
		if (string.IsNullOrEmpty(str))
		{
			return list;
		}
		string[] array = str.Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	public static int ParseSharpSeparatedIntAt(string str, int index, int defaultValue = 0)
	{
		List<int> list = ParseSharpSeparatedIntList(str);
		if (index < 0 || index >= list.Count)
		{
			return defaultValue;
		}
		return list.get_Item(index);
	}
}
