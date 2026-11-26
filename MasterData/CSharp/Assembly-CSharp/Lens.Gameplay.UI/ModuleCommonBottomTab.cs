using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleCommonBottomTab : UIModule
{
	protected const string LIST_TABS = "list_tabs";

	protected LTableViewBinderWrapTable m_listTabs;

	private UnityAction<GameObject, int, bool, CellCommonBottomTab> m_list_tabs_CellCommonBottomTab_action;

	private TableComponent<CellCommonBottomTab> m_list_tabsCellCommonBottomTabTable;

	private CommonBottomTabParam m_param;

	private int m_selectedIndex = -1;

	private const string KEY_TABS = "tabs";

	private const string KEY_DEFAULT_TAB_ID = "defaultTabId";

	private const string KEY_DEFAULT_SELECT_INDEX = "defaultSelectIndex";

	private const string KEY_STYLE = "style";

	private const string KEY_ON_TAB_SELECTED = "onTabSelected";

	private const string KEY_TAB_ID = "tabId";

	private const string KEY_TITLE = "title";

	private const string KEY_ICON = "icon";

	private const string KEY_REDDOT = "reddot";

	private const string KEY_LUAREDDOT = "luaReddot";

	private const string STYLE_DARK = "dark";

	private const string STYLE_WHITE = "white";

	private LuaFunction m_luaOnTabSelected;

	public LTableViewBinderWrapTable listTabs => m_listTabs;

	private void AddlistTabsAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellCommonBottomTab")
		{
			CellCommonBottomTab arg = m_list_tabsCellCommonBottomTabTable.Spawn(go, index);
			m_list_tabs_CellCommonBottomTab_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_listTabs = new LTableViewBinderWrapTable("list_tabs", bind);
		m_list_tabsCellCommonBottomTabTable = AddComponent<TableComponent<CellCommonBottomTab>>();
		m_listTabs.SetOnAddAction(AddlistTabsAction);
	}

	public override void Created()
	{
		m_list_tabs_CellCommonBottomTab_action = OnCellAdd;
		m_listTabs.Value.CancelDragWhenScrollDisabled = true;
	}

	public void SetData(CommonBottomTabParam param)
	{
		if (param != null && param.tabs != null)
		{
			m_param = param;
			RefreshCells();
			int num = param.defaultSelectIndex;
			if (num < 0 || num >= param.tabs.Count)
			{
				num = 0;
			}
			SelectTab(num);
		}
	}

	public CellCommonBottomTab GetTabCell(int tabId)
	{
		foreach (CellCommonBottomTab value in m_list_tabsCellCommonBottomTabTable.GetCells().Values)
		{
			if (value.Data.tabId == tabId)
			{
				return value;
			}
		}
		return null;
	}

	public CellCommonBottomTab GetCellByIndex(int index)
	{
		m_list_tabsCellCommonBottomTabTable.TryGetCell(index, out var cell);
		return cell;
	}

	public int GetCellCount()
	{
		return (m_param?.tabs?.Count).GetValueOrDefault();
	}

	private void RefreshCells()
	{
		m_listTabs.Count = m_param.tabs.Count;
	}

	private void OnCellAdd(GameObject go, int index, bool isAn, CellCommonBottomTab cell)
	{
		if (m_param?.tabs != null && index >= 0 && index < m_param.tabs.Count)
		{
			cell.SetData(m_param.tabs.get_Item(index), index, m_param.style, m_selectedIndex, OnCellClick);
			cell.SetSelected(m_selectedIndex == index);
		}
	}

	private void OnCellClick(int index)
	{
		SelectTab(index);
	}

	public void SelectTab(int index, bool notify = true, bool force = false)
	{
		if (m_param == null || m_param.tabs == null || index < 0 || index >= m_param.tabs.Count || (index == m_selectedIndex && !force))
		{
			return;
		}
		CommonBottomTabItemData arg = m_param.tabs.get_Item(index);
		m_selectedIndex = index;
		foreach (CellCommonBottomTab item in m_list_tabsCellCommonBottomTabTable)
		{
			item.SetSelected(index == item.Index);
		}
		if (notify)
		{
			m_param.onTabSelected?.Invoke(index, arg);
		}
	}

	public bool SelectTabById(int tabId, bool notify = true, bool force = false)
	{
		if (m_param?.tabs == null)
		{
			return false;
		}
		for (int i = 0; i < m_param.tabs.Count; i++)
		{
			if (m_param.tabs.get_Item(i).tabId == tabId)
			{
				SelectTab(i, notify, force);
				return true;
			}
		}
		return false;
	}

	public override void OnClose()
	{
		if (m_param != null && m_param.objIndex != 0)
		{
			ClassManager.Free(m_param);
		}
		m_param = null;
		m_selectedIndex = -1;
		ReleaseLuaCallback();
		base.OnClose();
	}

	public void SwitchToPrevTab()
	{
		TryPerformClickByIndex(m_selectedIndex - 1);
	}

	public void SwitchToNextTab()
	{
		TryPerformClickByIndex(m_selectedIndex + 1);
	}

	private void TryPerformClickByIndex(int index)
	{
		if (m_param != null && m_param.tabs != null && index >= 0 && index < m_param.tabs.Count)
		{
			GetCellByIndex(index)?.TryPerformClick();
		}
	}

	public void Lua_SetData(LuaTable table)
	{
		if (table == null)
		{
			return;
		}
		ReleaseLuaCallback();
		CommonBottomTabParam param = ClassManager.Get<CommonBottomTabParam>();
		param.OnReset();
		param.style = ReadStyle(table);
		table.Get<LuaTable>("tabs")?.ForEach((int _, LuaTable itemTable) =>
		{
			if (itemTable != null)
			{
				CommonBottomTabItemData commonBottomTabItemData = ClassManager.Get<CommonBottomTabItemData>();
				commonBottomTabItemData.tabId = ReadInt(itemTable, "tabId");
				commonBottomTabItemData.title = ReadString(itemTable, "title");
				commonBottomTabItemData.icon = ReadString(itemTable, "icon");
				commonBottomTabItemData.reddot = ReadString(itemTable, "reddot");
				commonBottomTabItemData.luaReddot = ReadString(itemTable, "luaReddot");
				param.tabs.Add(commonBottomTabItemData);
			}
		});
		param.defaultSelectIndex = ReadDefaultIndex(table, param.tabs);
		m_luaOnTabSelected = table.Get<LuaFunction>("onTabSelected");
		if (m_luaOnTabSelected != null)
		{
			param.onTabSelected = OnLuaTabSelected;
		}
		SetData(param);
	}

	public void Lua_SelectTab(int luaIndex, bool notify = true, bool force = false)
	{
		SelectTab(luaIndex - 1, notify, force);
	}

	private void OnLuaTabSelected(int index, CommonBottomTabItemData data)
	{
		if (m_luaOnTabSelected != null)
		{
			m_luaOnTabSelected.Action(index + 1, data?.tabId ?? 0);
		}
	}

	private void ReleaseLuaCallback()
	{
		if (m_luaOnTabSelected != null)
		{
			m_luaOnTabSelected.Dispose();
			m_luaOnTabSelected = null;
		}
	}

	private int ReadDefaultIndex(LuaTable table, List<CommonBottomTabItemData> tabs)
	{
		if (table.ContainsKey("defaultTabId"))
		{
			int num = ReadInt(table, "defaultTabId");
			for (int i = 0; i < tabs.Count; i++)
			{
				if (tabs.get_Item(i).tabId == num)
				{
					return i;
				}
			}
		}
		int num2 = (table.ContainsKey("defaultSelectIndex") ? (ReadInt(table, "defaultSelectIndex") - 1) : 0);
		if (num2 < 0 || num2 >= tabs.Count)
		{
			return 0;
		}
		return num2;
	}

	private CommonBottomTabParam.Style ReadStyle(LuaTable table)
	{
		if (!table.ContainsKey("style"))
		{
			return CommonBottomTabParam.Style.White;
		}
		string text = table.Get<string>("style");
		if (!string.IsNullOrEmpty(text))
		{
			if (string.Equals(text, "dark", StringComparison.OrdinalIgnoreCase))
			{
				return CommonBottomTabParam.Style.Dark;
			}
			string.Equals(text, "white", StringComparison.OrdinalIgnoreCase);
			return CommonBottomTabParam.Style.White;
		}
		return (CommonBottomTabParam.Style)ReadInt(table, "style");
	}

	private int ReadInt(LuaTable table, string key)
	{
		if (table == null || !table.ContainsKey(key))
		{
			return 0;
		}
		return Convert.ToInt32(table.Get<double>(key));
	}

	private string ReadString(LuaTable table, string key)
	{
		if (table == null || !table.ContainsKey(key))
		{
			return string.Empty;
		}
		return table.Get<string>(key);
	}
}
