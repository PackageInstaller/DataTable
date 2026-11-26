using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Azur.Gameplay.SortFilter;

[CSPage("pageMultiplySortFilterCSharp")]
public class PageMultiplySortFilterCSharp : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	protected const string GO_SORT_NUM_INFO = "go_sortNumInfo";

	protected const string TXT_SORT_NUM_PREFIX = "txt_sortNumPrefix";

	protected const string TXT_SORT_NUM = "txt_sortNum";

	protected const string ON_VALUE_CHANGED_SCROLL_VIEW = "onValueChanged_scrollView";

	protected GameObjectBinderWrapBool m_goSortNumInfo;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSortNumPrefix;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSortNum;

	protected LScrollViewBinderWrap<UnityAction<Vector2>> m_onValueChangedScrollView;

	protected const string RECT_MODULE_COMMON_TIP_LARGE = "rect_moduleCommonTipLarge";

	protected const string LIST_OPTION_GROUP = "list_optionGroup";

	protected const string SCROLL_VIEW_GROUP = "scrollView_group";

	protected const string RECT_CONTENT = "rect_Content";

	protected RectTransform m_rectModuleCommonTipLarge;

	protected LList m_listOptionGroup;

	protected LScrollView m_scrollViewGroup;

	protected RectTransform m_rectContent;

	private PageMultiplySortFilterOptions m_Options;

	private int m_SystemFilterId;

	private int m_SortOrFilter;

	private int m_SortPicksLimit;

	private List<int> m_SortSelectList = new List<int>();

	private Dictionary<int, List<int>> m_FilterSelectDic = new Dictionary<int, List<int>>();

	private ModuleCommonTip moduleCommonTip;

	private LList listOptionGroup;

	private TableComponent<CellSortFilterGroupCSharp> m_TableGroup;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectModuleCommonTipLarge = bind.GetComponent<RectTransform>("rect_moduleCommonTipLarge");
		m_listOptionGroup = bind.GetComponent<LList>("list_optionGroup");
		m_scrollViewGroup = bind.GetComponent<LScrollView>("scrollView_group");
		m_rectContent = bind.GetComponent<RectTransform>("rect_Content");
		m_goSortNumInfo = new GameObjectBinderWrapBool("go_sortNumInfo", bind);
		m_txtSortNumPrefix = new LTextMeshProUGUIBinderWrap<string>("txt_sortNumPrefix", bind);
		m_txtSortNum = new LTextMeshProUGUIBinderWrap<string>("txt_sortNum", bind);
		m_onValueChangedScrollView = new LScrollViewBinderWrap<UnityAction<Vector2>>("onValueChanged_scrollView", bind);
	}

	public override void Created()
	{
		m_TableGroup = AddComponent<TableComponent<CellSortFilterGroupCSharp>>();
		moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, m_rectModuleCommonTipLarge.gameObject);
		listOptionGroup = m_listOptionGroup;
		LList lList = listOptionGroup;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddGroup));
		LList lList2 = listOptionGroup;
		lList2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList2.onDeleteHandler, new Action<GameObject, int, bool>(OnDeleteGroup));
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_Options = options as PageMultiplySortFilterOptions;
		if (m_Options == null)
		{
			return;
		}
		m_SystemFilterId = m_Options.SystemFilterId;
		m_SortOrFilter = m_Options.SortOrFilter;
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		if (m_SortOrFilter == 1)
		{
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("notice_pageMultiplySortFilter_02");
		}
		else
		{
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("notice_pageMultiplySortFilter_01");
		}
		pageCommonTipParams.txtCancel = TDWordsTable.GetValue("residual_code_pagemultiplysortfilter_01");
		moduleCommonTip.InitModule(pageCommonTipParams);
		SortFilterManager instance = SortFilterManager.Instance;
		if (m_SortOrFilter == 1)
		{
			m_SortPicksLimit = instance.GetSortPicksLimit(m_SystemFilterId);
			m_SortSelectList.Clear();
			if (m_Options.SortKeyList != null)
			{
				List<int> solidSortKey = instance.GetSolidSortKey(m_SystemFilterId);
				List<int> subSortKey = instance.GetSubSortKey(m_SystemFilterId);
				foreach (int sortKey in m_Options.SortKeyList)
				{
					if ((solidSortKey == null || !solidSortKey.Contains(sortKey)) && (subSortKey == null || !subSortKey.Contains(sortKey)))
					{
						m_SortSelectList.Add(sortKey);
					}
				}
			}
			m_goSortNumInfo.Value = m_SortPicksLimit > 1;
			UpdateCurSortNum();
		}
		else
		{
			m_goSortNumInfo.Value = false;
			m_FilterSelectDic.Clear();
			if (m_Options.FilterKeyDic != null)
			{
				foreach (KeyValuePair<int, List<int>> item in m_Options.FilterKeyDic)
				{
					m_FilterSelectDic.set_Item(item.Key, new List<int>(item.Value));
				}
			}
		}
		RefreshGroupList();
	}

	public override void OnClose()
	{
		LList lList = listOptionGroup;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddGroup));
		listOptionGroup.totalCount = 0;
		listOptionGroup.ReloadData();
		listOptionGroup.ClearBindings();
		base.OnClose();
	}

	private void RefreshGroupList()
	{
		SortFilterManager instance = SortFilterManager.Instance;
		int totalCount = ((m_SortOrFilter != 1) ? (instance.GetFilterConfig(m_SystemFilterId)?.Count ?? 0) : (instance.GetSortTypeGroups(m_SystemFilterId)?.Count ?? 0));
		listOptionGroup.totalCount = totalCount;
		listOptionGroup.ReloadData();
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectContent);
	}

	private void OnAddGroup(GameObject go, int index, bool isAnim)
	{
		CellSortFilterGroupCSharp cellSortFilterGroupCSharp = m_TableGroup.Spawn(go, index);
		listOptionGroup.SetTableComponent(bAdd: true, index, cellSortFilterGroupCSharp);
		SortFilterManager instance = SortFilterManager.Instance;
		if (m_SortOrFilter == 1)
		{
			List<List<int>> sortTypeGroups = instance.GetSortTypeGroups(m_SystemFilterId);
			if (sortTypeGroups != null && index < sortTypeGroups.Count)
			{
				List<int> sortKeyIds = sortTypeGroups.get_Item(index);
				cellSortFilterGroupCSharp.InitSortGroup(index, sortKeyIds, m_SortSelectList, HandleSortItemClick, m_SystemFilterId);
				cellSortFilterGroupCSharp.UpdateSortIndex(m_SortSelectList);
			}
			return;
		}
		List<List<int>> filterConfig = instance.GetFilterConfig(m_SystemFilterId);
		if (filterConfig != null && index < filterConfig.Count)
		{
			List<int> list = filterConfig.get_Item(index);
			int num = list.get_Item(0);
			int selectLimit = ((list.Count > 1) ? list.get_Item(1) : 0);
			List<int> selectList = null;
			if (m_FilterSelectDic.TryGetValue(num, out var value))
			{
				selectList = value;
			}
			cellSortFilterGroupCSharp.InitFilterGroup(num, selectLimit, selectList, OnFilterChanged);
		}
	}

	private void OnDeleteGroup(GameObject go, int index, bool isAnim)
	{
		m_TableGroup.Despawn(index);
	}

	private void HandleSortItemClick(CellSortFilterGroupCSharp group, bool isActive, int sortId)
	{
		if (isActive)
		{
			if (m_SortPicksLimit > 0 && m_SortSelectList.Count >= m_SortPicksLimit)
			{
				if (m_SortPicksLimit != 1)
				{
					string value = TDWordsTable.GetValue("ui_sort_filter_sort_limit");
					AzurWorld.FlymsgManager.ShowNormalMsg(value);
					return;
				}
				m_SortSelectList.Clear();
				m_SortSelectList.Add(sortId);
			}
			else
			{
				m_SortSelectList.Add(sortId);
			}
		}
		else
		{
			m_SortSelectList.Remove(sortId);
		}
		UpdateCurSortNum();
		RefreshAllSortGroups();
	}

	private void RefreshAllSortGroups()
	{
		foreach (KeyValuePair<GameObject, CellSortFilterGroupCSharp> cell in m_TableGroup.GetCells())
		{
			CellSortFilterGroupCSharp value = cell.Value;
			if (value.SortFilterType == 1)
			{
				value.UpdateSortIndex(m_SortSelectList);
			}
		}
	}

	private void UpdateCurSortNum()
	{
		if (m_SortPicksLimit > 1)
		{
			m_txtSortNum.Value = $"{m_SortSelectList.Count}/{m_SortPicksLimit}";
		}
	}

	private void OnFilterChanged()
	{
		m_FilterSelectDic.Clear();
		foreach (KeyValuePair<GameObject, CellSortFilterGroupCSharp> cell in m_TableGroup.GetCells())
		{
			CellSortFilterGroupCSharp value = cell.Value;
			if (value.SortFilterType == 2)
			{
				List<int> selectValueList = value.GetSelectValueList();
				if (selectValueList != null && selectValueList.Count > 0)
				{
					m_FilterSelectDic.set_Item(value.GroupId, new List<int>(selectValueList));
				}
			}
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickConfirm:
			OnConfirm();
			break;
		case EModuleCommonTipEvent.ClickCancel:
			OnReset();
			break;
		case EModuleCommonTipEvent.ClickClose:
			OnClose_Click();
			break;
		case EModuleCommonTipEvent.ClickBg:
			OnClose_Click();
			break;
		}
	}

	private void OnConfirm()
	{
		if (m_SortOrFilter == 1)
		{
			SortFilterManager instance = SortFilterManager.Instance;
			List<int> list = new List<int>();
			List<int> solidSortKey = instance.GetSolidSortKey(m_SystemFilterId);
			if (solidSortKey != null)
			{
				list.AddRange(solidSortKey);
			}
			list.AddRange(m_SortSelectList);
			List<int> subSortKey = instance.GetSubSortKey(m_SystemFilterId);
			if (subSortKey != null)
			{
				list.AddRange(subSortKey);
			}
			m_Options.SortConfirmCallback?.Invoke(list);
		}
		else
		{
			OnFilterChanged();
			Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
			if (m_FilterSelectDic.Count == 0)
			{
				dictionary.set_Item(11, new List<int>());
			}
			else
			{
				foreach (KeyValuePair<int, List<int>> item in m_FilterSelectDic)
				{
					dictionary.set_Item(item.Key, new List<int>(item.Value));
				}
			}
			m_Options.FilterConfirmCallback?.Invoke(dictionary);
		}
		UIManager.Close(name);
	}

	private void OnReset()
	{
		SortFilterManager instance = SortFilterManager.Instance;
		if (m_SortOrFilter == 1)
		{
			m_SortSelectList.Clear();
			List<int> sortPicks = instance.GetSortPicks(m_SystemFilterId);
			if (sortPicks != null)
			{
				m_SortSelectList.AddRange(sortPicks);
			}
			UpdateCurSortNum();
			RefreshAllSortGroups();
			return;
		}
		m_FilterSelectDic.Clear();
		foreach (KeyValuePair<GameObject, CellSortFilterGroupCSharp> cell in m_TableGroup.GetCells())
		{
			CellSortFilterGroupCSharp value = cell.Value;
			if (value.SortFilterType == 2)
			{
				value.SetOptionListActive(null);
			}
		}
	}

	private void OnClose_Click()
	{
		UIManager.Close(name);
	}
}
