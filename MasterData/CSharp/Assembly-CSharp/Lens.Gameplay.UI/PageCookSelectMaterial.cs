using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageCookSelectMaterial")]
public class PageCookSelectMaterial : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem, ICheckable
{
	private class MaterialEntry
	{
		public int itemType;

		public int itemId;

		public string numText;

		public int itemNum;

		public int selectValue;
	}

	protected const string TOGGLE_ITEM_LIST_ALIGN_LEFT = "toggle_itemListAlignLeft";

	protected const string SCROLL_ITEM = "scroll_item";

	protected const string LIST_COOK_ITEM = "list_cookItem";

	protected const string TXT_DESC = "txt_desc";

	protected const string TXT_ITEM_NAME = "txtItemName";

	protected const string MODULE_COMMON_TIP_MEDIUM = "moduleCommonTipMedium";

	protected const string ON_CLICK_CLOSE = "onClickClose";

	protected const string ON_CLICK_BG = "onClickBg";

	protected const string ON_CLICK_CANCEL = "onClickCancel";

	protected const string ON_CLICK_CONFIRM = "onClickConfirm";

	protected const string ON_CLICK_DETAIL = "onClickDetail";

	protected LToggleBinderWrapBool m_toggleItemListAlignLeft;

	protected LListBinderModuleWrap<CellIconBag> m_scrollItem;

	protected LListBinderModuleWrap<CellIconBag> m_listCookItem;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtItemName;

	protected UIBindingBinderWrap<ModuleCommonTip> m_moduleCommonTipMedium;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected LButtonBinderWrap<UnityAction> m_onClickCancel;

	protected LButtonBinderWrap<UnityAction> m_onClickConfirm;

	protected LButtonBinderWrap<UnityAction> m_onClickDetail;

	protected const string RECT_SHOW_AREA = "rectShowArea";

	protected const string TXT_DESC_COMPONENT = "txtDescComponent";

	protected const string SCROLL_AREA = "scrollArea";

	protected RectTransform m_rectShowArea;

	protected LTextMeshProUGUI m_txtDescComponent;

	protected ScrollRect m_scrollArea;

	private const int RES_TYPE_COMMON_ITEM = 3;

	private const int RES_TYPE_CURRENCY = 10;

	private bool m_isProductMode;

	private List<MaterialEntry> m_entries;

	private int m_selectedItemType;

	private int m_selectedId;

	private int m_selectedValue;

	private Action<int> m_callback;

	private LuaTable m_parentTab;

	private bool m_hasRegisterForUIOpen;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectShowArea = bind.GetComponent<RectTransform>("rectShowArea");
		m_txtDescComponent = bind.GetComponent<LTextMeshProUGUI>("txtDescComponent");
		m_scrollArea = bind.GetComponent<ScrollRect>("scrollArea");
		m_toggleItemListAlignLeft = new LToggleBinderWrapBool("toggle_itemListAlignLeft", bind);
		m_scrollItem = new LListBinderModuleWrap<CellIconBag>("scroll_item", bind, this);
		m_listCookItem = new LListBinderModuleWrap<CellIconBag>("list_cookItem", bind, this);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_txtItemName = new LTextMeshProUGUIBinderWrap<string>("txtItemName", bind);
		m_moduleCommonTipMedium = new UIBindingBinderWrap<ModuleCommonTip>("moduleCommonTipMedium", bind, this);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClickBg", bind);
		m_onClickCancel = new LButtonBinderWrap<UnityAction>("onClickCancel", bind);
		m_onClickConfirm = new LButtonBinderWrap<UnityAction>("onClickConfirm", bind);
		m_onClickDetail = new LButtonBinderWrap<UnityAction>("onClickDetail", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_scrollItem.Dispose();
		m_listCookItem.Dispose();
		m_moduleCommonTipMedium.Dispose();
	}

	public bool Check(UIOptions options)
	{
		if (UIManager.IsPageShowed(name))
		{
			UIManager.Close(name);
		}
		return true;
	}

	public override void Created()
	{
		m_scrollItem.SetOnAddAction(OnScrollItemAdd);
		m_listCookItem.SetOnAddAction(OnListCookItemAdd);
		m_onClickDetail.Add = OnClickDetail;
	}

	public override void OnPreOpen()
	{
		PageCookSelectMaterialOptions pageCookSelectMaterialOptions = ParseOptions();
		if (pageCookSelectMaterialOptions != null)
		{
			m_parentTab = pageCookSelectMaterialOptions.parentTab;
			m_callback = pageCookSelectMaterialOptions.callback;
			m_entries = ((pageCookSelectMaterialOptions.groupData != null && pageCookSelectMaterialOptions.groupData.Count > 0) ? BuildProductEntries(pageCookSelectMaterialOptions.groupData, pageCookSelectMaterialOptions.selectNum) : BuildCookEntries(pageCookSelectMaterialOptions.groupId));
			m_isProductMode = pageCookSelectMaterialOptions.groupData != null && pageCookSelectMaterialOptions.groupData.Count > 0;
			RefreshList();
			int num = pageCookSelectMaterialOptions.select - 1;
			if (num >= 0 && num < m_entries.Count)
			{
				MaterialEntry materialEntry = m_entries.get_Item(num);
				OnClickEntry(materialEntry.itemType, materialEntry.itemId, materialEntry.selectValue);
			}
			InitCommonTipModule();
			if (UIManager.IsPageShowed("pageProduct"))
			{
				m_hasRegisterForUIOpen = true;
				UIManager.RegisterEvent(EUIStatus.Opened, OnUIPageOpened);
				UIManager.RegisterEvent(EUIStatus.Closed, OnUIPageClosed);
			}
		}
	}

	private PageCookSelectMaterialOptions ParseOptions()
	{
		if (options is PageCookSelectMaterialOptions result)
		{
			return result;
		}
		UIOptions uIOptions = options;
		LuaUIOptions op = uIOptions as LuaUIOptions;
		if (op != null)
		{
			PageCookSelectMaterialOptions pageCookSelectMaterialOptions = ClassManager.Get<PageCookSelectMaterialOptions>();
			pageCookSelectMaterialOptions.groupId = op.Get<int>("groupId");
			pageCookSelectMaterialOptions.parentTab = op.Get<LuaTable>("parentTab");
			pageCookSelectMaterialOptions.select = op.Get<int>("select");
			pageCookSelectMaterialOptions.selectNum = ((!op.table.ContainsKey("selectNum")) ? 1 : op.Get<int>("selectNum"));
			pageCookSelectMaterialOptions.groupData = ParseGroupData(op);
			pageCookSelectMaterialOptions.callback = (int idx) =>
			{
				op.table.DoAction("callback", idx, LuaCallMode.Direct);
			};
			return pageCookSelectMaterialOptions;
		}
		return null;
	}

	private List<MaterialGroupItem> ParseGroupData(LuaUIOptions op)
	{
		LuaTable luaTable = op.Get<LuaTable>("groupData");
		if (luaTable == null)
		{
			return null;
		}
		List<MaterialGroupItem> list = new List<MaterialGroupItem>();
		int num = 1;
		while (true)
		{
			LuaTable luaTable2 = luaTable.Get<int, LuaTable>(num);
			if (luaTable2 == null)
			{
				break;
			}
			list.Add(new MaterialGroupItem
			{
				itemType = luaTable2.Get<string, int>("itemType"),
				itemId = luaTable2.Get<string, int>("itemId"),
				itemNum = luaTable2.Get<string, int>("itemNum")
			});
			luaTable2.Dispose();
			num++;
		}
		luaTable.Dispose();
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	private List<MaterialEntry> BuildProductEntries(List<MaterialGroupItem> groupData, int selectNum)
	{
		List<MaterialEntry> list = new List<MaterialEntry>(groupData.Count);
		for (int i = 0; i < groupData.Count; i++)
		{
			MaterialGroupItem materialGroupItem = groupData.get_Item(i);
			int ownedNum = GetOwnedNum(materialGroupItem.itemType, materialGroupItem.itemId);
			int num = materialGroupItem.itemNum * selectNum;
			string numText = ((ownedNum < num) ? $"<color=#ef5743>{ownedNum}</color>/{num}" : $"{ownedNum}/{num}");
			list.Add(new MaterialEntry
			{
				itemType = materialGroupItem.itemType,
				itemId = materialGroupItem.itemId,
				numText = numText,
				selectValue = i + 1
			});
		}
		return list;
	}

	private List<MaterialEntry> BuildCookEntries(int groupId)
	{
		List<MaterialEntry> list = new List<MaterialEntry>();
		Dictionary<int, int> groupItemIds = TDFoodMaterialGroupTable.GetGroupItemIds(groupId);
		if (groupItemIds != null)
		{
			foreach (KeyValuePair<int, int> item in groupItemIds)
			{
				int value = item.Value;
				list.Add(new MaterialEntry
				{
					itemType = 3,
					itemId = value,
					numText = null,
					itemNum = AzurWorld.BagMgr.getItemNumByItemId(value),
					selectValue = item.Key
				});
			}
		}
		return list;
	}

	private int GetOwnedNum(int itemType, int itemId)
	{
		if (itemType == 10)
		{
			return LuaShitManager.L_PlayerStore.DoFunc<int, int>("getCurrencyNum", itemId);
		}
		return AzurWorld.BagMgr.getItemNumByItemId(itemId);
	}

	private void RefreshList()
	{
		m_listCookItem.Count = 0;
		m_scrollItem.Count = 0;
		if (m_entries.Count > 5)
		{
			m_scrollItem.Count = m_entries.Count;
			m_toggleItemListAlignLeft.Value = true;
		}
		else
		{
			m_listCookItem.Count = m_entries.Count;
			m_toggleItemListAlignLeft.Value = false;
		}
	}

	public override void OnClose()
	{
		if (m_hasRegisterForUIOpen)
		{
			UIManager.UnregisterEvent(EUIStatus.Closed, OnUIPageClosed);
			UIManager.UnregisterEvent(EUIStatus.Opened, OnUIPageOpened);
		}
		m_hasRegisterForUIOpen = false;
		m_callback = null;
		m_parentTab = null;
		m_entries = null;
		m_selectedItemType = 0;
		m_selectedId = 0;
		m_selectedValue = 0;
	}

	private void OnScrollItemAdd(GameObject go, int index, bool c, CellIconBag cell)
	{
		SetupCell(index, cell);
	}

	private void OnListCookItemAdd(GameObject go, int index, bool c, CellIconBag cell)
	{
		SetupCell(index, cell);
	}

	private void SetupCell(int index, CellIconBag cell)
	{
		if (m_entries == null || index < 0 || index >= m_entries.Count)
		{
			return;
		}
		MaterialEntry e = m_entries.get_Item(index);
		if (e.numText != null)
		{
			cell.SetGeneralContentWithCustomNumText(e.itemType, e.itemId, e.numText, () =>
			{
				OnClickEntry(e.itemType, e.itemId, e.selectValue);
			});
		}
		else
		{
			cell.SetGeneralContent(e.itemType, e.itemId, e.itemNum, () =>
			{
				OnClickEntry(e.itemType, e.itemId, e.selectValue);
			});
		}
		cell.SetSelect(e.itemId == m_selectedId);
	}

	private void OnClickEntry(int itemType, int itemId, int selectValue)
	{
		m_selectedItemType = itemType;
		m_selectedId = itemId;
		m_selectedValue = selectValue;
		RefreshAllCellSelection();
		if (itemType == 10)
		{
			TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(itemId);
			m_txtDesc.Value = data.specialDesc.value;
			m_txtItemName.Value = data.name.value;
		}
		else
		{
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
			m_txtDesc.Value = data2.specialDesc.value;
			m_txtItemName.Value = data2.name.value;
		}
	}

	private void RefreshAllCellSelection()
	{
		m_listCookItem.Count = m_entries.Count;
		m_scrollItem.Count = m_entries.Count;
	}

	private void OnUIPageClosed(EUIStatus id, VarList args)
	{
		if (args.GetString(0) == "pageProduct")
		{
			UIManager.Close(name);
		}
	}

	private void OnUIPageOpened(EUIStatus id, VarList args)
	{
		if (args.GetString(0) == "pageProduct")
		{
			UIManager.Close(name);
		}
	}

	private void OnClickConfirm()
	{
		if (m_selectedValue != 0 && m_callback != null)
		{
			m_callback(m_selectedValue);
			UIManager.Close(name);
		}
	}

	private void OnClickDetail()
	{
		if (m_selectedId > 0)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_selectedItemType, m_selectedId, 0uL, m_parentTab, t5: false);
		}
	}

	private void InitCommonTipModule()
	{
		m_moduleCommonTipMedium.Value.InitModule(new CommonTipParams
		{
			txtTitle = TDWordsTable.GetValue("home_product_material_select"),
			txtConfirm = TDWordsTable.GetValue("residual_code_pagehomeproductselectmaterial_01"),
			hideCancel = true
		});
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eve, BaseModuleEventArgs args)
	{
		switch (eve)
		{
		case EModuleCommonTipEvent.ClickCancel:
		case EModuleCommonTipEvent.ClickClose:
		case EModuleCommonTipEvent.ClickBg:
			UIManager.Close(name);
			break;
		case EModuleCommonTipEvent.ClickConfirm:
			OnClickConfirm();
			break;
		}
	}
}
