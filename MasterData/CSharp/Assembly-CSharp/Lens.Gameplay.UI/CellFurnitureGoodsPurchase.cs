using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellFurnitureGoodsPurchase : UIModule
{
	private const string ACTIVE_RECOMMOND_TAG = "activeRecommondTag";

	private const string IMG_GIFT_PACK_ICON = "imgGiftPackIcon";

	private const string TXT_COST = "txtCost";

	private const string TXT_DEL_COST = "txtDelCost";

	private const string TXT_LIMIT_NUM = "txtLimitNum";

	private const string LIST_ITEM = "listItem";

	private const string BTN_BUY = "btnBuy";

	private const string ACTIVE_BTN_BUY = "activeBtnBuy";

	private const string ACTIVE_BTN_HAS = "activeBtnHas";

	private const string LIST_ITEM_TAG = "listItemTag";

	private const string ACTIVE_LIMIT_TIME = "activeLimitTime";

	private const string TXT_LIMIT_TIME = "txtLimitTime";

	private const string ACTIVE_DEL_COST = "activeDelCost";

	private GameObjectBinderWrapBool m_activeRecommondTag;

	private LImageBinderWrap<string> m_imgGiftPackIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtCost;

	private LTextMeshProUGUIBinderWrap<string> m_txtDelCost;

	private LTextMeshProUGUIBinderWrap<string> m_txtLimitNum;

	private LListBinderModuleWrap<CellIconBag> m_listItem;

	private LButtonBinderWrap<UnityAction> m_btnBuy;

	private GameObjectBinderWrapBool m_activeBtnBuy;

	private GameObjectBinderWrapBool m_activeBtnHas;

	private LListBinderModuleWrap<CellFurnitureItemTag> m_listItemTag;

	private GameObjectBinderWrapBool m_activeLimitTime;

	private LTextMeshProUGUIBinderWrap<string> m_txtLimitTime;

	private GameObjectBinderWrapBool m_activeDelCost;

	private List<int> m_interactTypeList = new List<int>();

	private List<CellIconBag.CellIconBagParams> m_rewardItemList = new List<CellIconBag.CellIconBagParams>();

	private CellFurnitureShopItemParams m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeRecommondTag = new GameObjectBinderWrapBool("activeRecommondTag", bind);
		m_imgGiftPackIcon = new LImageBinderWrap<string>("imgGiftPackIcon", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txtCost", bind);
		m_txtDelCost = new LTextMeshProUGUIBinderWrap<string>("txtDelCost", bind);
		m_txtLimitNum = new LTextMeshProUGUIBinderWrap<string>("txtLimitNum", bind);
		m_listItem = new LListBinderModuleWrap<CellIconBag>("listItem", bind, this);
		m_btnBuy = new LButtonBinderWrap<UnityAction>("btnBuy", bind);
		m_activeBtnBuy = new GameObjectBinderWrapBool("activeBtnBuy", bind);
		m_activeBtnHas = new GameObjectBinderWrapBool("activeBtnHas", bind);
		m_listItemTag = new LListBinderModuleWrap<CellFurnitureItemTag>("listItemTag", bind, this);
		m_activeLimitTime = new GameObjectBinderWrapBool("activeLimitTime", bind);
		m_txtLimitTime = new LTextMeshProUGUIBinderWrap<string>("txtLimitTime", bind);
		m_activeDelCost = new GameObjectBinderWrapBool("activeDelCost", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listItem.Dispose();
		m_listItemTag.Dispose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void Created()
	{
		m_listItem.SetOnAddAction(OnCellTransformAddItem);
		m_listItemTag.SetOnAddAction(OnCellTransformAddTag);
		m_btnBuy.Add = OnClickBtnBuy;
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		m_data = options as CellFurnitureShopItemParams;
		if (bind != null)
		{
			Refresh();
		}
	}

	private void Refresh()
	{
		RefreshListUI();
		RefreshBaseUI();
	}

	private void RefreshBaseUI()
	{
		if (m_data != null)
		{
			TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(m_data.goodsId, showErrorTips: false);
			string value = ((data.icon != null && data.icon.Length != 0) ? data.icon[0] : string.Empty);
			string empty = string.Empty;
			int specialPrice = data.specialPrice;
			bool value2 = !string.IsNullOrEmpty(data.recommend);
			bool value3 = data.duration > 0;
			string value4 = TimeUtility.LeftCountdownShow(TimeUtility.DateTimeToTimestamp(TimeUtility.TimeStringToDateTime(data.endTime)));
			m_activeLimitTime.Value = value3;
			m_txtLimitTime.Value = value4;
			m_activeRecommondTag.Value = value2;
			m_activeDelCost.Value = specialPrice > 0;
			m_txtDelCost.Value = specialPrice.ToString();
			string format = data.limitTxt.ToString();
			string text = StoreManager.GetStore<ShopStore>().CheckFirstMonthSpLimit(m_data.shopId, data.goodsId, useSecondText: true);
			if (text != string.Empty)
			{
				format = text;
			}
			m_txtLimitNum.Value = string.Format(format, m_data.stockNum);
			m_txtCost.Value = empty;
			m_activeBtnBuy.Value = !m_data.isSoldOutMask;
			m_activeBtnHas.Value = m_data.isSoldOutMask;
			m_imgGiftPackIcon.Value = value;
		}
	}

	private void RefreshListUI()
	{
		if (m_data == null)
		{
			return;
		}
		m_rewardItemList.Clear();
		m_interactTypeList.Clear();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (RewardData item in DataUtil.ParseRewardConfig(TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(m_data.goodsId, showErrorTips: false).item))
		{
			CellIconBag.CellIconBagParams cellIconBagParams = new CellIconBag.CellIconBagParams();
			cellIconBagParams.itemId = item.itemId;
			cellIconBagParams.itemType = item.itemType;
			cellIconBagParams.itemNum = item.itemNum;
			m_rewardItemList.Add(cellIconBagParams);
			int type = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(item.itemId).type;
			if (!dictionary.ContainsKey(type))
			{
				m_interactTypeList.Add(type);
				dictionary.Add(type, 1);
			}
		}
		m_listItem.Count = m_rewardItemList.Count;
		m_listItemTag.Count = m_interactTypeList.Count;
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	private void OnClickBtnBuy()
	{
		if (m_data != null)
		{
			UIManager.Open<PageFurnitureGiftPackDetail>(m_data);
		}
	}

	private void OnCellTransformAddItem(GameObject go, int index, bool isNew, CellIconBag item)
	{
		if (index >= 0 && index <= m_rewardItemList.Count)
		{
			CellIconBag.CellIconBagParams cellIconBagParams = m_rewardItemList.get_Item(index);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNum", cellIconBagParams.itemNum);
			item.scriptObject.DoAction("setDataContent", cellIconBagParams.itemType, 0, cellIconBagParams.itemId, luaTable);
		}
	}

	private void OnCellTransformAddTag(GameObject go, int index, bool isNew, CellFurnitureItemTag item)
	{
		if (index >= 0 && index <= m_interactTypeList.Count)
		{
			int interactType = m_interactTypeList.get_Item(index);
			item.SetInteractType(interactType);
		}
	}
}
