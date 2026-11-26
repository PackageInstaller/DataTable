using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellAccessorySmeltingFilterTipType : UIModule
{
	protected const string LIST_CONTENT = "list_content";

	protected const string TXT_NAME = "txt_name";

	protected LListBinderModuleWrap<CellAccessorySmeltingFilterTipItem> m_listContent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	private ModuleAccessorySmeltingSortFilter.FilterTypeData _data;

	private Action _onElementClick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listContent = new LListBinderModuleWrap<CellAccessorySmeltingFilterTipItem>("list_content", bind, this);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listContent.Dispose();
	}

	public override void Created()
	{
		m_listContent.SetOnAddAction(ListHandle_FilterItem);
	}

	public void SetData(ModuleAccessorySmeltingSortFilter.FilterTypeData data, Action onClick)
	{
		_data = data;
		_onElementClick = onClick;
		m_listContent.Count = _data.ElementData.Count;
		m_txtName.Value = data.Title;
	}

	private void ListHandle_FilterItem(GameObject go, int index, bool arg2, CellAccessorySmeltingFilterTipItem cell)
	{
		if (index >= 0 && index < _data.ElementData.Count)
		{
			ModuleAccessorySmeltingSortFilter.FilterElementData data = _data.ElementData.get_Item(index);
			cell.SetData(data, _onElementClick);
		}
	}
}
