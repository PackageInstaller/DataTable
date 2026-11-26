using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleHomeScienceTabList : UIModule
{
	private const string SELECT_TAB = "selectTab";

	private const string LIST_TAB = "list_tab";

	private LTabGroupBinderWrapInt m_selectTab;

	private LListBinderModuleWrap<CellHomeScienceTabListItem> m_listTab;

	private const string ROOT = "root";

	private RectTransform m_root;

	private readonly List<CellHomeScienceTabListItem.CellHomeScienceTabListItemData> m_dataList = new List<CellHomeScienceTabListItem.CellHomeScienceTabListItemData>();

	private Action<int> m_callback;

	private LTabGroup m_tabGroup;

	private UnityAction<int> m_onTabId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_root = bind.GetComponent<RectTransform>("root");
		m_selectTab = new LTabGroupBinderWrapInt("selectTab", bind);
		m_listTab = new LListBinderModuleWrap<CellHomeScienceTabListItem>("list_tab", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTab.Dispose();
	}

	public override void Created()
	{
		m_listTab.SetOnAddAction(OnAddTab);
		m_tabGroup = bind.Get<LTabGroup>("selectTab");
		if (m_tabGroup != null)
		{
			m_onTabId = OnSelectTabId;
			m_tabGroup.onSelectTabId.AddListener(m_onTabId);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (m_tabGroup != null && m_onTabId != null)
		{
			m_tabGroup.onSelectTabId.RemoveListener(m_onTabId);
		}
	}

	public void SetData(List<int> idList, Action<int> callback, int selectId = 0, List<string> redKeys = null)
	{
		m_listTab.Count = 0;
		m_dataList.Clear();
		m_callback = null;
		if (idList != null && idList.Count != 0 && bind != null)
		{
			for (int i = 0; i < idList.Count; i++)
			{
				m_dataList.Add(new CellHomeScienceTabListItem.CellHomeScienceTabListItemData
				{
					id = idList.get_Item(i),
					isLast = (i == idList.Count - 1),
					redKey = ((redKeys != null && redKeys.Count > i) ? redKeys.get_Item(i) : null)
				});
			}
			m_listTab.Count = m_dataList.Count;
			m_callback = callback;
			int value = ((selectId > 0) ? (selectId - 1) : 0);
			value = Mathf.Clamp(value, 0, idList.Count - 1);
			m_selectTab.Value = idList.get_Item(value);
			if (m_root != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_root);
			}
		}
	}

	public void SetSelectTabId(int id)
	{
		m_selectTab.Value = id;
	}

	private void OnAddTab(GameObject go, int index, bool isAnim, CellHomeScienceTabListItem cell)
	{
		if (index >= 0 && index < m_dataList.Count)
		{
			cell.Refresh(m_dataList.get_Item(index));
		}
	}

	private void OnSelectTabId(int id)
	{
		m_callback?.Invoke(id);
	}
}
