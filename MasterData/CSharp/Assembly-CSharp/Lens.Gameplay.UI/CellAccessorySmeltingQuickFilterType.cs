using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellAccessorySmeltingQuickFilterType : UIModule
{
	private const string LIST_FILTER = "list_filter";

	private LListBinderModuleWrap<CellAccessorySmeltingQuickFilter> m_listFilter;

	private PageAccessorySmeltingQuickSelect.FilterTypeData _data;

	private Action<PageAccessorySmeltingQuickSelect.FilterOptionData> _onCellClick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listFilter = new LListBinderModuleWrap<CellAccessorySmeltingQuickFilter>("list_filter", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listFilter.Dispose();
	}

	public override void Created()
	{
		m_listFilter.SetOnAddAction(ListHandle);
	}

	public void SetData(PageAccessorySmeltingQuickSelect.FilterTypeData data, Action<PageAccessorySmeltingQuickSelect.FilterOptionData> onCellClick)
	{
		_data = data;
		_onCellClick = onCellClick;
		InitView();
	}

	public void RefreshView()
	{
		if (_data == null)
		{
			return;
		}
		foreach (PageAccessorySmeltingQuickSelect.FilterOptionData option in _data.Options)
		{
			option.FilterCell?.RefreshView();
		}
	}

	private void InitView()
	{
		if (_data != null)
		{
			m_listFilter.Count = _data.Options.Count;
		}
	}

	private void ListHandle(GameObject go, int index, bool arg2, CellAccessorySmeltingQuickFilter cell)
	{
		if (index >= 0 && index < _data.Options.Count)
		{
			PageAccessorySmeltingQuickSelect.FilterOptionData filterOptionData = _data.Options.get_Item(index);
			filterOptionData.FilterCell = cell;
			cell.Init(filterOptionData, _onCellClick);
		}
	}
}
