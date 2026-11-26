using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Gameplay.UI.Page.Common;

[CSPage("pageCommonRewardsTip")]
public class PageCommonRewardsTip : Azur.Gameplay.UI.Page
{
	private const string TXT_TITLE_NAME = "txt_titleName";

	private const string MODULE_LIST = "module_list";

	private const string ONCLICK_BTN_CLOSE = "onclick_btn_close";

	private const string FOCUS_ITEM_INDEX = "focusItemIndex";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitleName;

	private LTableViewBinderWrapTable m_moduleList;

	private LButtonBinderWrap<UnityAction> m_onclickBtnClose;

	private LTableViewBinderWrapInt m_focusItemIndex;

	private UnityAction<GameObject, int, bool, CellCommonRewardsItem> m_module_list_CellCommonRewardsItem_action;

	private TableComponent<CellCommonRewardsItem> m_module_listCellCommonRewardsItemTable;

	private readonly List<CommonRewardsItemData> m_moduleItems = new List<CommonRewardsItemData>();

	private string m_title = string.Empty;

	private int m_focusIndex;

	private void AddmoduleListAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellRewardsItem")
		{
			CellCommonRewardsItem arg = m_module_listCellCommonRewardsItemTable.Spawn(go);
			m_module_list_CellCommonRewardsItem_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitleName = new LTextMeshProUGUIBinderWrap<string>("txt_titleName", bind);
		m_moduleList = new LTableViewBinderWrapTable("module_list", bind);
		m_onclickBtnClose = new LButtonBinderWrap<UnityAction>("onclick_btn_close", bind);
		m_focusItemIndex = new LTableViewBinderWrapInt("focusItemIndex", bind);
		m_module_listCellCommonRewardsItemTable = AddComponent<TableComponent<CellCommonRewardsItem>>();
		m_moduleList.SetOnAddAction(AddmoduleListAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleList.Dispose();
	}

	public override void Created()
	{
		m_onclickBtnClose.Add = OnClickClose;
		m_moduleList.SetOnAddAction(OnAddRewardModule);
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		ApplyOptions(options);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AudioManager.Play("Play_SFX_System_UI_General_Frame_Award_Open");
		RefreshPage();
	}

	public override void OnClose()
	{
		m_moduleItems.Clear();
		base.OnClose();
	}

	private void ApplyOptions(UIOptions options)
	{
		m_moduleItems.Clear();
		m_title = TDWordsTable.GetData("ui_common_rewardlist_title_starflair").words.value;
		m_focusIndex = 0;
		if (options is PageCommonRewardsTipOptions pageCommonRewardsTipOptions)
		{
			m_title = (string.IsNullOrEmpty(pageCommonRewardsTipOptions.title) ? m_title : pageCommonRewardsTipOptions.title);
			if (pageCommonRewardsTipOptions.moduleList != null)
			{
				m_moduleItems.AddRange(pageCommonRewardsTipOptions.moduleList);
			}
			m_focusIndex = NormalizeFocusIndex(pageCommonRewardsTipOptions.selectIndex, m_moduleItems.Count);
		}
		else if (options is LuaUIOptions { table: not null } luaUIOptions)
		{
			if (luaUIOptions.table.ContainsKey("title"))
			{
				m_title = luaUIOptions.Get<string>("title");
			}
			if (luaUIOptions.table.ContainsKey("module_list"))
			{
				ParseModuleList(luaUIOptions.Get<LuaTable>("module_list"), m_moduleItems);
			}
			if (luaUIOptions.table.ContainsKey("selectIndex"))
			{
				m_focusIndex = NormalizeFocusIndex(luaUIOptions.Get<int>("selectIndex"), m_moduleItems.Count);
			}
		}
	}

	private void RefreshPage()
	{
		m_txtTitleName.Value = (string.IsNullOrEmpty(m_title) ? TDWordsTable.GetData("ui_common_rewardlist_title_starflair").words.value : m_title);
		m_moduleList.Count = 0;
		if (m_moduleItems.Count <= 0)
		{
			m_focusItemIndex.Value = 0;
			return;
		}
		m_moduleList.Count = m_moduleItems.Count;
		m_focusItemIndex.Value = m_focusIndex + 1;
	}

	private void OnAddRewardModule(GameObject go, int index, bool isAn, string type)
	{
		CellCommonRewardsItem cellCommonRewardsItem = m_module_listCellCommonRewardsItemTable.Spawn(go, index);
		if (index >= 0 && index < m_moduleItems.Count)
		{
			cellCommonRewardsItem.SetDataContent(m_moduleItems.get_Item(index), index);
		}
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private static int NormalizeFocusIndex(int selectIndex, int count)
	{
		if (count <= 0)
		{
			return 0;
		}
		int num = ((selectIndex > 0) ? (selectIndex - 1) : 0);
		if (num < 0)
		{
			return 0;
		}
		if (num < count)
		{
			return num;
		}
		return 0;
	}

	private static void ParseModuleList(LuaTable moduleListTable, List<CommonRewardsItemData> result)
	{
		if (moduleListTable == null || result == null)
		{
			return;
		}
		for (int i = 1; moduleListTable.ContainsKey(i); i++)
		{
			LuaTable luaTable = moduleListTable.Get<LuaTable>(i);
			if (luaTable != null)
			{
				result.Add(ParseModuleItem(luaTable));
			}
		}
	}

	private static CommonRewardsItemData ParseModuleItem(LuaTable itemTable)
	{
		CommonRewardsItemData commonRewardsItemData = new CommonRewardsItemData();
		if (itemTable == null)
		{
			return commonRewardsItemData;
		}
		commonRewardsItemData.isStar = GetBool(itemTable, "isStar");
		commonRewardsItemData.number = GetInt(itemTable, "number");
		commonRewardsItemData.reward_icon = GetString(itemTable, "reward_icon");
		commonRewardsItemData.isSelect = GetBool(itemTable, "isSelect");
		commonRewardsItemData.txt_content = GetString(itemTable, "txt_content");
		commonRewardsItemData.reward_tips = GetString(itemTable, "reward_tips");
		commonRewardsItemData.reward_content = GetString(itemTable, "reward_content");
		if (itemTable.ContainsKey("rewardList"))
		{
			ParseRewardList(itemTable.Get<LuaTable>("rewardList"), commonRewardsItemData.rewardList);
		}
		return commonRewardsItemData;
	}

	private static void ParseRewardList(LuaTable rewardListTable, List<CellEntrustRewardData> result)
	{
		if (rewardListTable == null || result == null)
		{
			return;
		}
		for (int i = 1; rewardListTable.ContainsKey(i); i++)
		{
			LuaTable luaTable = rewardListTable.Get<LuaTable>(i);
			if (luaTable != null)
			{
				result.Add(new CellEntrustRewardData
				{
					itemType = GetInt(luaTable, "itemType"),
					itemId = GetInt(luaTable, "itemId"),
					num = GetInt(luaTable, "num"),
					itemNum = GetInt(luaTable, "itemNum"),
					received = GetBool(luaTable, "received")
				});
			}
		}
	}

	private static string GetString(LuaTable table, string key)
	{
		if (table == null || !table.ContainsKey(key))
		{
			return string.Empty;
		}
		return table.Get<string>(key) ?? string.Empty;
	}

	private static int GetInt(LuaTable table, string key)
	{
		if (table == null || !table.ContainsKey(key))
		{
			return 0;
		}
		object obj = table.Get<object>(key);
		if (obj != null)
		{
			return Convert.ToInt32(obj);
		}
		return 0;
	}

	private static bool GetBool(LuaTable table, string key)
	{
		if (table == null || !table.ContainsKey(key))
		{
			return false;
		}
		object obj = table.Get<object>(key);
		if (obj != null)
		{
			return Convert.ToBoolean(obj);
		}
		return false;
	}
}
