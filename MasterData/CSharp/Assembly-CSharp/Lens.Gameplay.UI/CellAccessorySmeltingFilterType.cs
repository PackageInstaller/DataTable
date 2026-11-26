using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAccessorySmeltingFilterType : UIModule
{
	protected const string TXT_TITLE = "txt_title";

	protected const string LIST_FILTER_ITEM = "list_filterItem";

	protected const string GO_ADD_FILTER = "go_addFilter";

	protected const string GO_SUITFILTER = "go_suitFilter";

	protected const string BTN_SHOW_FILTER_TIP = "btn_showFilterTip";

	protected const string LIST_FILTER_ADD = "list_filterAdd";

	protected const string GO_LLIST_SELECT = "go_llist_select";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LListBinderModuleWrap<CellAccessorySmeltingFilterItem> m_listFilterItem;

	protected GameObjectBinderWrapBool m_goAddFilter;

	protected GameObjectBinderWrapBool m_gosuitFilter;

	protected LButtonBinderWrap<UnityAction> m_btnShowFilterTip;

	protected LListBinderModuleWrap<CellAccessorySmeltingFilterShow> m_listFilterAdd;

	protected GameObjectBinderWrapBool m_goLlistSelect;

	private ModuleAccessorySmeltingSortFilter _filterModule;

	private ModuleAccessorySmeltingSortFilter.FilterTypeData _data;

	private Dictionary<int, int> _tipFilterData;

	private Action<ModuleAccessorySmeltingSortFilter.EFilterType> _onReturn;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_listFilterItem = new LListBinderModuleWrap<CellAccessorySmeltingFilterItem>("list_filterItem", bind, this);
		m_goAddFilter = new GameObjectBinderWrapBool("go_addFilter", bind);
		m_gosuitFilter = new GameObjectBinderWrapBool("go_suitFilter", bind);
		m_btnShowFilterTip = new LButtonBinderWrap<UnityAction>("btn_showFilterTip", bind);
		m_listFilterAdd = new LListBinderModuleWrap<CellAccessorySmeltingFilterShow>("list_filterAdd", bind, this);
		m_goLlistSelect = new GameObjectBinderWrapBool("go_llist_select", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listFilterItem.Dispose();
		m_listFilterAdd.Dispose();
	}

	public override void Created()
	{
		m_listFilterItem.SetOnAddAction(ListHandle_BtnItem);
		m_listFilterAdd.SetOnAddAction(ListHandle_Add);
		m_btnShowFilterTip.Add = OnClick_BtnShowFilterTip;
		m_gosuitFilter.Value = m_listFilterAdd.Count > 0;
	}

	public void SetData(ModuleAccessorySmeltingSortFilter moduleAccessorySmeltingSortFilter, ModuleAccessorySmeltingSortFilter.FilterTypeData data, Action<ModuleAccessorySmeltingSortFilter.EFilterType> onClickElement)
	{
		_filterModule = moduleAccessorySmeltingSortFilter;
		_data = data;
		_onReturn = onClickElement;
		bool flag = _data.ShowType == ModuleAccessorySmeltingSortFilter.ECellShowType.Add;
		m_goAddFilter.Value = flag;
		m_goLlistSelect.Value = !flag;
		if (!flag)
		{
			m_listFilterItem.Count = _data.ElementData.Count;
		}
		RefreshView();
	}

	public void RefreshShow()
	{
		OnTipFilter();
		foreach (CellAccessorySmeltingFilterItem item in m_listFilterItem.ModuleTable)
		{
			item.RefreshView();
		}
	}

	private void RefreshView()
	{
		m_txtTitle.Value = _filterModule.GetFilterTypeTitle(_data.Type);
	}

	private void ListHandle_Add(GameObject go, int index, bool arg2, CellAccessorySmeltingFilterShow cell)
	{
		List<int> list = _data.SelectedIdSet.ToList();
		if (index >= 0 && index < list.Count)
		{
			int key = list.get_Item(index);
			ModuleAccessorySmeltingSortFilter.FilterElementData data = _data.ElementDataDic.get_Item(key);
			cell.SetData(data, OnTipCellRemove);
		}
	}

	private void ListHandle_BtnItem(GameObject go, int index, bool arg2, CellAccessorySmeltingFilterItem cell)
	{
		List<ModuleAccessorySmeltingSortFilter.FilterElementData> elementData = _data.ElementData;
		if (index >= 0 && index < elementData.Count)
		{
			ModuleAccessorySmeltingSortFilter.FilterElementData data = elementData.get_Item(index);
			cell.SetData(data, OnTipCellRemove);
		}
	}

	private void OnClick_BtnShowFilterTip()
	{
		if (_data.ShowType == ModuleAccessorySmeltingSortFilter.ECellShowType.Add)
		{
			PageAccessorySmeltingFilterTipOption pageAccessorySmeltingFilterTipOption = new PageAccessorySmeltingFilterTipOption
			{
				FilterTypeData = new List<ModuleAccessorySmeltingSortFilter.FilterTypeData> { _data },
				OnConfirm = OnElementClick
			};
			UIManager.Open("PageAccessorySmeltingFilterTip", pageAccessorySmeltingFilterTipOption);
		}
	}

	private void OnElementClick()
	{
		_onReturn?.Invoke(_data.Type);
		OnTipFilter();
		_filterModule.OnTipFilterListRebuilt();
	}

	private void OnTipFilter()
	{
		List<int> list = _data.SelectedIdSet.ToList();
		m_listFilterAdd.Count = list.Count;
		m_gosuitFilter.Value = m_listFilterAdd.Count > 0;
	}

	private void OnTipCellRemove()
	{
		_onReturn?.Invoke(_data.Type);
		OnTipFilter();
	}
}
