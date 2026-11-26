using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleProductTabList : UIModule
{
	public class ProductTabColorConfig
	{
		public readonly string IconColorNormal;

		public readonly string NameColorNormal;

		public readonly string IconColorSelect;

		public readonly string NameColorSelect;

		public ProductTabColorConfig(string iconNormal, string nameNormal, string iconSelect, string nameSelect)
		{
			IconColorNormal = iconNormal;
			NameColorNormal = nameNormal;
			IconColorSelect = iconSelect;
			NameColorSelect = nameSelect;
		}
	}

	protected const string SELECT_TAB = "selectTab";

	protected const string LIST_TAB = "list_tab";

	protected const string ON_TAB_ID = "onTabId";

	protected LTabGroupBinderWrapInt m_selectTab;

	protected LListBinderModuleWrap<CellPageProductTabItem> m_listTab;

	protected LTabGroupBinderWrap<UnityAction<int>> m_onTabId;

	protected const string LIST_ROOT = "listRoot";

	protected RectTransform m_listRoot;

	private static readonly Dictionary<string, ProductTabColorConfig> TabColorConfigs = new Dictionary<string, ProductTabColorConfig>
	{
		["building"] = new ProductTabColorConfig("#806e5bcc", "#806e5bcc", "#fbffb8", "#fbffb8"),
		["product"] = new ProductTabColorConfig("#806e5bcc", "#806e5bcc", "#E0923E", "#E0923E")
	};

	private List<int> m_idList;

	private List<string> m_redKeys;

	private Action<int> m_callback;

	private ProductTabColorConfig m_colorConfig;

	private int m_lastSelectId = -1;

	private HashSet<int> m_processedIndices = new HashSet<int>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listRoot = bind.GetComponent<RectTransform>("listRoot");
		m_selectTab = new LTabGroupBinderWrapInt("selectTab", bind);
		m_listTab = new LListBinderModuleWrap<CellPageProductTabItem>("list_tab", bind, this);
		m_onTabId = new LTabGroupBinderWrap<UnityAction<int>>("onTabId", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTab.Dispose();
	}

	public override void Created()
	{
		m_listTab.SetOnAddAction(OnAddCell);
		m_selectTab.Value = -1;
		m_onTabId.Add = OnTabIdSelected;
	}

	public override void OnClose()
	{
		m_callback = null;
		m_processedIndices.Clear();
		m_lastSelectId = -1;
		base.OnClose();
	}

	private void OnTabIdSelected(int id)
	{
		if (id <= 0 || id == m_lastSelectId)
		{
			return;
		}
		m_lastSelectId = id;
		foreach (CellPageProductTabItem item in m_listTab.ModuleTable)
		{
			item.OnSelect(item.GetTabId() == m_lastSelectId, m_colorConfig.IconColorNormal, m_colorConfig.NameColorNormal, m_colorConfig.IconColorSelect, m_colorConfig.NameColorSelect);
		}
		m_callback?.Invoke(id);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_listRoot);
	}

	private void OnAddCell(GameObject go, int index, bool isAnim, CellPageProductTabItem cell)
	{
		int num = m_idList.get_Item(index);
		bool isLast = index == m_idList.Count - 1;
		string redKey = ((m_redKeys != null && m_redKeys.Count > index) ? m_redKeys.get_Item(index) : null);
		cell.InitCell(num, isLast, redKey);
		cell.OnSelect(num == m_lastSelectId, m_colorConfig.IconColorNormal, m_colorConfig.NameColorNormal, m_colorConfig.IconColorSelect, m_colorConfig.NameColorSelect);
	}

	public void SetData(List<int> idList, string tabType, int selectId, List<string> redKeys = null)
	{
		m_colorConfig = (TabColorConfigs.TryGetValue(tabType ?? "product", out var value) ? value : TabColorConfigs.get_Item("product"));
		m_idList = idList;
		m_redKeys = redKeys;
		if (idList != null && idList.Count != 0)
		{
			m_listTab.Count = idList.Count;
			SetSelect(selectId);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_listRoot);
		}
	}

	public void SetSelectTabCallBack(Action<int> cb)
	{
		m_callback = cb;
	}

	public void SetSelect(int id)
	{
		m_selectTab.Value = id;
	}

	public void SetSelectWithoutCallback(int id)
	{
		Action<int> callback = m_callback;
		m_callback = null;
		m_selectTab.Value = id;
		m_callback = callback;
	}

	public void RefreshTabItemTraceNode(List<int> traceTaskIds, Dictionary<int, List<int>> traceFormulaIdMap)
	{
		foreach (CellPageProductTabItem item in m_listTab.ModuleTable)
		{
			item?.HideTraceTaskNode();
		}
		if (traceTaskIds == null || traceFormulaIdMap == null)
		{
			return;
		}
		m_processedIndices.Clear();
		for (int i = 0; i < traceTaskIds.Count; i++)
		{
			int num = traceTaskIds.get_Item(i);
			if (traceFormulaIdMap.TryGetValue(num, out var value))
			{
				RefreshCellTraceTaskNode(num, value, m_processedIndices);
			}
		}
	}

	private void RefreshCellTraceTaskNode(int taskId, List<int> formulaIds, HashSet<int> processedIndices)
	{
		for (int i = 0; i < formulaIds.Count; i++)
		{
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(formulaIds.get_Item(i));
			if (data.id != 0)
			{
				int tabId = data.tabId;
				if (tabId > 0 && processedIndices.Add(i))
				{
					GetCellByTabId(tabId)?.RefreshTraceTaskNode(taskId);
				}
			}
		}
	}

	private CellPageProductTabItem GetCellByTabId(int tabId)
	{
		foreach (CellPageProductTabItem item in m_listTab.ModuleTable)
		{
			if (item != null && item.GetTabId() == tabId)
			{
				return item;
			}
		}
		return null;
	}
}
