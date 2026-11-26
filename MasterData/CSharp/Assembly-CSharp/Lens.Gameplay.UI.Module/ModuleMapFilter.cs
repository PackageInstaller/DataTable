using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Cell;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Module;

public class ModuleMapFilter : UIModule
{
	protected const string FILTER_PAGE_ACTIVE = "filterPageActive";

	protected const string TOGGLE_SELECT_ALL = "toggle_selectAll";

	protected const string LIST_FILTER = "listFilter";

	protected const string ON_CLICK_EMPTY = "onClick_empty";

	protected const string ON_CLICK_CHOOSE_ALL = "onClick_ChooseAll";

	protected GameObjectBinderWrapBool m_filterPageActive;

	protected LToggleBinderWrapBool m_toggleSelectAll;

	protected LTableViewBinderWrapTable m_listFilter;

	protected LButtonBinderWrap<UnityAction> m_onClickEmpty;

	protected LToggleBinderWrap<UnityAction<bool>> m_onClickChooseAll;

	private UnityAction<GameObject, int, bool, CellMapFilterItem> m_listFilter_CellMapFilterItem_action;

	private TableComponent<CellMapFilterItem> m_listFilterCellMapFilterItemTable;

	private MapBuilderData mapData;

	private Dictionary<float, bool> filters;

	private List<FilterItemData> fData;

	private bool isCanAudioPlay = true;

	private void AddlistFilterAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellMapFilterItem")
		{
			CellMapFilterItem arg = m_listFilterCellMapFilterItemTable.Spawn(go);
			m_listFilter_CellMapFilterItem_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_filterPageActive = new GameObjectBinderWrapBool("filterPageActive", bind);
		m_toggleSelectAll = new LToggleBinderWrapBool("toggle_selectAll", bind);
		m_listFilter = new LTableViewBinderWrapTable("listFilter", bind);
		m_onClickEmpty = new LButtonBinderWrap<UnityAction>("onClick_empty", bind);
		m_onClickChooseAll = new LToggleBinderWrap<UnityAction<bool>>("onClick_ChooseAll", bind);
		m_listFilterCellMapFilterItemTable = AddComponent<TableComponent<CellMapFilterItem>>();
		m_listFilter.SetOnAddAction(AddlistFilterAction);
	}

	public override void Created()
	{
		m_onClickEmpty.Add = OnClick_Empty;
		m_onClickChooseAll.Add = OnClick_ChooseAll;
		m_listFilter_CellMapFilterItem_action = (UnityAction<GameObject, int, bool, CellMapFilterItem>)Delegate.Combine(m_listFilter_CellMapFilterItem_action, new UnityAction<GameObject, int, bool, CellMapFilterItem>(OnAddFilterItem));
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		filters = null;
		fData = null;
	}

	private void OnAddFilterItem(GameObject go, int index, bool isAnim, CellMapFilterItem cell)
	{
		if (cell != null && fData != null && index < fData.Count)
		{
			FilterItemData filterItemData = fData.get_Item(index);
			cell.Type = filterItemData.type;
			cell.IconPath = filterItemData.img_icon;
			cell.TxtName = filterItemData.txtName;
			cell.IsOn = filterItemData.isOn;
			cell.ClickCallback = (CellMapFilterItem c, bool isOn) =>
			{
				RefreshFilter(c, isOn);
			};
		}
	}

	public void ShowFilterPage(MapBuilderData data)
	{
		mapData = data;
		filters = new Dictionary<float, bool>();
		foreach (KeyValuePair<int, TDWorldFilter> item in TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance())
		{
			int screeningShow = item.Value.screeningShow;
			int id = item.Value.id;
			if (screeningShow <= 0)
			{
				continue;
			}
			switch (id)
			{
			case 13:
				foreach (KeyValuePair<int, TDMapNode> item2 in TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetInstance())
				{
					float selfNodeId = GetSelfNodeId(item2.Key);
					filters.set_Item(selfNodeId, !mapData.GetFilterType(selfNodeId));
				}
				break;
			default:
				filters.set_Item((float)id, !mapData.GetFilterType(id));
				break;
			case 1:
				break;
			}
		}
		SetActive(isActive: true);
		InitFilterPage();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
	}

	public void HideFilterPage()
	{
		SetActive(isActive: false);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: true);
	}

	private void InitFilterPage()
	{
		fData = new List<FilterItemData>();
		bool value = true;
		foreach (KeyValuePair<int, TDWorldFilter> item in TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance())
		{
			int screeningShow = item.Value.screeningShow;
			int id = item.Value.id;
			if (screeningShow <= 0 || id == 1)
			{
				continue;
			}
			bool flag = false;
			if (id == 13)
			{
				foreach (KeyValuePair<int, TDMapNode> item2 in TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetInstance())
				{
					TDMapNode value2 = item2.Value;
					string text = value2.icon[0];
					string value3 = value2.name.value;
					float selfNodeId = GetSelfNodeId(item2.Key);
					flag = filters.ContainsKey(selfNodeId) && filters.get_Item(selfNodeId);
					fData.Add(new FilterItemData
					{
						type = selfNodeId,
						img_icon = text,
						img_iconOff = text,
						txtName = value3,
						isOn = flag
					});
				}
			}
			else
			{
				string text2 = item.Value.screeningIcon[0];
				string value4 = item.Value.name.value;
				flag = filters.ContainsKey(id) && filters.get_Item((float)id);
				fData.Add(new FilterItemData
				{
					type = id,
					img_icon = text2,
					img_iconOff = text2,
					txtName = value4,
					isOn = flag
				});
			}
			if (!flag)
			{
				value = false;
			}
		}
		m_toggleSelectAll.Value = value;
		fData.Sort((FilterItemData a, FilterItemData b) => a.type.CompareTo(b.type));
		m_listFilter.Count = fData.Count;
	}

	public void RefreshFilter(CellMapFilterItem cell, bool isOn)
	{
		filters.set_Item(cell.Type, isOn);
		for (int i = 0; i < fData.Count; i++)
		{
			if (fData.get_Item(i).type == cell.Type)
			{
				fData.get_Item(i).isOn = isOn;
				break;
			}
		}
		if (isCanAudioPlay)
		{
			AudioManager.Play("Play_SFX_System_UI_General_Icon_Dot_Click_L4");
		}
		if (parent is PageBigMap pageBigMap)
		{
			Dictionary<float, bool> dictionary = new Dictionary<float, bool> { [cell.Type] = isOn };
			pageBigMap.RefreshMarksByFilter(dictionary);
		}
		bool value = true;
		if (!isOn)
		{
			value = false;
		}
		else
		{
			foreach (KeyValuePair<float, bool> filter in filters)
			{
				if (!filter.Value)
				{
					value = false;
					break;
				}
			}
		}
		m_toggleSelectAll.Value = value;
	}

	private void OnChooseAll(bool isOn)
	{
		if (fData == null)
		{
			return;
		}
		isCanAudioPlay = false;
		AudioManager.Play("Play_SFX_System_UI_General_Icon_Dot_Click_L4");
		for (int i = 0; i < fData.Count; i++)
		{
			fData.get_Item(i).isOn = isOn;
			filters.set_Item(fData.get_Item(i).type, isOn);
		}
		m_listFilter.Value.RefreshCells();
		if (parent is PageBigMap pageBigMap)
		{
			Dictionary<float, bool> dictionary = new Dictionary<float, bool>();
			foreach (KeyValuePair<float, bool> filter in filters)
			{
				dictionary.set_Item(filter.Key, filter.Value);
			}
			pageBigMap.RefreshMarksByFilter(dictionary);
		}
		isCanAudioPlay = true;
	}

	private float GetSelfNodeId(int idx)
	{
		return 13f + (float)idx / 10f;
	}

	private int GetSelfNodeIndex(float id)
	{
		return Mathf.RoundToInt((id - 13f) * 10f);
	}

	private void OnClick_Close()
	{
		HideFilterPage();
	}

	private void OnClick_Empty()
	{
		HideFilterPage();
	}

	private void OnClick_ChooseAll(bool isOn)
	{
		OnChooseAll(isOn);
	}

	public bool CheckIsCurrentCellChecked()
	{
		return false;
	}
}
