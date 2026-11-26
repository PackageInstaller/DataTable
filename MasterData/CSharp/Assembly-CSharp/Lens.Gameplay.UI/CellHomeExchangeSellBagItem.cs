using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellHomeExchangeSellBagItem : UIModule
{
	protected const string TXT_ITEM_NAME = "txtItemName";

	protected const string PRICE = "price";

	protected const string SELECTED_ACTIVE = "selectedActive";

	protected const string CLICK = "click";

	protected const string TXT_ITEM_COUNT = "txtItemCount";

	protected const string IMG_QUALITY = "imgQuality";

	protected const string IMG_ICON = "imgIcon";

	protected const string ON_CLICK_ICON = "onClickIcon";

	protected const string COLOR_QUALITY_LINE = "color_qualityLine";

	protected const string ACTIVE_UP = "activeUp";

	protected const string ACTIVE_DOWN = "activeDown";

	protected const string ACTIVE_PRICE_CHANGE = "activePriceChange";

	protected const string TXT_PERCENT_VALUE = "txt_percentValue";

	protected const string IMG_UP_ARROW = "img_UpArrow";

	protected const string IMG_DOWN_ARROW = "img_DownArrow";

	protected LTextMeshProUGUIBinderWrap<string> m_txtItemName;

	protected UIBindingBinderWrap<PriceShowCommonUI> m_price;

	protected GameObjectBinderWrapBool m_selectedActive;

	protected LButtonBinderWrap<UnityAction> m_click;

	protected LTextMeshProUGUIBinderWrap<string> m_txtItemCount;

	protected LImageBinderWrap<string> m_imgQuality;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LButtonBinderWrap<UnityAction> m_onClickIcon;

	protected LImageBinderWrapColor m_colorQualityLine;

	protected GameObjectBinderWrapBool m_activeUp;

	protected GameObjectBinderWrapBool m_activeDown;

	protected GameObjectBinderWrapBool m_activePriceChange;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPercentValue;

	protected GameObjectBinderWrapBool m_imgUpArrow;

	protected GameObjectBinderWrapBool m_imgDownArrow;

	protected const string LIST_STAR = "listStar";

	protected LList m_listStar;

	private static readonly Dictionary<int, string> DescImgColorMap = new Dictionary<int, string>
	{
		{ 0, "#b8b5acb2" },
		{ 1, "#5bc493b2" },
		{ 2, "#78a8d3b2" },
		{ 3, "#8886c3b2" },
		{ 4, "#e9b549b2" }
	};

	private HomeExchangeBagItemData m_data;

	public int index = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listStar = bind.GetComponent<LList>("listStar");
		m_txtItemName = new LTextMeshProUGUIBinderWrap<string>("txtItemName", bind);
		m_price = new UIBindingBinderWrap<PriceShowCommonUI>("price", bind, this);
		m_selectedActive = new GameObjectBinderWrapBool("selectedActive", bind);
		m_click = new LButtonBinderWrap<UnityAction>("click", bind);
		m_txtItemCount = new LTextMeshProUGUIBinderWrap<string>("txtItemCount", bind);
		m_imgQuality = new LImageBinderWrap<string>("imgQuality", bind);
		m_imgIcon = new LImageBinderWrap<string>("imgIcon", bind);
		m_onClickIcon = new LButtonBinderWrap<UnityAction>("onClickIcon", bind);
		m_colorQualityLine = new LImageBinderWrapColor("color_qualityLine", bind);
		m_activeUp = new GameObjectBinderWrapBool("activeUp", bind);
		m_activeDown = new GameObjectBinderWrapBool("activeDown", bind);
		m_activePriceChange = new GameObjectBinderWrapBool("activePriceChange", bind);
		m_txtPercentValue = new LTextMeshProUGUIBinderWrap<string>("txt_percentValue", bind);
		m_imgUpArrow = new GameObjectBinderWrapBool("img_UpArrow", bind);
		m_imgDownArrow = new GameObjectBinderWrapBool("img_DownArrow", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_price.Dispose();
	}

	public override void Created()
	{
		m_click.Add = OnClick;
		m_onClickIcon.Add = OnClickIcon;
	}

	private void OnClick()
	{
		Emit(PageHomeExchangeSell.E_Event.SelectBagItem, index);
	}

	public void SetData(HomeExchangeBagItemData data, int idx)
	{
		m_data = data;
		index = idx;
		Refresh();
	}

	public void Refresh()
	{
		TDHomeExchangeItem config = m_data.config;
		PageHomeExchangeSell pageHomeExchangeSell = parent as PageHomeExchangeSell;
		RewardData data = new RewardData
		{
			itemId = config.itemId,
			itemType = config.type
		};
		m_txtItemName.Value = RewardUtil.GetRewardName(data);
		m_txtItemCount.Value = TDWordsTable.Get("ui_exchange_sell_item_num", m_data.num);
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(data.itemType, data.itemId);
		m_imgIcon.Value = itemConfig.icon;
		m_imgQuality.Value = $"BSCommon/tex_homecommontip_bg_quality_{itemConfig.quality}.png";
		int itemShowStarNum = AzurWorld.ItemMgr.GetItemShowStarNum(data.itemType, data.itemId);
		m_listStar.totalCount = itemShowStarNum;
		m_listStar.ReloadData();
		if (!DescImgColorMap.TryGetValue(itemConfig.quality, out var value))
		{
			value = DescImgColorMap.get_Item(0);
		}
		if (ColorUtility.TryParseHtmlString(value, out var color))
		{
			m_colorQualityLine.Value = color;
		}
		m_selectedActive.Value = pageHomeExchangeSell.selecstBagItemIdx == index;
		new CellBasicItemParams
		{
			itemType = config.type,
			itemId = config.itemId,
			itemNum = 0,
			noReddot = true,
			noTip = true,
			bIgnoreFoodBuff = true
		};
		int finalPriceChangePercent = m_data.finalPriceChangePercent;
		RewardData data2 = new RewardData
		{
			itemId = 103,
			itemType = 10,
			itemNum = Mathf.CeilToInt((float)(config.price * (100 + finalPriceChangePercent)) / 100f)
		};
		m_price.Value.Refresh(data2);
		m_activePriceChange.Value = finalPriceChangePercent != 0;
		m_activeUp.Value = finalPriceChangePercent > 0;
		m_imgUpArrow.Value = finalPriceChangePercent > 0;
		m_activeDown.Value = finalPriceChangePercent < 0;
		m_imgDownArrow.Value = finalPriceChangePercent < 0;
		m_txtPercentValue.Value = $"{Mathf.Abs(finalPriceChangePercent)}";
	}

	public void OnSelectItem(int idx)
	{
		m_selectedActive.Value = idx == index;
	}

	public void OnClickIcon()
	{
	}
}
