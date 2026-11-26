using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Modules;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellFurnitureGoods : UIModule
{
	private const string TXT_FAVOR_VALUE = "txt_favorValue";

	private const string TXT_LIMIT_TIME = "txt_limitTime";

	private const string GO_INTERACT = "go_interact";

	private const string TXT_NAME = "txt_name";

	private const string TXT_DESC = "txt_desc";

	private const string IMG_ICON = "img_icon";

	private const string GO_SOLDOUT = "go_soldout";

	private const string GO_RECOMMEND = "go_recommend";

	private const string LIST_STAR = "list_star";

	private const string STOCK_TEXT = "stockText";

	private const string ON_CLICK = "onClick";

	private const string GO_DEL_COST = "go_delCost";

	private const string TXT_COST = "txt_cost";

	private const string GO_CURRENCY_IMG = "go_currencyImg";

	private const string IMG_CURRENCY = "img_currency";

	private const string IMG_QUALITY = "img_quality";

	private const string TXT_DEL_COST = "txtDelCost";

	private LTextMeshProUGUIBinderWrap<string> m_txtFavorValue;

	private LTextMeshProUGUIBinderWrap<string> m_txtLimitTime;

	private GameObjectBinderWrapBool m_goInteract;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private LImageBinderWrap<string> m_imgIcon;

	private GameObjectBinderWrapBool m_goSoldout;

	private GameObjectBinderWrapBool m_goRecommend;

	private LListBinderModuleWrap<CellBagTipStar> m_listStar;

	private LTextMeshProUGUIBinderWrap<string> m_stockText;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private GameObjectBinderWrapBool m_goDelCost;

	private LTextMeshProUGUIBinderWrap<string> m_txtCost;

	private GameObjectBinderWrapBool m_goCurrencyImg;

	private LImageBinderWrap<string> m_imgCurrency;

	private LImageBinderWrap<string> m_imgQuality;

	private LTextMeshProUGUIBinderWrap<string> m_txtDelCost;

	private const string BOARD = "board";

	private const string CELL_GOODS_TAG = "cellGoodsTag";

	private UIDarkenSafeHelper m_board;

	private RectTransform m_cellGoodsTag;

	private readonly Dictionary<int, string> qualityIconTable = new Dictionary<int, string>
	{
		{ 2, "UI/Page/HomeFurnitureShop/tex_home_furniture_shop_bg_exchange_05.png" },
		{ 3, "UI/Page/HomeFurnitureShop/tex_home_furniture_shop_bg_exchange_07.png" },
		{ 4, "UI/Page/HomeFurnitureShop/tex_home_furniture_shop_bg_exchange_06.png" }
	};

	private int m_goodsRefreshTimer;

	private TimerComponent m_timer;

	private CellFurnitureItemTag m_moduleTag;

	public override void BindComponent()
	{
		base.BindComponent();
		m_board = bind.GetComponent<UIDarkenSafeHelper>("board");
		m_cellGoodsTag = bind.GetComponent<RectTransform>("cellGoodsTag");
		m_txtFavorValue = new LTextMeshProUGUIBinderWrap<string>("txt_favorValue", bind);
		m_txtLimitTime = new LTextMeshProUGUIBinderWrap<string>("txt_limitTime", bind);
		m_goInteract = new GameObjectBinderWrapBool("go_interact", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_goSoldout = new GameObjectBinderWrapBool("go_soldout", bind);
		m_goRecommend = new GameObjectBinderWrapBool("go_recommend", bind);
		m_listStar = new LListBinderModuleWrap<CellBagTipStar>("list_star", bind, this);
		m_stockText = new LTextMeshProUGUIBinderWrap<string>("stockText", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_goDelCost = new GameObjectBinderWrapBool("go_delCost", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txt_cost", bind);
		m_goCurrencyImg = new GameObjectBinderWrapBool("go_currencyImg", bind);
		m_imgCurrency = new LImageBinderWrap<string>("img_currency", bind);
		m_imgQuality = new LImageBinderWrap<string>("img_quality", bind);
		m_txtDelCost = new LTextMeshProUGUIBinderWrap<string>("txtDelCost", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listStar.Dispose();
	}

	public override void Created()
	{
		m_moduleTag = AddModule<CellFurnitureItemTag, GameObject>(this, m_cellGoodsTag.gameObject);
		m_onClick.Add = OnClickBtn;
		m_timer = AddComponent<TimerComponent>();
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			Refresh();
		}
	}

	private void OnClickBtn()
	{
		_ = options is CellFurnitureShopItemParams;
	}

	private void Refresh()
	{
		if (!(options is CellFurnitureShopItemParams cellFurnitureShopItemParams))
		{
			return;
		}
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(cellFurnitureShopItemParams.goodsId);
		List<RewardData> list = DataUtil.ParseRewardConfig(data.item);
		if (list.Count == 0)
		{
			return;
		}
		RewardData rewardData = list.get_Item(0);
		int itemId = rewardData.itemId;
		GenericItemInfo itemConfig = ItemHelper.GetItemConfig((EItemType)rewardData.itemType, itemId);
		TDHomeDormFurniture data2 = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(itemId);
		string[] shopIcon = data2.shopIcon;
		if (shopIcon != null && shopIcon.Length != 0)
		{
			m_imgIcon.Value = $"UI/Atlas/HomeFurnitureM/tex_icon_HomeFurnitureM_{shopIcon[0]}";
		}
		else
		{
			m_imgIcon.Value = "";
		}
		m_txtName.Value = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId).name.ToString();
		m_txtDesc.Value = data.desc.ToString();
		m_goRecommend.Value = !string.IsNullOrEmpty(data.recommend);
		m_txtFavorValue.Value = data2.value.ToString();
		SetStars(itemConfig.quality + 1);
		SetInteractUI(data2.type);
		int rarity = data.rarity;
		if (qualityIconTable.TryGetValue(rarity, out var value))
		{
			m_imgQuality.Value = value;
		}
		m_goSoldout.Value = cellFurnitureShopItemParams.isSoldOutMask;
		if (!cellFurnitureShopItemParams.isSoldOutMask)
		{
			m_board.ResetColors();
		}
		else
		{
			m_board.SetGray(0.33f);
		}
		List<List<int>> costId = data.costId;
		if (costId != null && costId.Count > 0 && costId.get_Item(0).Count == 3 && costId.get_Item(0).get_Item(2) > 0)
		{
			string[] icon = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(costId.get_Item(0).get_Item(1)).icon;
			if (icon != null && icon.Length != 0)
			{
				m_imgCurrency.Value = icon[0];
			}
			m_txtCost.Value = costId.get_Item(0).get_Item(2).ToString();
			m_goCurrencyImg.Value = true;
		}
		else
		{
			m_txtCost.Value = TDWordsTable.GetValue("npc_shop_free");
			m_goCurrencyImg.Value = false;
		}
		if (data.duration <= 0)
		{
			m_txtLimitTime.Value = "";
		}
		else
		{
			string value2 = TimeUtility.LeftCountdownShow(TimeUtility.DateTimeToTimestamp(TimeUtility.TimeStringToDateTime(data.endTime)));
			m_txtLimitTime.Value = value2;
		}
		int specialPrice = data.specialPrice;
		m_goDelCost.Value = specialPrice > 0;
		string format = data.limitTxt.ToString();
		string text = StoreManager.GetStore<ShopStore>().CheckFirstMonthSpLimit(cellFurnitureShopItemParams.shopId, data.goodsId, useSecondText: true);
		if (text != string.Empty)
		{
			format = text;
		}
		m_stockText.Value = string.Format(format, cellFurnitureShopItemParams.stockNum);
		m_txtDelCost.Value = data.specialPrice.ToString();
	}

	private void SetInteractUI(int type)
	{
		m_moduleTag.SetInteractType(type);
	}

	private void CloseRefreshGoodsTimer()
	{
		if (m_timer != null && m_goodsRefreshTimer > 0)
		{
			m_timer.RemoveTimer(m_goodsRefreshTimer);
			m_goodsRefreshTimer = -1;
		}
	}

	private void SetStars(int num)
	{
		m_listStar.Count = num;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer?.ClearTimer();
	}

	public int GetSlotId()
	{
		if (options is CellFurnitureShopItemParams cellFurnitureShopItemParams)
		{
			return cellFurnitureShopItemParams.slotId;
		}
		return -1;
	}
}
