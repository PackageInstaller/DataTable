using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageFurnitureGiftPackDetail")]
public class PageFurnitureGiftPackDetail : Page, ICheckable
{
	private const string IMG_GIFT_PACK_ICON = "imgGiftPackIcon";

	private const string TXT_GIFT_PACK_NAME = "txtGiftPackName";

	private const string TXT_GIFT_PACK_DESC = "txtGiftPackDesc";

	private const string TXT_TIME = "txtTime";

	private const string REWARD_ITEM_LIST = "rewardItemList";

	private const string EXT_ITEM_LIST = "extItemList";

	private const string TXT_DEL_COST = "txtDelCost";

	private const string ACTIVE_UN_BUY_BTN = "activeUnBuyBtn";

	private const string ACTIVE_SOLD_OUT = "activeSoldOut";

	private const string BTN_CLOSE = "btnClose";

	private const string TXT_ITEM_NAME = "txtItemName";

	private const string TXT_ITEM_DESC = "txtItemDesc";

	private const string ACTIVE_DEL_COST = "activeDelCost";

	private const string TXT_COST = "txtCost";

	private const string CLICK_BTN_BUY = "clickBtnBuy";

	private const string ACTIVE_LIMIT_TIME = "activeLimitTime";

	private const string TAB_ITEM_LIST = "tabItemList";

	private LRawImageBinderWrap<string> m_imgGiftPackIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtGiftPackName;

	private LTextMeshProUGUIBinderWrap<string> m_txtGiftPackDesc;

	private LTextMeshProUGUIBinderWrap<string> m_txtTime;

	private LListBinderModuleWrap<CellIconBag> m_rewardItemList;

	private LListBinderModuleWrap<CellIconBag> m_extItemList;

	private LTextMeshProUGUIBinderWrap<string> m_txtDelCost;

	private GameObjectBinderWrapBool m_activeUnBuyBtn;

	private GameObjectBinderWrapBool m_activeSoldOut;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LTextMeshProUGUIBinderWrap<string> m_txtItemName;

	private LTextMeshProUGUIBinderWrap<string> m_txtItemDesc;

	private GameObjectBinderWrapBool m_activeDelCost;

	private LTextMeshProUGUIBinderWrap<string> m_txtCost;

	private LButtonBinderWrap<UnityAction> m_clickBtnBuy;

	private GameObjectBinderWrapBool m_activeLimitTime;

	private LListBinderModuleWrap<CellFurnitureTabItem> m_tabItemList;

	private const string ITEM_TAG = "itemTag";

	private const string GIFT_PACK_ITEM_TAG = "giftPackItemTag";

	private const string ANIM = "anim";

	public const string MODULE_COMMON_TOP = "moduleCommonTop";

	private RectTransform m_itemTag;

	private RectTransform m_giftPackItemTag;

	private Animation m_anim;

	private List<CellIconBag.CellIconBagParams> m_itemDatas;

	private List<CellIconBag.CellIconBagParams> m_extItemDatas;

	private CellFurnitureItemTag m_moduleGiftPackTag;

	private CellFurnitureItemTag m_moduleItemTag;

	private CellFurnitureShopItemParams m_data;

	private int m_selectItemId;

	private List<int> tabItemIds;

	private ModuleCommonTop moduleCommonTop;

	public override void BindComponent()
	{
		base.BindComponent();
		m_itemTag = bind.GetComponent<RectTransform>("itemTag");
		m_giftPackItemTag = bind.GetComponent<RectTransform>("giftPackItemTag");
		m_anim = bind.GetComponent<Animation>("anim");
		m_imgGiftPackIcon = new LRawImageBinderWrap<string>("imgGiftPackIcon", bind);
		m_txtGiftPackName = new LTextMeshProUGUIBinderWrap<string>("txtGiftPackName", bind);
		m_txtGiftPackDesc = new LTextMeshProUGUIBinderWrap<string>("txtGiftPackDesc", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txtTime", bind);
		m_rewardItemList = new LListBinderModuleWrap<CellIconBag>("rewardItemList", bind, this);
		m_extItemList = new LListBinderModuleWrap<CellIconBag>("extItemList", bind, this);
		m_txtDelCost = new LTextMeshProUGUIBinderWrap<string>("txtDelCost", bind);
		m_activeUnBuyBtn = new GameObjectBinderWrapBool("activeUnBuyBtn", bind);
		m_activeSoldOut = new GameObjectBinderWrapBool("activeSoldOut", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btnClose", bind);
		m_txtItemName = new LTextMeshProUGUIBinderWrap<string>("txtItemName", bind);
		m_txtItemDesc = new LTextMeshProUGUIBinderWrap<string>("txtItemDesc", bind);
		m_activeDelCost = new GameObjectBinderWrapBool("activeDelCost", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txtCost", bind);
		m_clickBtnBuy = new LButtonBinderWrap<UnityAction>("clickBtnBuy", bind);
		m_activeLimitTime = new GameObjectBinderWrapBool("activeLimitTime", bind);
		m_tabItemList = new LListBinderModuleWrap<CellFurnitureTabItem>("tabItemList", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardItemList.Dispose();
		m_extItemList.Dispose();
		m_tabItemList.Dispose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_itemDatas = new List<CellIconBag.CellIconBagParams>();
		m_extItemDatas = new List<CellIconBag.CellIconBagParams>();
		m_moduleGiftPackTag = AddModule<CellFurnitureItemTag, GameObject>(this, m_giftPackItemTag.gameObject);
		m_moduleItemTag = AddModule<CellFurnitureItemTag, GameObject>(this, m_itemTag.gameObject);
		m_btnClose.Add = OnBtnClickClose;
		m_clickBtnBuy.Add = onBtnClickBuy;
		m_data = options as CellFurnitureShopItemParams;
		tabItemIds = new List<int>();
		InitData();
	}

	public override void Created()
	{
		m_rewardItemList.SetOnAddAction(OnCellTransformAddRewardItem);
		m_extItemList.SetOnAddAction(OnCellTransformAddExtItem);
		m_tabItemList.SetOnAddAction(OnCellTransformAddTabItem);
		moduleCommonTop = AddModule<ModuleCommonTop, GameObject>(this, bind.GetComponent<RectTransform>("moduleCommonTop").gameObject);
		moduleCommonTop.onClickClose = OnClickTopClose;
	}

	private void OnClickTopClose()
	{
		UIManager.Close(name);
	}

	public override void OnShow()
	{
		base.OnShow();
		moduleCommonTop.SetClosePageName(name);
		moduleCommonTop.ShowAnimation();
	}

	private void OnCellTransformAddRewardItem(GameObject go, int index, bool isNew, CellIconBag item)
	{
		if (index >= 0 && index <= m_itemDatas.Count)
		{
			CellIconBag.CellIconBagParams cellIconBagParams = m_itemDatas.get_Item(index);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNum", cellIconBagParams.itemNum);
			item.scriptObject.DoAction("setDataContent", cellIconBagParams.itemType, 0, cellIconBagParams.itemId, luaTable);
		}
	}

	private void OnCellTransformAddExtItem(GameObject go, int index, bool isNew, CellIconBag item)
	{
		if (index >= 0 && index <= m_extItemDatas.Count)
		{
			CellIconBag.CellIconBagParams cellIconBagParams = m_extItemDatas.get_Item(index);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNum", cellIconBagParams.itemNum);
			item.scriptObject.DoAction("setDataContent", cellIconBagParams.itemType, 0, cellIconBagParams.itemId, luaTable);
		}
	}

	private void OnCellTransformAddTabItem(GameObject go, int index, bool isNew, CellFurnitureTabItem item)
	{
		if (index >= 0 && index <= tabItemIds.Count)
		{
			int num = tabItemIds.get_Item(index);
			item.SetContentData(index, num);
			item.SetSelected(num == m_selectItemId);
			item.onTabCallback = OnTabSelectItemCallback;
		}
	}

	private void OnTabSelectItemCallback(int itemId)
	{
		SetSelectTabItem(itemId);
	}

	private void SetSelectTabItem(int itemId)
	{
		m_selectItemId = itemId;
		RefreshTabItemListSelected();
		RefreshTabItemInfoUI();
	}

	private void RefreshTabItemListSelected()
	{
		foreach (CellFurnitureTabItem item in m_tabItemList.ModuleTable)
		{
			item.SetSelected(item.GetItemId() == m_selectItemId);
		}
	}

	private void OnBtnClickClose()
	{
		UIManager.Close(name);
	}

	private void onBtnClickBuy()
	{
	}

	public override void OnOpen()
	{
		Refresh();
	}

	private void Refresh()
	{
		RefreshGiftPackInfoUI();
		RefreshShowRewardList();
		RefreshTabItemInfoUI();
		RefreshTabItemList();
	}

	private void InitData()
	{
		if (m_data == null)
		{
			return;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(m_data.goodsId, showErrorTips: false).item);
		if (list.Count <= 0)
		{
			return;
		}
		TDShopFurnitureBox data = TDBaseTable<TDShopFurnitureBoxTable, TDShopFurnitureBox, int>.GetData(m_selectItemId = list.get_Item(0).itemId);
		if (!(data != null))
		{
			return;
		}
		foreach (RewardData item in DataUtil.ParseRewardConfig(data.rewardShow))
		{
			tabItemIds.Add(item.itemId);
			CellIconBag.CellIconBagParams cellIconBagParams = new CellIconBag.CellIconBagParams();
			cellIconBagParams.itemId = item.itemId;
			cellIconBagParams.itemType = item.itemType;
			cellIconBagParams.itemNum = item.itemNum;
			m_itemDatas.Add(cellIconBagParams);
		}
		foreach (RewardData item2 in DataUtil.ParseRewardConfig(data.giftShow))
		{
			CellIconBag.CellIconBagParams cellIconBagParams2 = new CellIconBag.CellIconBagParams();
			cellIconBagParams2.itemId = item2.itemId;
			cellIconBagParams2.itemType = item2.itemType;
			cellIconBagParams2.itemNum = item2.itemNum;
			m_extItemDatas.Add(cellIconBagParams2);
		}
	}

	private void RefreshTabItemList()
	{
		m_tabItemList.Count = tabItemIds.Count;
	}

	private void RefreshGiftPackInfoUI()
	{
		if (m_data != null)
		{
			TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(m_data.goodsId, showErrorTips: false);
			string empty = string.Empty;
			int specialPrice = data.specialPrice;
			string.IsNullOrEmpty(data.recommend);
			bool value = data.duration > 0;
			string value2 = TimeUtility.LeftCountdownShow(TimeUtility.DateTimeToTimestamp(TimeUtility.TimeStringToDateTime(data.endTime)));
			m_txtGiftPackName.Value = data.goodsName.ToString();
			m_txtGiftPackDesc.Value = data.desc.ToString();
			m_moduleGiftPackTag.SetInteractType(1);
			m_activeSoldOut.Value = m_data.isSoldOutMask;
			m_activeUnBuyBtn.Value = !m_data.isSoldOutMask;
			m_activeLimitTime.Value = value;
			m_txtTime.Value = value2;
			m_activeDelCost.Value = specialPrice > 0;
			m_txtDelCost.Value = specialPrice.ToString();
			m_txtCost.Value = empty;
		}
	}

	private void RefreshShowRewardList()
	{
		m_rewardItemList.Count = m_itemDatas.Count;
		m_extItemList.Count = m_extItemDatas.Count;
	}

	private void RefreshTabItemInfoUI()
	{
		TDHomeDormFurniture data = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(m_selectItemId);
		string[] shopPic = data.shopPic;
		m_txtItemName.Value = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_selectItemId).name.ToString();
		m_moduleItemTag.SetInteractType(data.type);
		m_txtItemDesc.Value = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_selectItemId).desc.ToString();
		if (shopPic != null && shopPic.Length != 0)
		{
			m_imgGiftPackIcon.Value = shopPic[0];
		}
		else
		{
			m_imgGiftPackIcon.Value = "";
		}
	}

	public bool Check(UIOptions options)
	{
		if (options is CellFurnitureShopItemParams cellFurnitureShopItemParams)
		{
			if (TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(cellFurnitureShopItemParams.goodsId, showErrorTips: false) == null)
			{
				return false;
			}
			m_data = cellFurnitureShopItemParams;
		}
		return true;
	}

	public override void OnClose()
	{
		base.OnClose();
	}
}
