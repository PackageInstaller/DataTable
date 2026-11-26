using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellMultiTeamHubSortFilterGroup : UIModule
{
	private const string TXT_TITLE = "txt_title";

	private const string GO_CONTENT = "go_content";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private GameObjectBinderWrapBool m_goContent;

	private const string RECT_CELL_SORT_FILTER_GROUP = "rect_cellSortFilterGroup";

	private const string LIST_OPTION = "list_option";

	private const string RECT_LIST_OPTION = "rect_list_option";

	private RectTransform m_rectCellSortFilterGroup;

	private LList m_listOption;

	private RectTransform m_rectListOption;

	private LList listOption;

	private TableComponent<CellMultiTeamHubSortFilterOption> m_TableNormalSortFilterOption;

	private MultiTeamHubFilterType curFilterType;

	private Action<int, bool> m_clickHandler;

	private IReadOnlyList<int> cacheNestCoopDiffList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectCellSortFilterGroup = bind.GetComponent<RectTransform>("rect_cellSortFilterGroup");
		m_listOption = bind.GetComponent<LList>("list_option");
		m_rectListOption = bind.GetComponent<RectTransform>("rect_list_option");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
	}

	public override void Created()
	{
		m_TableNormalSortFilterOption = AddComponent<TableComponent<CellMultiTeamHubSortFilterOption>>();
		listOption = m_listOption;
		listOption.onAddHandler = OnAddSortFilterOptionItem;
	}

	public void RefreshInfo(MultiTeamHubFilterType type, int index)
	{
		curFilterType = type;
		if (type == MultiTeamHubFilterType.NestCoop_Diff_Filter)
		{
			RefreshInfo_NestCoop();
		}
	}

	public void OnAddSortFilterOptionItem(GameObject go, int index, bool isAnim)
	{
		if (curFilterType == MultiTeamHubFilterType.NestCoop_Diff_Filter)
		{
			OnAddOptionItem_NestCoop(go, index, isAnim);
		}
	}

	public void OnClickFilterItem(int cellId, bool isSelected)
	{
		m_clickHandler?.Invoke(cellId, isSelected);
	}

	public void SetFilterOptionClickHandler(Action<int, bool> handler)
	{
		m_clickHandler = handler;
	}

	public void RefreshInfo_NestCoop()
	{
		m_txtTitle.Value = TDWordsTable.GetValue("multiteamhub_nestcoop_ui_3");
		TDGame data = TDGameTable.GetData("MULTITEAMHUB_FILTER_NESTCOOP");
		if (cacheNestCoopDiffList == null)
		{
			cacheNestCoopDiffList = data.listVal;
		}
		if (cacheNestCoopDiffList != null)
		{
			listOption.totalCount = cacheNestCoopDiffList.Count;
			listOption.ReloadData();
		}
	}

	public void OnAddOptionItem_NestCoop(GameObject go, int index, bool isAnim)
	{
		if (cacheNestCoopDiffList != null)
		{
			CellMultiTeamHubSortFilterOption cellMultiTeamHubSortFilterOption = m_TableNormalSortFilterOption.Spawn(go, index);
			int num = cacheNestCoopDiffList.get_Item(index);
			cellMultiTeamHubSortFilterOption.RefreshInfo(num, TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetData(num).name2.value, null, OnClickFilterItem);
			bool active = StoreManager.GetStore<MultiTeamHubStore>().NestCoop_GetIsDiffTempFilterSelected(num);
			cellMultiTeamHubSortFilterOption.SetActive(active);
		}
	}

	public void RefreshItemActiveState_NestCoop()
	{
		if (m_TableNormalSortFilterOption == null || cacheNestCoopDiffList == null)
		{
			return;
		}
		for (int i = 0; i < cacheNestCoopDiffList.Count; i++)
		{
			CellMultiTeamHubSortFilterOption cellByIndex = m_TableNormalSortFilterOption.GetCellByIndex(i);
			if (cellByIndex != null)
			{
				int diffId = cacheNestCoopDiffList.get_Item(i);
				bool active = StoreManager.GetStore<MultiTeamHubStore>().NestCoop_GetIsDiffTempFilterSelected(diffId);
				cellByIndex.SetActive(active);
				continue;
			}
			break;
		}
	}
}
