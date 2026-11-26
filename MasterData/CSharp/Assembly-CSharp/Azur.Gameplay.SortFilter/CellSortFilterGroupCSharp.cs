using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.UI;

namespace Azur.Gameplay.SortFilter;

public class CellSortFilterGroupCSharp : UIModule
{
	protected const string TXT_TITLE = "txt_title";

	protected const string GO_CONTENT = "go_content";

	protected const string GO_SELECT_NUM_LIMIT = "go_selectNumLimit";

	protected const string TXT_SELECT_NUM_LIMIT = "txt_selectNumLimit";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected GameObjectBinderWrapBool m_goContent;

	protected GameObjectBinderWrapBool m_goSelectNumLimit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectNumLimit;

	protected const string LIST_OPTION = "list_option";

	protected const string RECT_CELL_SORT_FILTER_GROUP = "rect_cellSortFilterGroup";

	protected const string RECT_LIST_OPTION = "rect_list_option";

	protected LList m_listOption;

	protected RectTransform m_rectCellSortFilterGroup;

	protected RectTransform m_rectListOption;

	private int m_SortOrFilter;

	private int m_GroupId;

	private int m_SelectLimit;

	private bool m_IsExpanded = true;

	private List<int> m_OptionIds = new List<int>();

	private List<int> m_SelectList = new List<int>();

	private TableComponent<CellSortFilterOptionCSharp> m_TableOption;

	private Action<CellSortFilterGroupCSharp, bool, int> m_SortItemClickCallback;

	private Action m_FilterChangedCallback;

	private bool m_KeepOneSelected;

	public int GroupId => m_GroupId;

	public List<int> SelectList => m_SelectList;

	public int SortFilterType => m_SortOrFilter;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listOption = bind.GetComponent<LList>("list_option");
		m_rectCellSortFilterGroup = bind.GetComponent<RectTransform>("rect_cellSortFilterGroup");
		m_rectListOption = bind.GetComponent<RectTransform>("rect_list_option");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
		m_goSelectNumLimit = new GameObjectBinderWrapBool("go_selectNumLimit", bind);
		m_txtSelectNumLimit = new LTextMeshProUGUIBinderWrap<string>("txt_selectNumLimit", bind);
	}

	public override void Created()
	{
		m_TableOption = AddComponent<TableComponent<CellSortFilterOptionCSharp>>();
		LList listOption = m_listOption;
		listOption.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listOption.onAddHandler, new Action<GameObject, int, bool>(OnAddOption));
		LList listOption2 = m_listOption;
		listOption2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(listOption2.onDeleteHandler, new Action<GameObject, int, bool>(OnDeleteOption));
	}

	public void InitSortGroup(int groupIndex, List<int> sortKeyIds, List<int> selectList, Action<CellSortFilterGroupCSharp, bool, int> sortItemClickCallback, int systemFilterId)
	{
		m_SortOrFilter = 1;
		m_GroupId = groupIndex;
		m_SortItemClickCallback = sortItemClickCallback;
		SortFilterManager instance = SortFilterManager.Instance;
		m_SelectLimit = instance.GetSortPicksLimit(systemFilterId);
		m_txtTitle.Value = instance.GetSortGroupName(systemFilterId, groupIndex);
		m_goSelectNumLimit.Value = false;
		m_OptionIds.Clear();
		m_OptionIds.AddRange(sortKeyIds);
		m_SelectList.Clear();
		if (selectList != null)
		{
			m_SelectList.AddRange(selectList);
		}
		m_IsExpanded = true;
		m_goContent.Value = true;
		RefreshOptionList();
		RefreshOptionActiveDisplay();
	}

	public void InitFilterGroup(int filterTypeId, int selectLimit, List<int> selectList, Action filterChangedCallback, bool keepOneSelected = false)
	{
		m_SortOrFilter = 2;
		m_GroupId = filterTypeId;
		m_FilterChangedCallback = filterChangedCallback;
		m_SelectLimit = selectLimit;
		m_KeepOneSelected = keepOneSelected;
		SortFilterManager instance = SortFilterManager.Instance;
		m_txtTitle.Value = instance.GetFilterTypeName(filterTypeId);
		m_OptionIds = instance.GetFilterContentTargetTDIdList(filterTypeId);
		m_SelectList.Clear();
		if (selectList != null)
		{
			m_SelectList.AddRange(selectList);
		}
		m_IsExpanded = true;
		m_goContent.Value = true;
		UpdateCurSelectNum();
		RefreshOptionList();
		RefreshOptionActiveDisplay();
	}

	public void SetOptionListActive(List<int> selectList)
	{
		m_SelectList.Clear();
		if (selectList != null)
		{
			m_SelectList.AddRange(selectList);
		}
		RefreshOptionActiveDisplay();
	}

	public List<int> GetSelectValueList()
	{
		return m_SelectList;
	}

	public void UpdateSortIndex(List<int> globalSortSelectList)
	{
		foreach (KeyValuePair<GameObject, CellSortFilterOptionCSharp> cell in m_TableOption.GetCells())
		{
			CellSortFilterOptionCSharp value = cell.Value;
			int num = globalSortSelectList.IndexOf(value.OptionId);
			bool flag = num >= 0;
			value.SetOptionActive(flag);
			value.SetSortIndex(flag && globalSortSelectList.Count > 1, num + 1);
		}
	}

	private void RefreshOptionActiveDisplay()
	{
		bool flag = m_SortOrFilter == 1;
		foreach (KeyValuePair<GameObject, CellSortFilterOptionCSharp> cell in m_TableOption.GetCells())
		{
			CellSortFilterOptionCSharp value = cell.Value;
			int num = m_SelectList.IndexOf(value.OptionId);
			bool flag2 = num >= 0;
			value.SetOptionActive(flag2);
			if (flag)
			{
				if (m_SelectLimit != 1)
				{
					value.ResetSortDefault();
					value.SetSortIndex(flag2, flag2 ? (num + 1) : 0);
				}
				else
				{
					value.SetActiveSingleOrMultiOn(bIsSingle: true);
				}
			}
			else
			{
				value.SetActiveSingleOrMultiOn(m_SelectLimit == 1);
				value.SetSortIndex(active: false, 0);
			}
		}
		if (!flag)
		{
			UpdateCurSelectNum();
		}
	}

	private void RefreshOptionList()
	{
		m_listOption.totalCount = m_OptionIds.Count;
		m_listOption.ReloadData();
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectListOption);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectCellSortFilterGroup);
	}

	private void OnAddOption(GameObject go, int index, bool isAnim)
	{
		CellSortFilterOptionCSharp cellSortFilterOptionCSharp = m_TableOption.Spawn(go, index);
		m_listOption.SetTableComponent(bAdd: true, index, cellSortFilterOptionCSharp);
		if (index >= 0 && index < m_OptionIds.Count)
		{
			int num = m_OptionIds.get_Item(index);
			SortFilterManager instance = SortFilterManager.Instance;
			string text = null;
			string name;
			if (m_SortOrFilter == 1)
			{
				name = instance.GetSortTypeName(num);
				text = instance.GetSortOptionIcon(num).GetValueOrDefault(0);
			}
			else
			{
				int targetTDID = num;
				name = instance.GetFilterOptionName(m_GroupId, targetTDID);
				text = instance.GetFilterTypeIconDisplay(m_GroupId, targetTDID);
			}
			bool flag = m_SortOrFilter == 1;
			int maskType = (flag ? instance.GetSortMaskType(num) : instance.GetFilterMaskType(m_GroupId));
			cellSortFilterOptionCSharp.SetData(num, name, flag, text, OnOptionClick, maskType);
			bool optionActive = m_SelectList.Contains(num);
			cellSortFilterOptionCSharp.SetOptionActive(optionActive);
		}
	}

	private void OnDeleteOption(GameObject go, int index, bool isAnim)
	{
		m_TableOption.Despawn(index);
	}

	private void OnOptionClick(int optionId)
	{
		if (m_SortOrFilter == 1)
		{
			bool flag = m_SelectList.Contains(optionId);
			m_SortItemClickCallback?.Invoke(this, !flag, optionId);
		}
		else
		{
			HandleFilterOptionClick(optionId);
		}
	}

	private void HandleFilterOptionClick(int optionId)
	{
		if (m_SelectList.Contains(optionId))
		{
			if (m_SelectLimit == 1 && m_KeepOneSelected)
			{
				return;
			}
			m_SelectList.Remove(optionId);
		}
		else
		{
			if (m_SelectList.Count >= m_SelectLimit && m_SelectLimit > 0)
			{
				if (m_SelectLimit > 1)
				{
					string value = TDWordsTable.GetValue("ui_filter_select_num_limit");
					AzurWorld.FlymsgManager.ShowNormalMsg(value);
					return;
				}
				m_SelectList.Clear();
			}
			m_SelectList.Add(optionId);
		}
		RefreshOptionActiveDisplay();
		m_FilterChangedCallback?.Invoke();
	}

	private void UpdateCurSelectNum()
	{
		if (m_SortOrFilter == 2)
		{
			bool flag = m_SelectLimit > 0;
			m_goSelectNumLimit.Value = flag;
			if (flag)
			{
				m_txtSelectNumLimit.Value = $"{m_SelectList.Count}/{m_SelectLimit}";
			}
		}
	}
}
